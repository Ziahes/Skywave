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
- 🎤 **Reconocimiento de canciones**: Skywave escucha la emisora y te dice qué canción suena, con la portada del disco.
- 💿 **Página Reproduciendo**: la portada del disco o la carátula de la emisora en grande, latiendo con los graves, sobre un fondo difuminado con sus colores.
- 🧭 **Descubrir**: filas de emisoras elegidas para ti, según los géneros y el país que más escuchas, más tendencias y sorpresas al azar.
- 🖥️ **Modo ambiente**: Reproduciendo a pantalla completa, con fondo en movimiento y visualizador, ideal para un segundo monitor o una tele.
- 🎧 **Abre la canción** en Spotify, YouTube, YouTube Music o Apple Music con un clic.
- 🌈 **Temas de color**: Skywave y siete más, como Amatista, Esmeralda, Atardecer u Océano, con vista previa al momento.
- ⬆️ **Actualizaciones desde la app**: busca una versión nueva e instálala sin salir de Skywave.
- 📊 **Visualizador en tiempo real** con cinco estilos (Barras, Espejo, Onda, LED y Puntos), en el reproductor, en Reproduciendo, en el mini reproductor y en el modo ambiente.
- 🎮 **Discord**: muestra "Escuchando Skywave" con la emisora, la canción y el logo en tu perfil de Discord.
- 🔎 **Búsqueda de emisoras** por nombre, con desplegables de país y género en los que también puedes escribir.
- 🔥 **Emisoras populares al abrir**, para que siempre haya algo que escuchar.
- ❤️ **Favoritas**: guarda tus emisoras con un corazón, tenlas a un clic y pásalas al móvil con un código QR.
- ➕ **Tus propias emisoras**: añade cualquier emisora con su enlace, aunque no esté en el catálogo.
- 👋 **Pantalla de bienvenida**: la primera vez, elige tu país y tus géneros favoritos y Descubrir se llena de emisoras para ti.
- 🕘 **Recientes**: tu historial de escucha, listo para volver a sonar.
- ⏯️ **Sigue donde lo dejaste**: tu última emisora te espera al abrir Skywave.
- 🖼️ **Logos de las emisoras** en la lista y en el reproductor, buscados en la mejor calidad posible.
- 📜 **Historial de canciones**: las últimas 100 canciones que has escuchado, con su emisora y su hora.
- 🗔 **Vive en la bandeja**: sigue sonando al cerrar la ventana, con controles desde el icono.
- 🔁 **Reconexión automática** cuando una emisora se corta.
- ⌨️ **Atajos de teclado** para reproducir, buscar, favoritas, pestañas y volumen.
- 🎹 **Teclas multimedia**: reproduce, detén y salta entre favoritas desde el teclado, incluso en segundo plano.
- 🔔 **Avisos de canción**: una pequeña tarjeta anuncia cada canción nueva mientras Skywave está oculto.
- 🪟 **Mini reproductor**: una ventana compacta con la emisora, la canción, play y volumen, en tres tamaños, con opacidad ajustable y volumen con la rueda del ratón.
- ⏭️ **Anterior / siguiente**: salta entre tus favoritas desde el reproductor, como en la radio del coche.
- 📶 **Calidad de la emisora** a la vista en Reproduciendo, por ejemplo "320 kbps · MP3".
- 🎚️ **Ecualizador de 10 bandas**: mueve cada banda a tu gusto o parte de ajustes como Pop, Rock, Clásica o Graves potentes.
- 🔈 **Volumen igualado**: todas las emisoras suenan más o menos igual de fuerte, sin tocar el volumen.
- 💎 **Mejor calidad**: pone la mejor versión de una emisora cuando el catálogo la tiene varias veces.
- 🩺 **Favoritas que se arreglan solas**: si una favorita deja de funcionar, se cambia por un enlace que funcione de la misma emisora.
- 🔊 **Control de volumen** que Skywave recuerda entre sesiones.
- 🌍 **Cinco idiomas**: inglés, español, francés, portugués y alemán, que se cambian al momento desde Ajustes.
- ⚙️ **Panel de ajustes** con secciones General, Sonido, Avisos, Discord, Atajos y Acerca de.
- 🌙 **Interfaz oscura y limpia**, hecha con Avalonia.

## 📱 En el móvil

Skywave también tiene una versión web para el móvil: **[ziahes.github.io/Skywave](https://ziahes.github.io/Skywave/)**.
Ábrela en el navegador del móvil y añádela a la pantalla de inicio para usarla como una app.
Tiene búsqueda, Descubrir, favoritas, recientes y temas; el reconocimiento de canciones, el ecualizador
y el resto de funciones de escritorio se quedan en la app de Windows.

Para llevarte tus favoritas, abre **Favoritas → Llevar al móvil** en la app de escritorio y escanea el código
con la cámara del móvil.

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
│     ├─ Localization/    Textos de la interfaz en cinco idiomas
│     ├─ Models/
│     ├─ Services/        Radio Browser, audio y análisis de frecuencias, reconocimiento de canciones, actualizaciones, Discord y ajustes
│     ├─ Themes/          Temas de color
│     ├─ ViewModels/
│     ├─ Views/           Ventana principal, mini reproductor, aviso de canción y visualizador
│     └─ Assets/
├─ installer/             Script del instalador de Windows (Inno Setup)
└─ web/                   Versión web para el móvil (PWA)
```

- **Añadir o corregir textos**: edita `src/Skywave/Localization/UiText.cs` (el mismo texto en cada idioma).

## 💾 Dónde se guardan los datos

- Windows: `%APPDATA%\Skywave\`

Dentro encontrarás `settings.json`, con tu volumen, tu idioma y tu tema, y `library.json`, con tus favoritas, tus emisoras recientes y el historial de canciones.
Los logos de las emisoras se guardan en `%LOCALAPPDATA%\Skywave\Logos\`.

## 🙌 Créditos

- Catálogo de emisoras de [Radio Browser](https://www.radio-browser.info), un proyecto libre de la comunidad.
- Reproducción de audio con [LibVLC](https://www.videolan.org/vlc/libvlc.html) a través de [LibVLCSharp](https://code.videolan.org/videolan/LibVLCSharp) (LGPL-2.1).
- Salida y análisis de audio con [NAudio](https://github.com/naudio/NAudio).
- Interfaz hecha con [Avalonia](https://avaloniaui.net).
- Enlaces a las canciones con [song.link](https://odesli.co) (Odesli).
- Reconocimiento de canciones adaptado de [ShazamIO](https://github.com/shazamio/ShazamIO) y [shazamio-core](https://github.com/shazamio/shazamio-core) (MIT). Ver [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
  Skywave no está afiliado a Shazam ni a Apple; el reconocimiento usa un servicio no oficial que puede dejar de funcionar en cualquier momento.

## ☕ Apoyo

Skywave es gratuito y de código abierto. Si te resulta útil y quieres apoyar su desarrollo, puedes invitarme a un café:

[![Apoya Skywave en Ko-fi](https://img.shields.io/badge/Ko--fi-Apoya%20Skywave-FF5E5B?logo=ko-fi&logoColor=white&style=for-the-badge)](https://ko-fi.com/ziahes)

## 📜 Licencia

[MIT](LICENSE) · [Historial de cambios](CHANGELOG.es.md)
