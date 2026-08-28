using CommunityToolkit.Mvvm.ComponentModel;

namespace VideoAFotogramas.Models
{
    public partial class FrameData : ObservableObject
    {
        public string Id { get; set; } = string.Empty;
        public byte[] ImageData { get; set; } = Array.Empty<byte>();

        [ObservableProperty]
        private bool _selected;
    }

    public class VideoFileInfo
    {
        public string FullPath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public double DurationSeconds { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public record FrameExtractionProgress(int Current, int Total, double Percent, string Text);
}
