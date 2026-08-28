using System.Windows;
using System.Windows.Controls;
using VideoAFotogramas.ViewModels;

namespace VideoAFotogramas.Views
{
    public partial class UploadStepView : UserControl
    {
        public UploadStepView()
        {
            InitializeComponent();
        }

        private void DropArea_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DataContext is UploadStepViewModel vm)
                vm.SelectFileCommand.Execute(null);
        }

        private void DropArea_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }

        private async void DropArea_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop) &&
                DataContext is UploadStepViewModel vm)
            {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                    await vm.LoadFileAsync(files[0]);
            }
        }
    }
}
