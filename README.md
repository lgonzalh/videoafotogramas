# Video a fotogramas

<img width="947" height="773" alt="v2f" src="https://github.com/user-attachments/assets/f1a27c62-fe1f-4cd1-81b7-6c2c29f013d6" />

Aplicación de escritorio para Windows (WPF / .NET 10) que extrae fotogramas
de archivos de vídeo usando ffmpeg y ffprobe.

## Características

- Extracción por intervalo configurable (1–60 segundos).
- Formatos de salida JPEG (alta calidad) y PNG (lossless).
- Conserva la resolución nativa del vídeo (sin escalado).
- Arrastrar y soltar el vídeo (MP4) o selección por diálogo.
- Selección individual de fotogramas antes de exportar.
- Exportación como archivos individuales (<100) o archivo ZIP (≥100).

## Requisitos

- Windows 10 / 11.
- .NET 10 SDK / Runtime.
- ffmpeg.exe y ffprobe.exe incluidos en `ffmpeg/` (quedan incrustados en el ejecutable; también se admiten sueltos o en `PATH`).

## Compilar y ejecutar

```bash
dotnet build
dotnet run --project VideoToFrames.Desktop.csproj
```

Publicar versión de escritorio (win-x64, archivo único):

```bash
dotnet publish /p:PublishProfile=Properties/PublishProfiles/FolderProfile.pubxml
# Salida: bin/videoafotogramas.exe (archivo único)
```

## Estructura del proyecto

- `Views/` y `ViewModels/` — interfaz y lógica (MVVM con CommunityToolkit.Mvvm).
- `Services/` — `FFmpegService`, `ZipService`, `DialogService`.
- `Models/` — `FrameData`, `VideoFileInfo`.
- `Controls/` — cabecera de la aplicación.
- `Converters/` — conversores WPF.
- `ffmpeg/` — binarios ffmpeg/ffprobe.
- `Assets/` — icono y recursos visuales.
- `Properties/PublishProfiles/` — perfiles de publicación.

## Licencia

Todos los derechos reservados. Véase [License.md](License.md).

Contacto: lgonzalh@outlook.com
