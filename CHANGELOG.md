<p align="center">
  <b>English</b> · <a href="CHANGELOG.es.md">Español</a>
</p>

# Changelog

All notable changes to Skywave are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/)
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.0] - 2026-11-30

Your favorites, now on your phone too.

### Added

- **Send to phone**: Favorites → Send to phone shows a QR code. Scan it with your phone's camera and
  the web version opens with your favorites added. The link can also be copied. Stations added by
  hand and stations that only stream over http are left out, because the web can't play them.

### Changed

- **Web version**: country and genre are now proper dropdowns that search as soon as you pick one,
  swiping the mini player or the big logo skips between favorites, and the Now playing page has a
  drifting background, a glowing beat while playing and the station's genres.

## [1.0.0] - 2026-11-30

Skywave reaches 1.0: a warmer first launch, your own stations, a version for your phone and a
lighter download.

### Added

- **Welcome screen** on first launch: choose your country and the genres you like, and Discover
  starts with stations for you. It can be skipped, and it doesn't appear if you already have
  favorites or recent stations.
- **Add your own stations** from the Favorites tab with a name and a stream link (http or https),
  for stations that are not in the Radio Browser catalog.
- **Mobile web version** at [ziahes.github.io/Skywave](https://ziahes.github.io/Skywave/): search,
  Discover, favorites, recent stations, themes and five languages. It can be added to the home
  screen and shows the station on the lock screen.

### Changed

- **Lighter download**: the video, subtitle and disc modules of the audio engine are no longer
  shipped. The portable version goes from 84.3 MB to 60.2 MB.

## [0.9.0] - 2026-11-30

Skywave speaks more languages and gets handier controls.

### Added

- **French, Portuguese and German**: the whole interface, including equalizer presets, shortcuts and
  theme names. On first launch Skywave follows the system language when it has it.
- **Previous / next** buttons on the Now playing page and in the player bar, to skip between your
  favorites (the media keys already did this).
- **Stream quality** on the Now playing page, such as "320 kbps · MP3", noting when Skywave switched
  to a better version of the station.
- **Mini player options** in Settings → General: keep it above other windows or not, three sizes and
  an opacity slider. The mouse wheel over the mini player changes the volume.

## [0.8.0] - 2026-11-29

Better sound, stations that keep working, and a fresh icon.

### Added

- **Even volume**: Skywave measures how loud each station is and gently turns it up or down, so
  switching stations no longer means reaching for the volume. A soft limiter keeps peaks clean. It
  can be turned off in Settings → Sound.
- **10-band equalizer**: vertical sliders from bass to treble (−12 to +12 dB). The presets fill the
  sliders as a starting point, every change is heard straight away, and Reset flattens them.
- **Best quality**: when Radio Browser lists the same station several times, Skywave plays the best
  quality version that works, and goes back to the original if it fails to start. It can be turned
  off in Settings → Sound.
- **Self-repairing favorites**: once a day Skywave checks your favorites. A moved link is updated
  quietly, and a station that stopped working is swapped for a working entry of the same station. A
  favorite that keeps failing while you listen is repaired and played again.
- **Visualizer styles**: Bars, Mirror, Wave, LED and Dots, chosen in Settings → General with a live
  preview of each one. The style applies to every visualizer.

### Changed

- **New icon**: the same sky and waves, now a glossy sphere with stars and without the dark square
  behind it, so it looks right on light taskbars too.

## [0.7.0] - 2026-11-29

New stations to find, and a way to enjoy them on the big screen.

### Added

- **Discover**: a new section with rows of stations picked for you. "Because you like…" follows the
  genres you listen to most (favorites count double), "Popular in…" shows your country's most played
  stations, "Trending now" what people are listening to, and "Surprise me" random stations with a
  button for others. Rows scroll sideways with arrows or Shift+wheel, and Refresh rebuilds them.
- **Ambient mode**: Now playing full screen on the monitor where Skywave is, with the artwork in
  large, a slowly drifting background, a visualizer along the bottom, and controls that appear when
  the mouse moves. Esc exits.
- **Open the song** on Spotify, YouTube, YouTube Music or Apple Music: round buttons on the Now
  playing page open the exact song, found with song.link, or a search when it isn't found. The
  player bar menu and the song history open the exact song too.

### Changed

- The **country and genre** dropdowns can be searched by typing, ignoring accents and capitals.
- Section shortcuts are now Ctrl+1…6, with Discover as Ctrl+2.

## [0.6.0] - 2026-11-29

Skywave now knows what's playing, and it shows.

### Added

- **Song recognition**: Skywave listens to a few seconds of the station and identifies the song
  with Shazam. It checks again right after the song should end, using its length from Apple's
  public catalog, so a new song shows up almost at once. No account needed.
- **Album covers** on the Now playing page: the cover of the recognized song fills the artwork,
  with the station logo small in the corner and the background tinted with its colors.
- **Beating artwork**: the artwork on the Now playing page pulses with the bass of the music.
- **Color themes**: besides the original Skywave theme, Amethyst, Emerald, Ember and Rose, and the
  mood themes Sunset, Ocean and Forest. Pick one in Settings → General and see it straight away.
- **Updates from the app**: Settings → About checks GitHub for a new version and installs it, from
  the installer or the portable version, then opens Skywave again.

### Changed

- **Station logos**: when a station's logo is missing, broken or tiny, Skywave looks for a bigger
  one on the station's website. Logos are kept in higher resolution and cached on disk, so they load
  at once the next time.
- The song shown is only the one Skywave recognizes; the texts stations send (often slogans or long
  notices) are no longer displayed.
- The "Live" label is gone from the player, and the station details line from the Now playing page.

### Fixed

- A long song name no longer overlaps the favorite button in the player bar.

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

[1.1.0]: https://github.com/Ziahes/Skywave/releases/tag/v1.1.0
[1.0.0]: https://github.com/Ziahes/Skywave/releases/tag/v1.0.0
[0.9.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.9.0
[0.8.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.8.0
[0.7.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.7.0
[0.6.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.6.0
[0.5.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.5.0
[0.4.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.4.0
[0.3.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.3.0
[0.2.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.2.0
[0.1.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.1.0
