using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VideoAFotogramas.Models;
using VideoAFotogramas.Services;

namespace VideoAFotogramas.ViewModels
{
    public partial class UploadStepViewModel : ObservableObject
    {
        private readonly MainViewModel _main;
        private readonly IFFmpegService _ffmpeg;
        private readonly IDialogService _dialogs;

        [ObservableProperty]
        private string? _videoFileName;

        [ObservableProperty]
        private string? _videoFileSizeText;

        [ObservableProperty]
        private string? _videoDurationText;

        [ObservableProperty]
        private double _interval = 30;

        [ObservableProperty]
        private bool _isJpeg = true;

        [ObservableProperty]
        private bool _isPng;

        [ObservableProperty]
        private string _exportFormat = "jpg";

        [ObservableProperty]
        private string? _errorMessage;

        [ObservableProperty]
        private bool _hasFile;

        [ObservableProperty]
        private int _estimatedFrames;

        [ObservableProperty]
        private int _totalFrames;

        public UploadStepViewModel(MainViewModel main, IFFmpegService ffmpeg, IDialogService dialogs)
        {
            _main = main;
            _ffmpeg = ffmpeg;
            _dialogs = dialogs;
        }

        [RelayCommand]
        private async Task SelectFileAsync()
        {
            var path = _dialogs.ShowOpenVideoDialog();
            if (path != null)
                await LoadFileAsync(path);
        }

        public async Task LoadFileAsync(string path)
        {
            ErrorMessage = null;
            HasFile = false;

            if (!path.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "Tipo de archivo inv�lido. Por favor, sube un video MP4.";
                _main.VideoFile = null;
                _main.SetActiveFile(null);
                return;
            }

            try
            {
                var fileInfo = new FileInfo(path);
                var info = await _ffmpeg.GetVideoInfoAsync(path);

                _main.VideoFile = new VideoFileInfo
                {
                    FullPath = path,
                    FileName = fileInfo.Name,
                    SizeBytes = fileInfo.Length,
                    DurationSeconds = info.Duration,
                    Width = info.Width,
                    Height = info.Height
                };

                VideoFileName = fileInfo.Name;
                VideoFileSizeText = FormatFileSize(fileInfo.Length);
                VideoDurationText = FormatDuration(info.Duration);
                EstimatedFrames = Math.Max(1, (int)Math.Floor(info.Duration / Interval));
                TotalFrames = Math.Max(1, (int)info.Duration);
                _main.SetActiveFile(fileInfo.Name);
                HasFile = true;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                _main.VideoFile = null;
                _main.SetActiveFile(null);
                HasFile = false;
            }
        }

        partial void OnIntervalChanged(double value)
        {
            _main.Interval = value;
            if (_main.VideoFile != null && _main.VideoFile.DurationSeconds > 0)
            {
                EstimatedFrames = Math.Max(1, (int)Math.Floor(_main.VideoFile.DurationSeconds / value));
            }
        }

        partial void OnIsJpegChanged(bool value)
        {
            if (value) ExportFormat = "jpg";
        }

        partial void OnIsPngChanged(bool value)
        {
            if (value) ExportFormat = "png";
        }

        partial void OnExportFormatChanged(string value)
        {
            _main.ExportFormat = value;
            IsJpeg = value == "jpg";
            IsPng = value == "png";
        }

        [RelayCommand]
        private void StartConversion()
        {
            if (_main.VideoFile != null)
                _main.GoToProcessing();
        }

        [RelayCommand]
        private void ResetFile()
        {
            HasFile = false;
            VideoFileName = null;
            VideoFileSizeText = null;
            VideoDurationText = null;
            EstimatedFrames = 0;
            TotalFrames = 0;
            ErrorMessage = null;
            _main.VideoFile = null;
            _main.SetActiveFile(null);
        }

        private static string FormatFileSize(long bytes)
        {
            if (bytes >= 1L << 30) return FormattableString.Invariant($"{(double)bytes / (1024 * 1024 * 1024):F2} GB");
            if (bytes >= 1L << 20) return FormattableString.Invariant($"{(double)bytes / (1024 * 1024):F2} MB");
            if (bytes >= 1024) return FormattableString.Invariant($"{(double)bytes / 1024:F2} KB");
            return FormattableString.Invariant($"{bytes} B");
        }

        private static string FormatDuration(double seconds)
        {
            var h = (int)(seconds / 3600);
            var m = (int)((seconds % 3600) / 60);
            var s = (int)(seconds % 60);
            var ms = (int)((seconds * 1000) % 1000);
            return FormattableString.Invariant($"{h}:{m:D2}:{s:D2}.{ms:D3}");
        }
    }
}

