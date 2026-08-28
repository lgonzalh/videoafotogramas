using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VideoAFotogramas.Models;
using VideoAFotogramas.Services;

namespace VideoAFotogramas.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IFFmpegService _ffmpeg;
        private readonly IZipService _zip;
        private readonly IDialogService _dialogs;

        [ObservableProperty]
        private object? _currentViewModel;

        [ObservableProperty]
        private string? _activeFileName;

        public VideoFileInfo? VideoFile { get; set; }
        public ObservableCollection<FrameData> Frames { get; } = new();
        public double Interval { get; set; } = 30;
        public string ExportFormat { get; set; } = "jpg";

        public UploadStepViewModel UploadVM { get; }
        public ProcessingStepViewModel ProcessingVM { get; }
        public SelectionStepViewModel SelectionVM { get; }
        public AboutViewModel AboutVM { get; }

        private object? _returnFromAbout;

        public MainViewModel(IFFmpegService ffmpeg, IZipService zip, IDialogService dialogs)
        {
            _ffmpeg = ffmpeg;
            _zip = zip;
            _dialogs = dialogs;

            UploadVM = new UploadStepViewModel(this, _ffmpeg, _dialogs);
            ProcessingVM = new ProcessingStepViewModel(this, _ffmpeg);
            SelectionVM = new SelectionStepViewModel(this, _zip, _dialogs);
            AboutVM = new AboutViewModel(this);

            CurrentViewModel = UploadVM;
        }

        public void SetActiveFile(string? name) => ActiveFileName = name;

        public void GoToUpload()
        {
            Frames.Clear();
            VideoFile = null;
            ActiveFileName = null;
            UploadVM.ResetFileCommand.Execute(null);
            CurrentViewModel = UploadVM;
        }

        public void GoToSelection() => CurrentViewModel = SelectionVM;

        public void GoToProcessing()
        {
            CurrentViewModel = ProcessingVM;
            _ = ProcessingVM.RunAsync();
        }

        public void OpenAbout()
        {
            _returnFromAbout = CurrentViewModel;
            CurrentViewModel = AboutVM;
        }

        public void CloseAbout() => CurrentViewModel = _returnFromAbout ?? UploadVM;

        [RelayCommand]
        private void Reset() => GoToUpload();

        [RelayCommand]
        private void Home() => GoToUpload();

        [RelayCommand]
        private void ShowAbout() => OpenAbout();
    }
}
