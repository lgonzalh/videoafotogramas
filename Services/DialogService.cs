using System.IO;

namespace VideoAFotogramas.Services
{
    public interface IDialogService
    {
        string? ShowOpenVideoDialog();
        string? ShowSaveZipDialog(string defaultName);
        string? ShowFolderBrowserDialog(string description = "Selecciona una carpeta");
    }

    public class DialogService : IDialogService
    {
        public string? ShowOpenVideoDialog()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Selecciona un video MP4",
                Filter = "Archivos de video MP4 (*.mp4)|*.mp4|Todos los archivos (*.*)|*.*",
                CheckFileExists = true
            };
            return dlg.ShowDialog() == true ? dlg.FileName : null;
        }

        public string? ShowSaveZipDialog(string defaultName)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Guardar fotogramas como ZIP",
                Filter = "Archivo ZIP (*.zip)|*.zip",
                FileName = defaultName,
                AddExtension = true,
                OverwritePrompt = true
            };
            return dlg.ShowDialog() == true ? dlg.FileName : null;
        }

        public string? ShowFolderBrowserDialog(string description = "Selecciona una carpeta")
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = description,
                CheckFileExists = false,
                ValidateNames = false,
                FileName = "Selecciona una carpeta"
            };
            if (dlg.ShowDialog() == true)
                return Path.GetDirectoryName(dlg.FileName);
            return null;
        }
    }
}

