using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VideoAFotogramas.Models;
using VideoAFotogramas.Services;

namespace VideoAFotogramas.ViewModels
{
    public partial class SelectionStepViewModel : ObservableObject
    {
        private const int ZipThreshold = 100;

        private readonly MainViewModel _main;
        private readonly IZipService _zip;
        private readonly IDialogService _dialogs;

        public ObservableCollection<FrameData> Frames => _main.Frames;

        [ObservableProperty]
        private int _selectedCount;

        [ObservableProperty]
        private bool _isZipping;

        [ObservableProperty]
        private bool _isAllSelected;

        [ObservableProperty]
        private string _selectAllLabel = "Seleccionar Todos";

        public SelectionStepViewModel(MainViewModel main, IZipService zip, IDialogService dialogs)
        {
            _main = main;
            _zip = zip;
            _dialogs = dialogs;

            _main.Frames.CollectionChanged += (_, e) =>
            {
                if (e.NewItems != null)
                    foreach (FrameData f in e.NewItems)
                        f.PropertyChanged += (_, _) => UpdateSelectedCount();
                UpdateSelectedCount();
            };
        }

        public int TotalCount => _main.Frames.Count;

        public string VideoName => _main.VideoFile?.FileName ?? "video";

        public string FormatLabel => _main.ExportFormat == "png" ? "PNG" : "JPG";

        public string DownloadMode => SelectedCount < ZipThreshold ? "individuos" : "ZIP";

        public string DownloadTooltip => SelectedCount < ZipThreshold
            ? $"Guardar {SelectedCount} fotograma(s) como archivos individuales en una carpeta."
            : $"Guardar {SelectedCount} fotograma(s) como un archivo ZIP.";

        public bool IsIndividualDownload => SelectedCount > 0 && SelectedCount < 100;

        public string DownloadModeLabel => IsIndividualDownload ? "Descarga Individual" : "Descarga ZIP";

        partial void OnSelectedCountChanged(int value)
        {
            OnPropertyChanged(nameof(DownloadMode));
            OnPropertyChanged(nameof(DownloadTooltip));
            OnPropertyChanged(nameof(IsIndividualDownload));
            OnPropertyChanged(nameof(DownloadModeLabel));
        }

        [RelayCommand]
        private void ToggleFrame(FrameData? frame)
        {
            if (frame == null)
                return;
            frame.Selected = !frame.Selected;
            UpdateSelectedCount();
        }

        [RelayCommand]
        private void ToggleSelectAll()
        {
            var select = !IsAllSelected;
            foreach (var f in _main.Frames)
                f.Selected = select;
            UpdateSelectedCount();
        }

        private void UpdateSelectedCount()
        {
            SelectedCount = _main.Frames.Count(f => f.Selected);
            IsAllSelected = _main.Frames.Count > 0 && SelectedCount == _main.Frames.Count;
            SelectAllLabel = IsAllSelected ? "Deseleccionar Todos" : "Seleccionar Todos";
        }

        private static string Sanitize(string name) =>
            Regex.Replace(name, @"\.(mp4|mov|avi|webm)$", "", RegexOptions.IgnoreCase);

        private string BuildDefaultName(bool all)
        {
            var safe = Sanitize(VideoName);
            var suffix = all ? "todos" : "seleccionados";
            return $"{safe}-fotogramas-{suffix}.zip";
        }

        [RelayCommand]
        private async Task DownloadSelectedAsync()
        {
            var chosen = _main.Frames.Where(f => f.Selected).ToList();
            if (chosen.Count == 0)
                return;

            var progress = new Progress<double>(_ => { });

            if (chosen.Count < 100)
            {
                var folder = _dialogs.ShowFolderBrowserDialog();
                if (folder == null)
                    return;

                IsZipping = true;
                try
                {
                    await _zip.SaveIndividualFramesAsync(chosen, folder, _main.ExportFormat, progress);
                }
                finally
                {
                    IsZipping = false;
                }
            }
            else
            {
                var path = _dialogs.ShowSaveZipDialog(BuildDefaultName(chosen.Count == _main.Frames.Count));
                if (path == null)
                    return;

                IsZipping = true;
                try
                {
                    await _zip.CreateZipAsync(chosen, path, progress);
                }
                finally
                {
                    IsZipping = false;
                }
            }
        }

        [RelayCommand]
        private async Task DownloadAllAsync()
        {
            var all = _main.Frames.ToList();
            if (all.Count == 0)
                return;

            var path = _dialogs.ShowSaveZipDialog(BuildDefaultName(true));
            if (path == null)
                return;

            IsZipping = true;
            try
            {
                await _zip.CreateZipAsync(all, path, new Progress<double>(_ => { }));
            }
            finally
            {
                IsZipping = false;
            }
        }

        [RelayCommand]
        private void Reset() => _main.GoToUpload();
    }
}
