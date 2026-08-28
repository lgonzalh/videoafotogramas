using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using VideoAFotogramas.Models;

namespace VideoAFotogramas.Services
{
    public interface IZipService
    {
        Task CreateZipAsync(IEnumerable<FrameData> frames, string zipPath,
            IProgress<double>? progress = null, CancellationToken ct = default);

        Task SaveIndividualFramesAsync(IEnumerable<FrameData> frames, string folderPath, string format,
            IProgress<double>? progress = null, CancellationToken ct = default);
    }

    public class ZipService : IZipService
    {
        public async Task CreateZipAsync(IEnumerable<FrameData> frames, string zipPath,
            IProgress<double>? progress = null, CancellationToken ct = default)
        {
            var list = frames as ICollection<FrameData> ?? frames.ToList();
            if (list.Count == 0)
                return;

            using var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write);
            using var archive = new ZipArchive(fs, ZipArchiveMode.Create);

            int i = 0;
            foreach (var frame in list)
            {
                ct.ThrowIfCancellationRequested();
                var entry = archive.CreateEntry(frame.Id);
                using var entryStream = entry.Open();
                await entryStream.WriteAsync(frame.ImageData, ct);
                i++;
                progress?.Report(list.Count > 0 ? i * 100.0 / list.Count : 100);
            }
        }

        public async Task SaveIndividualFramesAsync(IEnumerable<FrameData> frames, string folderPath, string format,
            IProgress<double>? progress = null, CancellationToken ct = default)
        {
            var list = frames as ICollection<FrameData> ?? frames.ToList();
            if (list.Count == 0)
                return;

            Directory.CreateDirectory(folderPath);

            var ext = format == "png" ? "png" : "jpg";
            int i = 0;
            foreach (var frame in list)
            {
                ct.ThrowIfCancellationRequested();
                string name = Path.GetFileNameWithoutExtension(frame.Id);
                string dest = Path.Combine(folderPath, $"{name}.{ext}");
                await File.WriteAllBytesAsync(dest, frame.ImageData, ct);
                i++;
                progress?.Report(list.Count > 0 ? i * 100.0 / list.Count : 100);
            }
        }
    }
}
