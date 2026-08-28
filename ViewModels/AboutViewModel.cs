using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace VideoAFotogramas.ViewModels
{
    public partial class AboutViewModel : ObservableObject
    {
        private readonly MainViewModel _main;

        public AboutViewModel(MainViewModel main)
        {
            _main = main;
        }

        public string AppName => "Video a JPG";
        public string AppVersion => "0.1.0";
        public string Author => "Luis Gonzalez";
        public string Role => "AI Engineer | Programmer | Entrepreneur";
        public string MailToEmail => $"mailto:{Email}";
        public string Description =>
            "Soy Luis Gonzalez, AI Engineer especializado en diseñar herramientas y plataformas que combinan " +
            "inteligencia humana e inteligencia artificial para ampliar las capacidades de los equipos de desarrollo.";
        public string Focus =>
            "Mi enfoque parte de una idea sencilla: la IA no debería limitarse a generar código; debe comprender el " +
            "proyecto, conservar su contexto y participar en su evolución de forma trazable.";
        public string Platforms => "Plataformas B2B,Micro-SaaS,Automatización, Integracion IA & LLMs, Herramientas Windows";
        public string TechStack =>
            ".NET C# · ASP.NET Core · PostgreSQL · Supabase · Kotlin · Android SDK · Python · Tkinter · " +
            "Excel Interop · OneDrive API · Ollama · SignalR · Tailwind CSS · Git · Firebase · Google Cloud Run";
        public string Email => "lgonzalh@outlook.com";
        public string GitHub => "https://github.com/lgonzalh";
        public string LinkedIn => "https://www.linkedin.com/in/lantonium/";
        public string WhatsApp => "https://wa.me/573246864991";
        public string Copyright => "© 2021–2026 Luis Gonzalez. Todos los derechos reservados.";

        [RelayCommand]
        private void Close() => _main.CloseAbout();

        [RelayCommand]
        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}