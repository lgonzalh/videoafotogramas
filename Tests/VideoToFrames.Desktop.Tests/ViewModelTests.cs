using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Moq;
using VideoAFotogramas.Models;
using VideoAFotogramas.Services;
using VideoAFotogramas.ViewModels;
using Xunit;

namespace VideoToFrames.Desktop.Tests
{
    public class ViewModelTests
    {
        private static T InvokePrivateStatic<T>(Type type, string methodName, params object[] args)
        {
            var method = type.GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static);
            if (method == null) throw new InvalidOperationException($"Method {methodName} not found on {type.Name}");
            return (T)method.Invoke(null, args)!;
        }

        // FormatFileSize tests

        [Fact]
        public void FormatFileSize_MB()
        {
            var result = InvokePrivateStatic<string>(typeof(UploadStepViewModel), "FormatFileSize", 1_048_576L);
            Assert.Equal("1.00 MB", result);
        }

        [Fact]
        public void FormatFileSize_GB()
        {
            var result = InvokePrivateStatic<string>(typeof(UploadStepViewModel), "FormatFileSize", 1_073_741_824L);
            Assert.Equal("1.00 GB", result);
        }

        [Fact]
        public void FormatFileSize_KB()
        {
            var result = InvokePrivateStatic<string>(typeof(UploadStepViewModel), "FormatFileSize", 2_048L);
            Assert.Equal("2.00 KB", result);
        }

        [Fact]
        public void FormatFileSize_Bytes()
        {
            var result = InvokePrivateStatic<string>(typeof(UploadStepViewModel), "FormatFileSize", 512L);
            Assert.Equal("512 B", result);
        }

        // FormatDuration tests

        [Fact]
        public void FormatDuration_WithMilliseconds()
        {
            var result = InvokePrivateStatic<string>(typeof(UploadStepViewModel), "FormatDuration", 65.5);
            Assert.Equal("0:01:05.500", result);
        }

        [Fact]
        public void FormatDuration_FullHours()
        {
            var result = InvokePrivateStatic<string>(typeof(UploadStepViewModel), "FormatDuration", 3661.750);
            Assert.Equal("1:01:01.750", result);
        }

        [Fact]
        public void FormatDuration_Short()
        {
            var result = InvokePrivateStatic<string>(typeof(UploadStepViewModel), "FormatDuration", 0.123);
            Assert.Equal("0:00:00.123", result);
        }

        // AboutViewModel tests

        [Fact]
        public void AboutViewModel_AppVersion()
        {
            var main = new MainViewModel(Mock.Of<IFFmpegService>(), Mock.Of<IZipService>(), Mock.Of<IDialogService>());
            var vm = new AboutViewModel(main);
            Assert.Equal("0.1.0", vm.AppVersion);
        }

        [Fact]
        public void AboutViewModel_MailToEmail()
        {
            var main = new MainViewModel(Mock.Of<IFFmpegService>(), Mock.Of<IZipService>(), Mock.Of<IDialogService>());
            var vm = new AboutViewModel(main);
            Assert.Equal("mailto:lgonzalh@outlook.com", vm.MailToEmail);
        }

        [Fact]
        public void AboutViewModel_Author()
        {
            var main = new MainViewModel(Mock.Of<IFFmpegService>(), Mock.Of<IZipService>(), Mock.Of<IDialogService>());
            var vm = new AboutViewModel(main);
            Assert.Equal("Luis Gonzalez", vm.Author);
        }

        // UploadStepViewModel integration tests

        [Fact]
        public async Task UploadStepViewModel_LoadFile_SetsFileSizeAndDuration()
        {
            // Arrange - create a temp .mp4 file
            var tempPath = Path.GetTempFileName();
            File.Delete(tempPath);
            var mp4Path = Path.ChangeExtension(tempPath, ".mp4");
            File.WriteAllText(mp4Path, "dummy");

            var mockFFmpeg = new Mock<IFFmpegService>();
            mockFFmpeg.Setup(x => x.GetVideoInfoAsync(It.IsAny<string>(), It.IsAny<System.Threading.CancellationToken>()))
                .ReturnsAsync(new VideoInfo { Duration = 125.5, Width = 1920, Height = 1080 });

            var main = new MainViewModel(mockFFmpeg.Object, Mock.Of<IZipService>(), Mock.Of<IDialogService>());
            var vm = new UploadStepViewModel(main, mockFFmpeg.Object, Mock.Of<IDialogService>());

            // Act
            await vm.LoadFileAsync(mp4Path);

            // Assert
            Assert.Equal("5 B", vm.VideoFileSizeText); // "dummy" is 5 bytes
            Assert.Equal("0:02:05.500", vm.VideoDurationText);
            Assert.Equal(125, vm.TotalFrames); // (int)125.5 = 125
            Assert.True(vm.HasFile);

            // Cleanup
            File.Delete(mp4Path);
        }
    }
}
