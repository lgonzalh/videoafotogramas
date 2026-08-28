using System;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VideoAFotogramas.Models;
using VideoAFotogramas.Services;

namespace VideoAFotogramas.ViewModels
{
    public partial class ProcessingStepViewModel : ObservableObject
    {
        private readonly MainViewModel _main;
        private readonly IFFmpegService _ffmpeg;

        [ObservableProperty]
        private double _progress;

        [ObservableProperty]
        private string _progressText = "Iniciando conversión...";

        [ObservableProperty]
        private string? _errorMessage;

        [ObservableProperty]
        private bool _isError;

        public ProcessingStepViewModel(MainViewModel main, IFFmpegService ffmpeg)
        {
            _main = main;
            _ffmpeg = ffmpeg;
        }

        public async Task RunAsync()
        {
            Progress = 0;
            ProgressText = "Iniciando conversión...";
            IsError = false;
            ErrorMessage = null;

            var video = _main.VideoFile;
            if (video == null)
            {
                ErrorMessage = "No se seleccionó ningún video.";
                IsError = true;
                ProgressText = "La conversión falló";
                return;
            }

            try
            {
                var frames = await _ffmpeg.ExtractFramesAsync(
                    video.FullPath,
                    _main.Interval,
                    _main.ExportFormat,
                    new Progress<FrameExtractionProgress>(p =>
                    {
                        Progress = p.Percent;
                        ProgressText = p.Text;
                    }));

                _main.Frames.Clear();
                foreach (var frame in frames)
                    _main.Frames.Add(frame);

                Progress = 100;
                ProgressText = "¡Conversión completa!";

                await Task.Delay(500);
                _main.GoToSelection();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                IsError = true;
                ProgressText = "La conversión falló";
            }
        }
    }
}
