<p align="center">
  <b>English</b> · <a href="CHANGELOG.es.md">Español</a>
</p>

# Changelog

All notable changes to Skywave are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/)
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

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

[0.1.0]: https://github.com/Ziahes/Skywave/releases/tag/v0.1.0
