# mei-iskele-cn

把常用应用、桌面分类和小组件放进一个 Dock。

**当前版本 1.2.6** · Windows 10 / 11 x64 · 默认简体中文

[English](README.en.md) · [更新记录](CHANGELOG.md) · [反馈问题](https://github.com/my1243762750/mei-iskele-cn/issues)

![1.2.6 的 Dock，包含应用入口、分类、使用时间和系统状态](docs/media/mei-iskele-cn/v1.2.6/dock-overview.png)

## 1. 安装并启动

目前安装包需[从源码生成](docs/DEVELOPMENT.md#build-and-test)。生成后，运行 `dist/IskeleCNSetup-1.2.6.exe`，完成安装并启动 **Iskele-CN**。

新安装默认隐藏桌面图标和 Windows 任务栏，退出 Dock 后恢复。可在 **设置 → Dock** 中分别调整。

![在 Dock 设置中调整位置、自动隐藏、Windows 任务栏和桌面图标](docs/media/mei-iskele-cn/v1.2.6/dock-settings.png)

## 2. 把桌面项目收进分类

**Dock 文件夹图标 → 管理分类 → 新建分类 → 输入名称 → 保存。**

![新建分类时输入名称并保存](docs/media/mei-iskele-cn/v1.2.6/category-create.png)

选中分类，点 **添加文件…** 或 **添加文件夹…**，也可以直接拖入项目。双击列表中的项目即可打开。

![新版分类管理器，列表显示文件夹、文件和 Windows 系统入口的图标](docs/media/mei-iskele-cn/v1.2.6/categories-zh-CN.png)

右上角可以重命名或移除分类。迁移 Pickets 布局时，点击左下角 **导入 Pickets 分类…**，选择 `layout.json`。

## 3. 挑选小组件，调整悬停放大

**右键 Dock 空白处 → 编辑小组件…**。点卡片添加或移除，点卡片右上角箭头配置。

放大效果在 **应用和文件 → 应用 → 悬停放大** 中调整，共有 79 个内置小组件可选。

![小组件页面中的应用设置，可调整图标大小、悬停放大和应用区域](docs/media/mei-iskele-cn/v1.2.6/widget-settings.png)

点击 Dock 的 **屏幕使用时间**，即可查看每天、每小时和各应用的使用情况。

<p align="center">
  <img src="docs/media/mei-iskele-cn/v1.2.6/screen-time.png" alt="简体中文的屏幕使用时间面板" width="410" />
</p>

## 4. 换成喜欢的外观

**右键 Dock 空白处 → 设置… → 外观**，调整主题、强调色、大小和间距。

![外观设置中的主题、强调色和布局尺寸](docs/media/mei-iskele-cn/v1.2.6/appearance.png)

分类管理窗口也会跟随主题切换。

![浅色主题下的分类管理窗口](docs/media/mei-iskele-cn/v1.2.6/categories-light.png)

<sub>图示由 1.2.6 界面使用示例分类、文件和用时数据生成。</sub>

## 退出、卸载与开发

- **退出**　在 Dock 空白处右键，选择 **退出 Iskele-CN**。
- **卸载**　Windows 设置 → 应用 → 已安装的应用 → Iskele-CN → 卸载。
- **源码**　[构建与测试指南](docs/DEVELOPMENT.md)。

基于 [Iskele v1.0.3](https://github.com/iskele-dock/iskele/tree/c5b662dc2672da15b61995e727605bfa72f8eb17)，保留上游历史与版权声明，按 [GPL-3.0](LICENSE) 发布。[第三方声明](THIRD-PARTY-NOTICES.md)。
