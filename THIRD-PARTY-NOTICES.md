# 第三方声明

## Iskele

mei-iskele-cn 基于 [Iskele v1.0.3](https://github.com/iskele-dock/iskele/tree/c5b662dc2672da15b61995e727605bfa72f8eb17)。原始代码和素材归其贡献者及权利人所有。项目按 [GNU GPL v3](LICENSE) 分发。

## Windows Liquid Glass

玻璃主题使用 [Windows Liquid Glass](https://github.com/PedroRuedas/Windows-Liquid-glass) 的 HLSL 渲染组件，基于修订 `cc657382355c4398acf9a9a975fdad836ecd5639`。其 [GPL-3.0 许可证](vendor/LiquidGlass/LICENSE)和 [Iskele 对组件的改动说明](vendor/LiquidGlass/NOTICE.md)随源码提供。

## 服务标识与包依赖

- Claude、OpenAI/Codex、Gemini 和 OpenCode 的标识及图标库来源见[图标声明](src/Assets/Providers/NOTICE.md)。图标库附带 [lobe-icons 许可证](src/Assets/Providers/lobe-icons-LICENSE.txt)和 [models-dev 许可证](src/Assets/Providers/models-dev-LICENSE.txt)。
- System.Management、Vortice.Direct3D11 及其依赖（Vortice.DXGI、Vortice.DirectX、Vortice.Mathematics、SharpGen.Runtime），以及 .NET Windows 目标提供的 Microsoft.Windows.SDK.NET / WinRT.Runtime，使用 MIT 许可。
- 启用相应小组件后，应用可能访问 Open-Meteo、open.er-api.com、Binance、Yahoo Finance 或 GitHub 等服务。相关数据适用各服务的条款。
