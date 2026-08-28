using System.Windows;
using VideoAFotogramas.Services;
using VideoAFotogramas.ViewModels;

namespace VideoAFotogramas
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var ffmpeg = new FFmpegService();
            var zip = new ZipService();
            var dialogs = new DialogService();
            DataContext = new MainViewModel(ffmpeg, zip, dialogs);
        }
    }
}
