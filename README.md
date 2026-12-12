# mei-iskele-cn

适用于 Windows 10 和 11 的开源 Dock。默认使用简体中文，可以固定和切换应用，也能把常用文件、文件夹和系统入口收进分类菜单。基于 [Iskele v1.0.3](https://github.com/iskele-dock/iskele/tree/c5b662dc2672da15b61995e727605bfa72f8eb17)。

[English](README.en.md) · [更新记录](CHANGELOG.md) · [构建与测试](docs/DEVELOPMENT.md) · [反馈问题](https://github.com/my1243762750/mei-iskele-cn/issues)

## 功能

- **桌面分类**　点击 Dock 开始按钮旁的文件夹，即可打开分类。分类可以收纳应用、文件、文件夹和 Windows 系统入口，展开时显示项目图标。可以在「管理分类」导入 Pickets 的 `layout.json`。
- **应用图标**　固定应用、切换窗口和查看预览。应用的运行窗口尽量归到已固定的图标。鼠标移过图标之间的空隙时，悬停放大保持连续。
- **布局和小组件**　支持条形和浮岛布局，可以放在屏幕上方或下方，搭配时钟、音乐控制、天气和系统状态等小组件。
- **桌面与任务栏**　新安装默认在 Dock 运行期间隐藏桌面图标和 Windows 原生任务栏，退出后恢复启动前的可见状态。在 Dock 的「可见性」菜单可以分别切换。
- **界面语言**　默认简体中文，可在「设置 → 常规 → 界面语言」切换至英语或土耳其语。

![简体中文分类管理窗口，使用示例数据](docs/media/mei-iskele-cn/categories-zh-CN.png)

## 安装与卸载

需要 Windows 10 2004（内部版本 19041）或更高版本的 x64 系统。可查看 [Releases](https://github.com/my1243762750/mei-iskele-cn/releases) 中的安装包，也可以按照[构建指南](docs/DEVELOPMENT.md)从源码生成。

运行 `IskeleCNSetup-<版本>.exe` 安装，所需的 .NET 运行时已包含在安装包内。文件校验值位于同名的 `.sha256` 文件。已安装的程序在 Windows 中显示为 **Iskele-CN**。

- 程序目录为 `%LocalAppData%\Programs\Iskele-CN`，设置和使用数据存放在 `%AppData%\Iskele-CN`。
- 可在 Windows「设置 → 应用 → 已安装的应用」中卸载 Iskele-CN。卸载时可以选择是否删除本地设置和数据。

## 源码与许可

本项目在 Iskele v1.0.3 基础上开发，保留上游历史及版权声明，使用 [GPL-3.0](LICENSE) 许可。依赖和素材来源见 [第三方声明](THIRD-PARTY-NOTICES.md)。
