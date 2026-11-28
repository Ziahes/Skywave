<p align="center">
  <b>English</b> · <a href="CHANGELOG.es.md">Español</a>
</p>

# Changelog

All notable changes to Skywave are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/)
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.5.0] - 2026-11-28

A complete redesign, a real visualizer and Discord.

### Added

- **New design** inspired by Spotify: a full-height sidebar with Now playing, Search, Favorites,
  Recent and Songs, large page titles over a soft gradient, and stations shown as cards with big
  logos, a hover play button and a favorite heart.
- **Now playing page**: the station artwork in large over a blurred background taken from its logo,
  with the song, details, a large visualizer and the playback controls. Playing a station from the
  lists opens it.
- **Real-time visualizer**: frequency bars that follow the music, shown in the player bar, on the
  Now playing page and in the mini player.
- **Discord Rich Presence**: "Listening to Skywave" with the song, the station, its logo and the
  elapsed time, with a switch in Settings.
- **Settings panel** like Golem's, with General, Sound, Notices, Discord, Shortcuts and About tabs.
  Changes are applied when saved, and Escape closes it.
- **About** section with the version and links to GitHub and Ko-fi.
- **Animations**: pages slide in, the settings panel zooms in and cards grow on hover.

### Changed

- **Mini player** redesigned with rounded corners, a favorite button and its own visualizer.
- Audio is now decoded by LibVLC and played through NAudio, which lets Skywave analyze it. The
  volume is applied by Skywave and keeps working with the equalizer.
- Shortcuts Ctrl+1…5 follow the new section order, starting with Now playing.

## [0.4.0] - 2026-11-28

Skywave on your desktop, and a proper installer.

### Added

- **Windows installer**: Start menu entry, optional desktop shortcut, launch at the end and
  uninstall from Windows Settings, which asks before deleting your favorites and settings.
- **Mini player**: a compact, always-on-top window with the station logo, song, play/stop and
  volume. It can be dragged anywhere and remembers its position. Open it from the player or the tray.
- **Media keys**: Play/Pause and Stop control playback, and Next/Previous switch between favorites,
  even while Skywave is hidden.
- **Song notices**: when the main window is hidden, a small card shows each new song for a few
  seconds. Clicking it opens Skywave, and it can be turned off in Settings.
- **Equalizer** with LibVLC's presets, translated and remembered between sessions.

### Fixed

- The portable version closed on launch: the audio engine was packed inside `Skywave.exe`, where it
  could not be found. It now ships in the `libvlc` folder, without the 32-bit files it never used.

## [0.3.0] - 2026-11-28

Skywave keeps playing in the background.

### Added

- **System tray**: Skywave lives in the tray, with Show, Play/Stop and Exit, and a tooltip with the
  current station and song. Closing the window keeps it playing; this can be turned off in Settings.
- **Automatic reconnection**: when a stream drops, Skywave retries up to five times with growing
  waits, and shows the progress in the player.
- **Copy or search the song**: copy the current song or search it on YouTube or Spotify from the
  player.
- **Song history**: a new Songs tab with the last 100 songs heard, their station and time, and the
  same copy and search actions.
- **Keyboard shortcuts**: Space (play/stop), Ctrl+F (search), Ctrl+D (favorite), Ctrl+1…4 (tabs),
  Ctrl+↑/↓ (volume) and Ctrl+Shift+C (copy the song), listed in Settings.

## [0.2.0] - 2026-11-28

Your stations, always at hand.

### Added

- **Favorites**: a heart on every station and in the player saves it to the new Favorites tab.
- **Recent stations**: the last 30 stations you listened to, in their own tab, with a button to
  clear the history.
- **Resume on launch**: the last station is ready in the player when Skywave opens.
- **Station logos** in the list and in the player, loaded in the background. Stations without a
  logo keep their initial.
- **Country and genre dropdowns** built from the Radio Browser catalog. Countries are shown in the
  app's language and genres are sorted by popularity. Picking one searches right away.

### Changed

- The window is now organized in three tabs: Search, Favorites and Recent.
- Searching by country now uses the country code, and by genre the exact tag, for more precise
  results.

## [0.1.0] - 2026-11-28

Skywave's first release.

### Added

- **Station search** by name, country and genre using the Radio Browser catalog, with automatic
  fallback between its servers.
- **Popular stations** load automatically when Skywave opens.
- **Playback** of internet radio streams with play/stop and volume control.
- **Now playing**: the current song is shown when the station sends it.
- **Bilingual interface** in English and Spanish, switchable instantly from Settings. The first
  time, Skywave follows the system language.
- **Settings memory**: the volume and language are saved between sessions.
- Dark interface and Skywave icon.

### Security

- Pinned `Tmds.DBus.Protocol` to 0.21.3 to avoid the vulnerability
  [GHSA-xrw6-gwf8-vvr9](https://github.com/advisories/GHSA-xrw6-gwf8-vvr9) inherited from Avalonia.

[0.5.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.5.0
[0.4.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.4.0
[0.3.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.3.0
[0.2.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.2.0
[0.1.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.1.0
