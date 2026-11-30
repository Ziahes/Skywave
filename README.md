<p align="center">
  <b>English</b> · <a href="README.es.md">Español</a>
</p>

<p align="center">
  <img src="src/Skywave/Assets/skywave.svg" alt="Skywave" width="140" />
</p>

<h1 align="center">SKYWAVE</h1>
<p align="center"><b>Internet radio for your desktop.</b><br/>Thousands of stations. One double-click away.</p>


https://github.com/user-attachments/assets/045204ee-b723-48ec-beb1-5d66786ab180


---

Skywave is a desktop app for listening to **internet radio stations from all over the world**.
It searches the free, community-driven [Radio Browser](https://www.radio-browser.info) catalog,
so you can find a station by name, country or genre and start listening in seconds.

## ✨ Features

- 🎨 **Spotify-style design**: a full-height sidebar, station cards with big logos and smooth animations.
- 🎤 **Song recognition**: Skywave listens to the station and tells you which song is playing, with its album cover.
- 💿 **Now playing page**: the album cover or station artwork in large, beating with the bass, over a blurred background in its own colors.
- 🧭 **Discover**: rows of stations picked for you, from the genres and country you listen to most, plus what's trending and random surprises.
- 🖥️ **Ambient mode**: Now playing full screen, with a drifting background and the visualizer, ideal for a second screen or a TV.
- 🎧 **Open the song** on Spotify, YouTube, YouTube Music or Apple Music with one click.
- 🌈 **Color themes**: Skywave plus seven more, like Amethyst, Emerald, Sunset or Ocean, previewed live.
- ⬆️ **Updates from the app**: check for a new version and install it without leaving Skywave.
- 📊 **Real-time visualizer** in five styles (Bars, Mirror, Wave, LED and Dots), in the player, the Now playing page, the mini player and ambient mode.
- 🎮 **Discord**: shows "Listening to Skywave" with the station, song and logo on your Discord profile.
- 🔎 **Station search** by name, with country and genre dropdowns you can also type into.
- 🔥 **Popular stations on launch**, so there is always something to listen to.
- ❤️ **Favorites**: save your stations with a heart and keep them one click away, and send them to your phone with a QR code.
- ➕ **Your own stations**: add any station with its stream link, even if it is not in the catalog.
- 👋 **Welcome screen**: on first launch, pick your country and favorite genres and Discover fills up with stations for you.
- 🕘 **Recent stations**: your listening history, ready to play again.
- ⏯️ **Pick up where you left off**: your last station is waiting when you open Skywave.
- 🖼️ **Station logos** in the list and in the player, looked up in the best quality available.
- 📜 **Song history**: the last 100 songs you heard, with their station and time.
- 🗔 **Lives in the tray**: keeps playing when you close the window, with controls from the tray icon.
- 🔁 **Automatic reconnection** when a station drops.
- ⌨️ **Keyboard shortcuts** for playback, search, favorites, tabs and volume.
- 🎹 **Media keys**: play, stop and skip between favorites from your keyboard, even in the background.
- 🔔 **Song notices**: a small card announces each new song while Skywave is hidden.
- 🪟 **Mini player**: a compact window with the station, song, play and volume, in three sizes, with adjustable opacity and volume on the mouse wheel.
- ⏭️ **Previous / next**: skip between your favorites from the player, like the radio in a car.
- 📶 **Stream quality** shown on the Now playing page, such as "320 kbps · MP3".
- 🎚️ **10-band equalizer**: move each band yourself or start from presets like Pop, Rock, Classical or Full bass.
- 🔈 **Even volume**: every station sounds about as loud as the others, without touching the volume.
- 💎 **Best quality**: plays the best version of a station when the catalog lists it several times.
- 🩺 **Self-repairing favorites**: a favorite that stops working is swapped for a working link of the same station.
- 🔊 **Volume control** that Skywave remembers between sessions.
- 🌍 **Five languages**: English, Spanish, French, Portuguese and German, switchable instantly from Settings.
- ⚙️ **Settings panel** with General, Sound, Notices, Discord, Shortcuts and About sections.
- 🌙 **Clean dark interface**, built with Avalonia.

## 📱 On your phone

Skywave also has a web version for mobile: **[ziahes.github.io/Skywave](https://ziahes.github.io/Skywave/)**.
Open it in your phone's browser and add it to your home screen to use it like an app.
It has search, Discover, favorites, recent stations and themes; song recognition, the equalizer and
the other desktop-only features stay in the Windows app.

To take your favorites with you, open **Favorites → Send to phone** in the desktop app and scan the code
with your phone's camera.

## 📥 Download

Get it from the [Releases](https://github.com/Ziahes/Skywave/releases/latest) page. No .NET installation required.

- **Installer** (`Skywave-Setup-…-win-x64.exe`, recommended): adds Skywave to the Start menu, can create a
  desktop shortcut and can be uninstalled from Windows Settings.
- **Portable** (`Skywave-…-win-x64.zip`): extract it anywhere and run `Skywave.exe`.

Requires Windows 10 or 11 (64-bit).

## 🛠️ Build from source

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Ziahes/Skywave.git
cd Skywave
dotnet run --project src/Skywave
```

You can also open `Skywave.slnx` in Visual Studio 2022/2026 or Rider.

To build the portable Windows version:

```bash
dotnet publish src/Skywave -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o publish/win-x64
```

The `libvlc` folder next to `Skywave.exe` contains the audio engine and must be shipped with it.

To build the installer, publish first and then compile the script with [Inno Setup 6](https://jrsoftware.org/isinfo.php):

```bash
ISCC.exe installer/skywave.iss
```

## 📁 Project structure

```
Skywave/
├─ src/
│  └─ Skywave/            Avalonia app (MVVM)
│     ├─ Localization/    Interface texts in five languages
│     ├─ Models/
│     ├─ Services/        Radio Browser, audio and spectrum analysis, song recognition, updates, Discord and settings
│     ├─ Themes/          Color themes
│     ├─ ViewModels/
│     ├─ Views/           Main window, mini player, song notice and visualizer
│     └─ Assets/
├─ installer/             Windows installer script (Inno Setup)
└─ web/                   Mobile web version (PWA)
```

- **Adding or fixing texts**: edit `src/Skywave/Localization/UiText.cs` (the same text in every language).

## 💾 Where data is stored

- Windows: `%APPDATA%\Skywave\`

Inside you will find `settings.json`, with your volume, language and theme, and `library.json`, with your favorites, recent stations and song history.
Station logos are cached in `%LOCALAPPDATA%\Skywave\Logos\`.

## 🙌 Credits

- Station catalog by [Radio Browser](https://www.radio-browser.info), a free community project.
- Audio playback by [LibVLC](https://www.videolan.org/vlc/libvlc.html) through [LibVLCSharp](https://code.videolan.org/videolan/LibVLCSharp) (LGPL-2.1).
- Audio output and analysis with [NAudio](https://github.com/naudio/NAudio).
- Interface built with [Avalonia](https://avaloniaui.net).
- Song links by [song.link](https://odesli.co) (Odesli).
- Song recognition adapted from [ShazamIO](https://github.com/shazamio/ShazamIO) and [shazamio-core](https://github.com/shazamio/shazamio-core) (MIT). See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
  Skywave is not affiliated with Shazam or Apple; recognition uses an unofficial service that may stop working at any time.

## ☕ Support

Skywave is free and open source. If it's useful to you and you'd like to support its development, you can buy me a coffee:

[![Support Skywave on Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20Skywave-FF5E5B?logo=ko-fi&logoColor=white&style=for-the-badge)](https://ko-fi.com/ziahes)

## 📜 License

[MIT](LICENSE) · [Changelog](CHANGELOG.md)
