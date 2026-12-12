# mei-iskele-cn

An open-source dock for Windows 10 and 11, based on [Iskele v1.0.3](https://github.com/iskele-dock/iskele/tree/c5b662dc2672da15b61995e727605bfa72f8eb17). It defaults to Simplified Chinese and can also be used in English or Turkish.

[简体中文](README.md) · [Release notes](docs/RELEASE_NOTES.md) · [Build and test](docs/DEVELOPMENT.md#build-and-test)

## Features

- **Categories.** Open the folder next to Start to reach grouped apps, files, folders, and Windows shell locations. Entries show their icons as menus open. The category manager can import a Pickets `layout.json`.
- **App switching.** Pin apps, switch between their windows, and view window previews. Hover magnification stays active across gaps between icons and eases back when the pointer leaves the dock.
- **Dock layouts and widgets.** Use a bar or a floating layout at the top or bottom of the screen. Add widgets for clocks, media controls, weather, or system status.
- **Desktop and taskbar.** New installations hide Windows desktop icons and the native taskbar while the dock runs. Quitting restores their prior visibility. Both settings are available in the dock's Visibility menu.

## Install

Requires x64 Windows 10 version 2004 (build 19041) or newer. Look for `IskeleCNSetup-<version>.exe` and its SHA-256 checksum in [Releases](https://github.com/my1243762750/mei-iskele-cn/releases), or [build the installer](docs/DEVELOPMENT.md#build-and-test) from source.

Windows lists the installed app as **Iskele-CN**. It installs per user in `%LocalAppData%\Programs\Iskele-CN` and stores data in `%AppData%\Iskele-CN`. To switch to English, open **设置 → 常规 → 界面语言** (Settings → General → Interface language). To uninstall, choose Iskele-CN under **Settings → Apps → Installed apps**. The uninstaller offers to remove local data.

## License

Distributed under the [GNU GPL v3](LICENSE), with the upstream history and copyright notices retained. See [third-party notices](THIRD-PARTY-NOTICES.md) for dependencies and assets.
