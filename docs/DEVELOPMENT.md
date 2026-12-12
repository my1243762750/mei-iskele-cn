# mei-iskele-cn 构建与测试

需要 x64 Windows 10 2004 或更高版本、[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)和 PowerShell。安装程序使用 Windows 自带的 .NET Framework C# 编译器，维护 `installer/Setup.cs` 时使用 C# 5 语法。

## Build and test

```powershell
git clone https://github.com/my1243762750/mei-iskele-cn.git
Set-Location mei-iskele-cn
dotnet build src -c Release
pwsh -File installer/build.ps1
```

安装程序和 SHA-256 校验文件会生成在 `dist`。以下用 1.2.6 演示如何解包并运行自动检查。检查结束后，查看 `results.txt` 和同目录下生成的界面截图。

```powershell
$fixture = Join-Path $env:TEMP ('mei-iskele-cn-' + [guid]::NewGuid())
$payload = Join-Path $fixture 'payload'
$results = Join-Path $fixture 'results'
$setup = '.\dist\IskeleCNSetup-1.2.6.exe'
$extract = Start-Process $setup -ArgumentList '--extract-test', ('"' + $payload + '"') -Wait -PassThru
if ($extract.ExitCode -ne 0) { throw 'Could not extract the installer.' }
$test = Start-Process (Join-Path $payload 'IskeleCN.exe') -ArgumentList '--feature-tests', ('"' + $results + '"') -Wait -PassThru
Get-Content (Join-Path $results 'results.txt')
if ($test.ExitCode -ne 0) { throw 'Feature tests failed.' }
```

测试模式使用隔离设置。要直接启动程序，可以先退出正在运行的 Iskele 或 Iskele-CN，再运行 `dotnet run --project src`。

## 目录

| 路径 | 用途 |
|---|---|
| `src/` | C#、WPF 界面、Dock、分类和 Windows 集成 |
| `src/Widgets/` | 应用图标、悬停放大及各类小组件 |
| `src/Localization.cs`、`src/Localization.zh-CN.cs` | 英语和简体中文界面文案 |
| `installer/` | 安装程序和打包脚本 |
| `vendor/LiquidGlass/` | 玻璃主题渲染及第三方许可 |

发布新版本时，同步更新 `src/Iskele.csproj`、`src/app.manifest` 和 `installer/Setup.cs` 的版本号，以及[更新记录](../CHANGELOG.md)和[发布说明](RELEASE_NOTES.zh-CN.md)。
