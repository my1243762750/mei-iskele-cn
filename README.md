# mei-iskele-cn

把应用、桌面分类和小组件收进 Dock。

**1.2.6** · Windows 10 / 11 x64 · 简体中文

[English](README.en.md) · [更新记录](CHANGELOG.md) · [构建指南](docs/DEVELOPMENT.md) · [反馈问题](https://github.com/my1243762750/mei-iskele-cn/issues)

![1.2.6 的 Dock 总览，包含分类入口、使用时间、系统状态和时钟](docs/media/mei-iskele-cn/v1.2.6/dock-overview.png)

## 1. 安装并启动

按[构建指南](docs/DEVELOPMENT.md#build-and-test)生成安装包，运行 `dist/IskeleCNSetup-1.2.6.exe`，启动 **Iskele-CN**。

## 2. 新建分类，添加项目

**点击 Dock 中开始按钮旁的文件夹 → 管理分类…**

**① 点「新建分类」，输入名称 → 保存。**

![新建分类，输入“学习资料”并点击保存](docs/media/mei-iskele-cn/v1.2.6/category-create.png)

**② 新分类会自动选中 → 点「添加文件…」或「添加文件夹…」。**

![保存后选中新分类，底部提供添加文件和文件夹按钮](docs/media/mei-iskele-cn/v1.2.6/category-empty.png)

**③ 添加完成，双击项目即可打开。也可以把文件拖进列表。**

![分类项目展示真实图标，右上角可重命名或移除分类](docs/media/mei-iskele-cn/v1.2.6/categories-zh-CN.png)

迁移 Pickets 时，点左下角 **导入 Pickets 分类…**，选择 `layout.json`。

## 3. 隐藏桌面图标和原生任务栏

**右键 Dock 空白处 → 设置… → Dock → 两项都选「隐藏」。**

![Dock 设置中的 Windows 任务栏和桌面图标隐藏选项](docs/media/mei-iskele-cn/v1.2.6/dock-settings.png)

新安装默认隐藏，退出 Dock 后恢复启动前的状态。

## 4. 添加小组件，调整图标放大

**右键 Dock 空白处 → 编辑小组件… → 点卡片添加，点箭头配置。**

图标放大位于 **应用和文件 → 应用 → 悬停放大**。

![79 个内置小组件的选择页面，展开应用卡片即可调整悬停放大](docs/media/mei-iskele-cn/v1.2.6/widget-settings.png)

**点击 Dock 的「屏幕使用时间」→ 查看每天、每小时和各应用的用时。**

<p align="center">
  <img src="docs/media/mei-iskele-cn/v1.2.6/screen-time.png" alt="简体中文屏幕使用时间面板，包含每日图表、小时图表及应用用时" width="410" />
</p>

## 5. 换主题

**设置… → 外观 → 选择主题、颜色、大小。**

![外观设置，可选择主题、强调色、尺寸和间距](docs/media/mei-iskele-cn/v1.2.6/appearance.png)

分类窗口会跟随主题切换。

![浅色主题下的新版分类窗口](docs/media/mei-iskele-cn/v1.2.6/categories-light.png)

<details>
<summary>切换语言、开机启动、退出与卸载</summary>

**设置… → 常规 → 切换界面语言，或开启「登录 Windows 时启动」。**

![常规设置中的语言选择和登录启动选项](docs/media/mei-iskele-cn/v1.2.6/general-settings.png)

- 退出时，在 Dock 空白处右键，选择 **退出 Iskele-CN**。
- 卸载时，打开 Windows 设置 → 应用 → 已安装的应用 → Iskele-CN → 卸载。

</details>

<sub>以上 10 张图均由 1.2.6 界面使用示例分类、文件和用时数据生成。点击图片可放大。</sub>

基于 [Iskele v1.0.3](https://github.com/iskele-dock/iskele/tree/c5b662dc2672da15b61995e727605bfa72f8eb17)，保留上游历史与版权声明，按 [GPL-3.0](LICENSE) 发布。[第三方声明](THIRD-PARTY-NOTICES.md)。
