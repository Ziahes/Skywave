<p align="center">
  <a href="README.md">English</a> · <b>Español</b>
</p>

<p align="center">
  <img src="src/Skywave/Assets/skywave.svg" alt="Skywave" width="140" />
</p>

<h1 align="center">SKYWAVE</h1>
<p align="center"><b>Radio por internet para tu escritorio.</b><br/>Miles de emisoras. A un doble clic.</p>

---

Skywave es una aplicación de escritorio para escuchar **emisoras de radio por internet de todo el mundo**.
Busca en el catálogo libre de [Radio Browser](https://www.radio-browser.info), mantenido por la comunidad,
así que puedes encontrar una emisora por nombre, país o género y empezar a escucharla en segundos.

## ✨ Funciones

- 🎨 **Diseño al estilo Spotify**: barra lateral de arriba abajo, tarjetas de emisoras con logos grandes y animaciones suaves.
- 💿 **Página Reproduciendo**: la carátula de la emisora en grande, sobre un fondo difuminado con sus colores.
- 📊 **Visualizador en tiempo real**: barras de frecuencia que siguen la música, en el reproductor, en Reproduciendo y en el mini reproductor.
- 🎮 **Discord**: muestra "Escuchando Skywave" con la emisora, la canción y el logo en tu perfil de Discord.
- 🔎 **Búsqueda de emisoras** por nombre, con desplegables de país y género sacados del catálogo real.
- 🔥 **Emisoras populares al abrir**, para que siempre haya algo que escuchar.
- ❤️ **Favoritas**: guarda tus emisoras con un corazón y tenlas a un clic.
- 🕘 **Recientes**: tu historial de escucha, listo para volver a sonar.
- ⏯️ **Sigue donde lo dejaste**: tu última emisora te espera al abrir Skywave.
- 🖼️ **Logos de las emisoras** en la lista y en el reproductor.
- 🎵 **Canción actual**: muestra lo que suena (o lo que envíe la emisora) a medida que cambia.
- 📋 **Copia o busca la canción** en YouTube o Spotify con un clic.
- 📜 **Historial de canciones**: las últimas 100 canciones que has escuchado, con su emisora y su hora.
- 🗔 **Vive en la bandeja**: sigue sonando al cerrar la ventana, con controles desde el icono.
- 🔁 **Reconexión automática** cuando una emisora se corta.
- ⌨️ **Atajos de teclado** para reproducir, buscar, favoritas, pestañas y volumen.
- 🎹 **Teclas multimedia**: reproduce, detén y salta entre favoritas desde el teclado, incluso en segundo plano.
- 🔔 **Avisos de canción**: una pequeña tarjeta anuncia cada canción nueva mientras Skywave está oculto.
- 🪟 **Mini reproductor**: una ventana compacta y siempre encima con la emisora, la canción, play y volumen.
- 🎚️ **Ecualizador** con ajustes como Pop, Rock, Clásica o Graves potentes.
- 🔊 **Control de volumen** que Skywave recuerda entre sesiones.
- 🌍 **Bilingüe**: interfaz en inglés y español, que se cambia al momento desde Ajustes.
- ⚙️ **Panel de ajustes** con secciones General, Sonido, Avisos, Discord, Atajos y Acerca de.
- 🌙 **Interfaz oscura y limpia**, hecha con Avalonia.

## 📥 Descarga

Descárgalo desde la página de [Releases](https://github.com/Ziahes/Skywave/releases/latest). No necesita instalar .NET.

- **Instalador** (`Skywave-Setup-…-win-x64.exe`, recomendado): añade Skywave al menú Inicio, puede crear un
  acceso en el escritorio y se desinstala desde la Configuración de Windows.
- **Portable** (`Skywave-…-win-x64.zip`): descomprímelo donde quieras y ejecuta `Skywave.exe`.

Necesita Windows 10 u 11 (64 bits).

## 🛠️ Compilar desde el código

Requisitos: [SDK de .NET 10](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Ziahes/Skywave.git
cd Skywave
dotnet run --project src/Skywave
```

También puedes abrir `Skywave.slnx` en Visual Studio 2022/2026 o Rider.

Para crear la versión portable de Windows:

```bash
dotnet publish src/Skywave -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o publish/win-x64
```

La carpeta `libvlc` que queda junto a `Skywave.exe` contiene el motor de audio y tiene que distribuirse con él.

Para crear el instalador, publica primero y luego compila el script con [Inno Setup 6](https://jrsoftware.org/isinfo.php):

```bash
ISCC.exe installer/skywave.iss
```

## 📁 Estructura del proyecto

```
Skywave/
├─ src/
│  └─ Skywave/            App de Avalonia (MVVM)
│     ├─ Localization/    Textos en inglés y español
│     ├─ Models/
│     ├─ Services/        Radio Browser, audio y análisis de frecuencias, teclas multimedia, Discord y ajustes
│     ├─ ViewModels/
│     ├─ Views/           Ventana principal, mini reproductor, aviso de canción y visualizador
│     └─ Assets/
└─ installer/             Script del instalador de Windows (Inno Setup)
```

- **Añadir o corregir textos**: edita `src/Skywave/Localization/UiText.cs` (el mismo texto en los dos idiomas).

## 💾 Dónde se guardan los datos

- Windows: `%APPDATA%\Skywave\`

Dentro encontrarás `settings.json`, con tu volumen y tu idioma, y `library.json`, con tus favoritas, tus emisoras recientes y el historial de canciones.

## 🙌 Créditos

- Catálogo de emisoras de [Radio Browser](https://www.radio-browser.info), un proyecto libre de la comunidad.
- Reproducción de audio con [LibVLC](https://www.videolan.org/vlc/libvlc.html) a través de [LibVLCSharp](https://code.videolan.org/videolan/LibVLCSharp) (LGPL-2.1).
- Salida y análisis de audio con [NAudio](https://github.com/naudio/NAudio).
- Interfaz hecha con [Avalonia](https://avaloniaui.net).

## ☕ Apoyo

Skywave es gratuito y de código abierto. Si te resulta útil y quieres apoyar su desarrollo, puedes invitarme a un café:

[![Apoya Skywave en Ko-fi](https://img.shields.io/badge/Ko--fi-Apoya%20Skywave-FF5E5B?logo=ko-fi&logoColor=white&style=for-the-badge)](https://ko-fi.com/ziahes)

## 📜 Licencia

[MIT](LICENSE) · [Historial de cambios](CHANGELOG.es.md)
