using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using VideoAFotogramas.Models;

namespace VideoAFotogramas.Services
{
    public interface IFFmpegService
    {
        Task<VideoInfo> GetVideoInfoAsync(string videoPath, CancellationToken ct = default);
        Task<List<FrameData>> ExtractFramesAsync(string videoPath, double interval, string format = "jpg",
            IProgress<FrameExtractionProgress>? progress = null, CancellationToken ct = default);
    }

    public class VideoInfo
    {
        public double Duration { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class FFmpegService : IFFmpegService
    {
        private readonly string _ffmpegPath;
        private readonly string _ffprobePath;

        public FFmpegService()
        {
            _ffmpegPath = Resolve("ffmpeg.exe");
            _ffprobePath = Resolve("ffprobe.exe");
        }

        private static string Resolve(string name)
        {
            var baseDir = AppContext.BaseDirectory;
            var candidates = new[]
            {
                Path.Combine(baseDir, "ffmpeg", name),
                Path.Combine(baseDir, name),
            };
            foreach (var c in candidates)
                if (File.Exists(c))
                    return c;

            // Distribución en un único .exe: si no hay binarios sueltos junto al
            // ejecutable se extraen los embebidos a una caché local la primera vez.
            var embedded = TryExtractEmbedded(name);
            if (embedded != null)
                return embedded;

            return name; // Depender de la variable PATH
        }

        private static string? TryExtractEmbedded(string name)
        {
            try
            {
                using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
                if (stream == null)
                    return null;

                var cacheDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "VideoAFotogramas", "bin");
                Directory.CreateDirectory(cacheDir);

                var target = Path.Combine(cacheDir, name);
                if (!File.Exists(target) || new FileInfo(target).Length != stream.Length)
                {
                    var tmp = target + ".tmp";
                    using (var file = File.Create(tmp))
                        stream.CopyTo(file);
                    File.Move(tmp, target, overwrite: true);
                }

                return target;
            }
            catch
            {
                return null;
            }
        }

        public async Task<VideoInfo> GetVideoInfoAsync(string videoPath, CancellationToken ct = default)
        {
            var args = $"-v error -show_entries format=duration:stream=width,height -of json \"{videoPath}\"";
            using var proc = StartFfprobe(_ffprobePath, args);
            var json = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync(ct);

            double duration = 0;
            int width = 0, height = 0;

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("format", out var fmt) &&
                fmt.TryGetProperty("duration", out var d) &&
                double.TryParse(d.GetString(), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var parsed))
            {
                duration = parsed;
            }

            if (root.TryGetProperty("streams", out var streams))
            {
                foreach (var stream in streams.EnumerateArray())
                {
                    if (stream.TryGetProperty("width", out var w) &&
                        stream.TryGetProperty("height", out var h))
                    {
                        width = w.GetInt32();
                        height = h.GetInt32();
                        break;
                    }
                }
            }

            if (duration <= 0 || double.IsNaN(duration) || double.IsInfinity(duration))
                throw new InvalidOperationException("No se pudo determinar la duración del video. El video puede estar malformado.");

            return new VideoInfo { Duration = duration, Width = width, Height = height };
        }

        public async Task<List<FrameData>> ExtractFramesAsync(string videoPath, double interval, string format = "jpg",
            IProgress<FrameExtractionProgress>? progress = null, CancellationToken ct = default)
        {
            var info = await GetVideoInfoAsync(videoPath, ct);
            int totalFrames = Math.Max(1, (int)Math.Floor(info.Duration / interval));

            // Resolucion nativa del video (sin escalado) para "mayor resolucion/calidad".
            // JPEG: alta calidad (-q:v 2) y tamano reducido. PNG: lossless con maxima compresion.
            var ext = format == "png" ? "png" : "jpg";
            var codec = format == "png" ? "-compression_level 9" : "-q:v 2";

            var tempDir = Path.Combine(Path.GetTempPath(), "VideoAFotogramas_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                // Se extrae un fotograma por cada timestamp i*interval (incluido t=0),
                // igual que la app web (seek explicito). Esto evita que el filtro fps
                // devuelva 0 fotogramas en videos cortos con intervalos grandes.
                var frames = new List<FrameData>();
                for (int i = 0; i < totalFrames; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    double t = i * interval;
                    string outFile = Path.Combine(tempDir, $"fotograma-{i:D5}.{ext}");
                    string time = t.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    string args = $"-y -ss {time} -i \"{videoPath}\" {codec} -frames:v 1 \"{outFile}\"";

                    using var proc = StartFfmpeg(_ffmpegPath, args);
                    await proc.WaitForExitAsync(ct);

                    if (proc.ExitCode == 0 && File.Exists(outFile))
                    {
                        var bytes = await File.ReadAllBytesAsync(outFile, ct);
                        frames.Add(new FrameData
                        {
                            Id = Path.GetFileName(outFile),
                            ImageData = bytes,
                            Selected = true
                        });
                    }

                    int done = i + 1;
                    double pct = done * 100.0 / totalFrames;
                    progress?.Report(new FrameExtractionProgress(done, totalFrames, pct,
                        $"Extrayendo fotograma {done} de {totalFrames}..."));
                }

                if (frames.Count == 0)
                    throw new InvalidOperationException("No se pudieron extraer fotogramas del video. El archivo podría estar corrupto o en un formato no compatible.");

                // Renumerar Id de fotograma-XXXXX a fotograma-NN con el formato de la app web.
                for (int i = 0; i < frames.Count; i++)
                    frames[i].Id = $"fotograma-{(i + 1).ToString("D5")}.{ext}";

                return frames;
            }
            finally
            {
                try { Directory.Delete(tempDir, true); } catch { /* ignore */ }
            }
        }

        private static Process StartFfprobe(string fileName, string args)
        {
            // Solo redirigimos stdout (leemos el JSON). NO redirigir stderr:
            // ffprobe escribe advertencias a stderr y, sin leerlo, el bufer
            // se llena y el proceso se bloquea (deadlock).
            var psi = new ProcessStartInfo(fileName, args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = false,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            return Process.Start(psi)
                ?? throw new InvalidOperationException("No se pudo iniciar FFprobe. Verifica que el ejecutable esté disponible.");
        }

        private static Process StartFfmpeg(string fileName, string args)
        {
            // No redirigimos ninguna salida: durante la extraccion nos limitamos a
            // monitorear la carpeta temporal. Redirigir stderr sin leerlo causa deadlock.
            var psi = new ProcessStartInfo(fileName, args)
            {
                RedirectStandardOutput = false,
                RedirectStandardError = false,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            return Process.Start(psi)
                ?? throw new InvalidOperationException("No se pudo iniciar FFmpeg. Verifica que el ejecutable esté disponible.");
        }
    }
}
