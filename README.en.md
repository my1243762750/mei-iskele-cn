# mei-iskele-cn

Keep apps, desktop categories and widgets together in one dock.

**1.2.6** · Windows 10 / 11 x64 · Simplified Chinese by default

[简体中文](README.md) · [Changelog](CHANGELOG.md) · [Build guide](docs/DEVELOPMENT.md#build-and-test) · [Report an issue](https://github.com/my1243762750/mei-iskele-cn/issues)

![Dock overview with category access, screen time, system status and clock](docs/media/mei-iskele-cn/v1.2.6/dock-overview.png)

## 1. Install and start

[Build the installer](docs/DEVELOPMENT.md#build-and-test), run `dist/IskeleCNSetup-1.2.6.exe`, then start **Iskele-CN**.

## 2. Create a category and add items

**Click the folder beside Start → Manage categories…**

**① Choose New category, enter a name → Save.**

![Enter a name and save the new category](docs/media/mei-iskele-cn/v1.2.6/category-create.png)

**② The new category is selected → choose Add files… or Add folder…**

![New empty category with file and folder buttons at the bottom](docs/media/mei-iskele-cn/v1.2.6/category-empty.png)

**③ Double-click an item to open it. Files can also be dropped into the list.**

![Native item icons with rename and remove actions at the top right](docs/media/mei-iskele-cn/v1.2.6/categories-zh-CN.png)

For a Pickets layout, choose **Import Pickets categories…** and select `layout.json`.

## 3. Hide desktop icons and the Windows taskbar

**Right-click an empty dock area → Settings… → Dock → set both options to Hide.**

![Taskbar and desktop icon visibility options in Dock settings](docs/media/mei-iskele-cn/v1.2.6/dock-settings.png)

New installations enable both options. Quitting restores the previous visibility.

## 4. Add widgets and adjust magnification

**Right-click an empty dock area → Edit widgets… → click a card to add it, or its arrow to configure it.**

Find magnification under **Apps & Files → Applications → Hover magnification**.

![Catalog of 79 widgets with magnification settings in the Applications card](docs/media/mei-iskele-cn/v1.2.6/widget-settings.png)

**Click Screen time in the dock → view daily, hourly and per-app usage.**

<p align="center">
  <img src="docs/media/mei-iskele-cn/v1.2.6/screen-time.png" alt="Screen time panel with daily and hourly charts and app usage" width="410" />
</p>

## 5. Change the theme

**Settings… → Appearance → choose theme, accent and size.**

![Appearance settings with theme, accent, size and spacing](docs/media/mei-iskele-cn/v1.2.6/appearance.png)

The category manager follows the theme.

![Category manager in the light theme](docs/media/mei-iskele-cn/v1.2.6/categories-light.png)

<details>
<summary>Language, startup, quitting and uninstalling</summary>

**设置… → 常规 → 界面语言 → English** switches to English. The same page has the Windows sign-in startup option.

![General preferences with language and startup options](docs/media/mei-iskele-cn/v1.2.6/general-settings.png)

- Quit using **Quit Iskele-CN** in the dock's context menu.
- Uninstall via Windows Settings → Apps → Installed apps → Iskele-CN.

</details>

<sub>All 10 images show the 1.2.6 interface in Simplified Chinese, rendered with sample categories, files and usage data. Click an image to enlarge it.</sub>

Based on [Iskele v1.0.3](https://github.com/iskele-dock/iskele/tree/c5b662dc2672da15b61995e727605bfa72f8eb17). Upstream history and copyright notices are retained. Distributed under [GPL-3.0](LICENSE), with [third-party notices](THIRD-PARTY-NOTICES.md).
