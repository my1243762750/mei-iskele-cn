# mei-iskele-cn

Keep apps, desktop categories and widgets together in one Windows dock.

**Current version 1.2.6** · Windows 10 / 11 x64 · Simplified Chinese by default

[简体中文](README.md) · [Changelog](CHANGELOG.md) · [Report an issue](https://github.com/my1243762750/mei-iskele-cn/issues)

![Dock with apps, categories, screen time and system status](docs/media/mei-iskele-cn/v1.2.6/dock-overview.png)

## 1. Install and start

Currently, [build the installer from source](docs/DEVELOPMENT.md#build-and-test), then run `dist/IskeleCNSetup-1.2.6.exe`. Windows lists the app as **Iskele-CN**.

For English, open **设置 → 常规 → 界面语言 → English**. New installations hide desktop icons and the Windows taskbar while the dock runs. Both options are available under **Settings → Dock**.

![Dock preferences, including desktop icon and Windows taskbar visibility](docs/media/mei-iskele-cn/v1.2.6/dock-settings.png)

## 2. Organize desktop items

**Folder icon → Manage categories… → New category → enter a name → Save.**

![Creating a category in the current manager](docs/media/mei-iskele-cn/v1.2.6/category-create.png)

Select a category and choose **Add files…** or **Add folder…**, or drop items into its list. Double-click an item to open it.

![Category manager with native file and Windows system icons](docs/media/mei-iskele-cn/v1.2.6/categories-zh-CN.png)

Rename or remove the category at the top right. To migrate a Pickets layout, choose **Import Pickets categories…** at the bottom left and select `layout.json`.

## 3. Choose widgets and magnification

**Right-click an empty dock area → Edit widgets…**. Click a card to add or remove it and use its arrow for options. Find hover magnification under **Apps & Files → Applications**. There are 79 built-in widgets.

![Widget catalog and app magnification options](docs/media/mei-iskele-cn/v1.2.6/widget-settings.png)

Click **Screen time** in the dock to see daily, hourly and per-app usage.

<p align="center">
  <img src="docs/media/mei-iskele-cn/v1.2.6/screen-time.png" alt="Screen time detail panel" width="410" />
</p>

## 4. Personalize the appearance

**Right-click an empty dock area → Settings… → Appearance** to change theme, accent, size and spacing.

![Appearance preferences](docs/media/mei-iskele-cn/v1.2.6/appearance.png)

The category manager follows the selected theme.

![Category manager in the light theme](docs/media/mei-iskele-cn/v1.2.6/categories-light.png)

<sub>Images show the 1.2.6 interface in Simplified Chinese, rendered with sample categories, files and usage data.</sub>

## Quit, uninstall and develop

- **Quit** from the dock's context menu to restore desktop icon and taskbar visibility.
- **Uninstall** via Windows Settings → Apps → Installed apps → Iskele-CN.
- **Develop** with the [build and test guide](docs/DEVELOPMENT.md#build-and-test).

Based on [Iskele v1.0.3](https://github.com/iskele-dock/iskele/tree/c5b662dc2672da15b61995e727605bfa72f8eb17). Upstream history and copyright notices are retained. Distributed under [GPL-3.0](LICENSE), with [third-party notices](THIRD-PARTY-NOTICES.md).
