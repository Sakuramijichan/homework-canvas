<div align="center">

<img src="docs/icon.png" width="128" alt="作业画板图标" />

# 作业画板 · Homework Canvas

**把本周的作业，排成一张图。**

一个面向老师、家长与学生的 Windows 桌面小工具：选择本周学科，逐条填写作业，
自动编号、自动排版，一键生成 **3840 × 2160（4K）** 的作业海报。

[![Release](https://img.shields.io/badge/release-v1.2.0-22d3ee?style=flat-square)](https://github.com/Sakuramijichan/homework-canvas/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow?style=flat-square)](LICENSE)
![Free software](https://img.shields.io/badge/Free%20software-免费使用-22c55e?style=flat-square)
[![Platform](https://img.shields.io/badge/Windows-10%201809%2B-0078D6?style=flat-square&logo=windows&logoColor=white)](#-系统要求)
[![.NET](https://img.shields.io/badge/.NET-8%20%2F%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)](#-技术栈)
[![WinUI 3](https://img.shields.io/badge/WinUI-3-1c7ed6?style=flat-square)](#-技术栈)
[![Language](https://img.shields.io/badge/中文%20%2F%20English-支持切换-34d399?style=flat-square)](#-中英文切换)

[English README](README.en.md) · [下载最新版](https://github.com/Sakuramijichan/homework-canvas/releases/latest) · [问题反馈](https://github.com/Sakuramijichan/homework-canvas/issues)

</div>

---

> [!IMPORTANT]
> **该项目 100% AI 代码，无人工成分。由 DeepSeek Harness 完成。**
>
> 本项目从需求讨论、界面设计、代码编写、调试测试到文档撰写，均由 AI 编程智能体
> **DeepSeek Harness** 完成；没有人工编写或修改代码。AI 生成内容可能存在缺陷，
> 使用前请自行核对，详见 [AI 声明与已知限制](#-ai-声明与已知限制)。

> [!NOTE]
> **作业画板是一款免费开源软件。** 所有功能均可免费使用，无付费墙、无内购、无广告，也没有付费授权或订阅；官方版本始终免费，源代码以 MIT 许可证公开。

## 目录

- [下载与安装](#-下载与安装)
- [界面预览](#-界面预览)
- [功能亮点](#-功能亮点)
- [中英文切换](#-中英文切换)
- [使用方法](#-使用方法)
- [导出效果](#-导出效果)
- [系统要求](#-系统要求)
- [数据与隐私](#-数据与隐私)
- [技术栈](#-技术栈)
- [项目结构](#-项目结构)
- [从源码构建](#-从源码构建)
- [AI 声明与已知限制](#-ai-声明与已知限制)
- [免费软件声明](#-免费软件声明)
- [致谢与署名](#-致谢与署名)

## 下载与安装

前往 **[Releases](https://github.com/Sakuramijichan/homework-canvas/releases/latest)** 下载最新版 Windows 可执行文件（文件名：`HomeworkCanvas-v1.2.0-win-x64.exe`；下载后可直接运行，也可以重命名为 `作业画板.exe`）。

1. 把下载的 `HomeworkCanvas-v1.2.0-win-x64.exe` 放到任意文件夹（可重命名为 `作业画板.exe`），双击运行。
2. 首次启动会在 `%LOCALAPPDATA%\HomeworkCanvas\app` 解压运行组件，并显示准备进度；之后再启动会更快。
3. 无需安装 .NET 运行时或 Windows App SDK，应用是自包含的；启动器与主程序均为 x64。

> **SmartScreen 提示**：应用目前没有购买商业代码签名证书，Windows 可能提示“未知发布者”。
> 请确认文件来自本仓库 Releases 页面；如果介意，可以按[从源码构建](#-从源码构建)的方式自行编译。

- **当前版本**：v1.2.0（新增 简体中文 / English 界面切换）
- **应用类型**：Windows 桌面应用（WinUI 3 / Windows App SDK 自包含）
- **安装方式**：绿色单文件启动器，首次运行解压；不写入系统服务、不修改系统设置
- **更新方式**：下载新版 `HomeworkCanvas-v1.2.0-win-x64.exe` 覆盖旧文件后运行；启动器会自动识别版本并更新运行组件，用户数据保留
- **完全离线**：应用不包含联网功能，不需要注册或登录
- **免费开源**：全部功能免费使用，无付费解锁、无订阅、无内购、无广告；源代码采用 MIT License 开源

## 界面预览

### 首页：按学科分类选择本周作业

![中文首页](docs/screenshots/home-zh.png)

主科、文科、理科、其他四个分组清晰排列；支持在设置中增加、删除学科和调整首页显示。
确认本周学科后，页面会锁定本周范围，固定项目自动带入。

### 编辑器：左边填写，右边实时预览

| 中文界面 | English UI |
| --- | --- |
| ![中文编辑器](docs/screenshots/editor-zh.png) | ![English editor](docs/screenshots/editor-en.png) |
| 中文：自动编号、自动宽度、实时预览 | English：same layout, fully localized UI |

### 更多界面

| 中文 · 配色与背景 | English · Colors & background |
| --- | --- |
| ![中文配色与背景](docs/screenshots/style-zh.png) | ![English colors and background](docs/screenshots/style-en.png) |
| 8 套背景预设、全局/分区/单条配色、字体选择 | 8 background presets, global/section/task colors, fonts |

| 中文 · 历史记录 | English · Settings |
| --- | --- |
| ![中文历史记录](docs/screenshots/history-zh.png) | ![English settings](docs/screenshots/settings-en.png) |
| 导出的作业会连同图片一起归档；按周期日期排列 | 界面语言就在“Interface theme & language”卡片中 |

## 功能亮点

- **4K 成品输出**：固定 **3840 × 2160** 分辨率，导出 PNG；两页模式会同时导出两页，附件页单独成图。
- **多学科合图**：一周的语文、数学、英语……放在同一张海报上；按设置顺序分配中文编号“一、二、三”。
- **自动编号与自动宽度**：作业条目自动编号，色块宽度随文字长度变化，长内容自动换行或分页。
- **实时预览**：在左侧填写内容，右侧即时渲染与导出同款的预览；支持翻页预览。
- **学科分类**：主科 / 文科 / 理科 / 其他；内置 17 个常见学科，也可以自定义学科、图标首字与标识色。
- **固定项目每周自动带入**：例如“阅读打卡 20 分钟”“口算练习 1 页”，每周自动加入对应学科，本周内仍可修改。
- **背景与配色**：午夜玻璃、暮光渐变、海盐亚克力、暖阳奶油、纯净白、深空黑、樱花渐变、青柠亚克力 8 套预设；玻璃、纯色、渐变、亚克力四种背景模式；支持全局、分区、单条作业三级配色。
- **字体**：生成图片使用独立的字体设置，支持系统字体以及导入本地 TTF / OTF / TTC 字体。
- **附件独立成页**：PNG / JPG / WEBP / BMP / GIF 附件按原图比例优化排布，单独生成一张 4K 附件页，不混入主图。
- **两页自动分页**：内容超过单页容量时可以自动分两页；也可以关闭，尽量缩小放入一页。
- **历史记录**：每次导出或进入新周都会归档；按周期日期倒序排列，可重新载入编辑器、打开图片或删除记录。
- **日期周期**：支持本周 / 下周快捷选择、自动开始新一周、手动开始新一周；日期仅显示在成品右上角，编辑页保持简洁。
- **界面主题**：玻璃质感（Mica，默认）与性能模式（纯色，无透明效果），低性能设备也能流畅使用。
- **中英文双语**：界面语言可在设置中即时切换，无需重启；选择会保存。
- **本地优先**：所有数据保存在本机 JSON 与本地附件中，无云端、无遥测、无账号。
- **贴心的细节**：左侧图标导航、玻璃质感卡片、圆角与青色高光、自绘应用图标、启动画面、异常日志与空状态提示。

## 中英文切换

打开 **设置 → 界面主题与语言 → 界面语言**，选择：

- `简体中文`
- `English`

切换后立即生效并自动保存，下次启动保持上次选择。

- **覆盖范围**：首页、编辑器、导入/导出对话框、配色与背景、附件、历史记录、设置、提示文字、确认弹窗、启动画面（更新时）等。
- **成品图片**：英文模式下，系统标题（Weekly Homework）、学科名、摘要、页脚、附件页标题与提示语都会切换为英文；导出文件名前缀也会切换为 `WeeklyHomework_`，分页后缀为 `_page1`，附件页为 `_attachments`。
- **不会改动的内容**：你手动输入的作业内容、自定义学科名称、导入的字体名和已有归档图片保持原样，不会擅自翻译或覆盖。
- **内置学科名**：中文数据里保存的“语文 / 数学 / 英语 …”在英文界面下显示为 Chinese / Math / English / Physics …；按你的设置即时切换。
- **编号**：学科编号保留“一、二、三”的中文序号，这是应用的设计特色。

## 使用方法

1. **选学科**：在首页选择本周要制作的一个或多个学科，点击「开始制作」。第一次确认后本周学科固定；需要增删时到设置里的「本周学科」调整。
2. **填作业**：在编辑页左侧选择学科，逐条填写作业内容。每条作业自动生成序号和色块；右侧实时预览。点「＋ 添加一条作业」继续添加。
3. **调样式**：切到「配色与背景」，选择预设或自定义背景，调整学科标题色、详情色、单条作业颜色与生成字体。可开启或关闭「内容较多时自动分两页」。需要加图片时切到「附件」。
4. **导出**：点击右上角「导出 4K 图片」。应用会在本地生成 PNG，并在完成后显示保存位置；可选择打开所在文件夹。导出记录会自动归档到「历史」。
5. **回顾与复用**：在「历史」查看每一周的作业、打开归档图片、重新载入编辑，或删除不用的记录。连续使用到下一周时，应用会自动归档并带入固定项目。

> 第一次使用建议按顺序走一遍：选学科 → 填内容 → 配色 → 导出。所有改动都会自动保存。

## 导出效果

| 中文 · 主图（4K） | English · 主图（4K） |
| --- | --- |
| ![中文导出预览](docs/previews/sample-zh.jpg) | ![English 4K export](docs/previews/sample-en.jpg) |

![附件页预览](docs/previews/attachments-zh.jpg)

*以上为 3840 × 2160 成品的缩小预览；实际导出为 4K 原始尺寸 PNG。*

- 主图与附件页都固定为 **3840 × 2160** 像素。
- 两页模式会导出 `_第1页.png`、`_第2页.png`（英文模式为 `_page1.png`、`_page2.png`）。
- 附件页仅在开启「随主图导出附件页」且已添加图片时生成。
- 默认导出到用户的「图片\作业画板」文件夹；如果系统图片目录不可用，会自动选择备用目录。

## 系统要求

| 项目 | 要求 |
| --- | --- |
| 操作系统 | Windows 10 版本 1809（build 17763）或更高版本，x64 |
| 推荐系统 | Windows 11（Mica 透明材质效果更完整） |
| 运行时 | 不需要单独安装（应用自包含 .NET 8 与 Windows App SDK 2.5.1） |
| 磁盘空间 | 约 350 MB（首次解压后的运行目录）+ 导出图片占用 |
| 显示 | 建议 1460 × 920 或更高分辨率 |
| 网络 | 应用运行不需要网络 |
| 架构 | x64；暂未提供 ARM64 版本 |

## 数据与隐私

应用**完全在本机运行**，没有登录、云同步、遥测、广告或联网请求。

| 数据 | 位置 |
| --- | --- |
| 应用设置、本周作业、历史记录 | `%LOCALAPPDATA%\HomeworkCanvas\data\settings.json` |
| 附件副本 | `%LOCALAPPDATA%\HomeworkCanvas\data\Attachments\` |
| 历史图片归档 | `%LOCALAPPDATA%\HomeworkCanvas\data\History\`（或数据目录下对应子目录） |
| 解压后的运行组件 | `%LOCALAPPDATA%\HomeworkCanvas\app\` |
| 默认导出目录 | 当前用户的「图片\作业画板」 |

- 设置页的「打开数据文件夹」可直接定位数据目录；「存储与关于」会显示实际路径。
- 卸载/清理：关闭应用后删除 `%LOCALAPPDATA%\HomeworkCanvas` 即可（会一并删除历史记录和附件副本，请先备份导出文件）。
- 应用不会上传你的作业内容或图片。发布到 GitHub 的是程序源码和文档，不包含任何用户数据。
- 开发测试使用的演示数据位于本机临时目录，不在仓库中，也不在正式数据目录里。

## 技术栈

| 层 | 技术 |
| --- | --- |
| 界面 | C# 12 / WinUI 3 / XAML / Windows App SDK 2.5.1 |
| 目标框架 | .NET 8（`net8.0-windows10.0.26100.0`，最低系统版本 10.0.17763.0） |
| 图片渲染 | [SkiaSharp](https://github.com/mono/SkiaSharp) 3.119.0，直接绘制 3840 × 2160 位图并编码 PNG |
| 启动器 | .NET 10 NativeAOT 单文件启动器，内嵌压缩后的应用包；首次运行自动解压并校验版本 |
| 本地存储 | System.Text.Json；自动保存设置、本周作业、历史记录 |
| 多语言 | 自研轻量本地化层 `Services/Localization.cs`：XAML 与运行时控件统一的词条/正则本地化，设置页即时切换 |
| 主题 | WinUI 玻璃质感（Mica）与性能模式；自定义深蓝渐变、青色高光、卡片样式 |
| 图标 | 使用 Pillow 脚本生成的自绘 1024 px 图标及多尺寸 ICO |

渲染不依赖屏幕截图：作业海报在后台线程按 3840 × 2160 直接绘制，屏幕上的预览只是缩小后的同一份排版结果。

## 项目结构

```text
homework-canvas/
├─ HomeworkCanvas/                 # WinUI 3 主程序
│  ├─ App.xaml / App.xaml.cs
│  ├─ MainWindow.xaml(.cs)         # 标题栏、左侧导航、主题切换
│  ├─ Pages/
│  │  ├─ StartPage.xaml(.cs)       # 首页：学科分类选择、固定项目
│  │  ├─ EditorPage.xaml(.cs)      # 编辑器：内容、配色与背景、附件、导出
│  │  ├─ SettingsPage.xaml(.cs)    # 学科管理、日期周期、主题、语言、字体
│  │  └─ HistoryPage.xaml(.cs)     # 历史记录
│  ├─ Models/BoardModels.cs        # 数据模型、默认学科、阶段设置
│  ├─ Services/
│  │  ├─ AppState.cs               # 本地 JSON 存取、归档、导出记录
│  │  ├─ AppPaths.cs               # 本地数据/导出目录定位
│  │  └─ Localization.cs           # 中英文本地化词条与界面应用
│  ├─ Rendering/
│  │  ├─ BoardRenderer.cs          # 主图 4K 渲染
│  │  ├─ BoardLayout.cs            # 排版、字号自适应、两页分页
│  │  ├─ AttachmentRenderer.cs     # 附件页 4K 渲染
│  │  ├─ BackgroundPainter.cs      # 玻璃/渐变/纯色/亚克力背景
│  │  ├─ FontProvider.cs           # 系统字体与导入字体
│  │  └─ ColorUtil.cs / ImageLoader.cs
│  ├─ Controls/                    # ColorChoice、WrapPanel 等自定义控件
│  ├─ Styles/AppStyles.xaml        # 全局样式
│  ├─ Assets/                      # 自绘应用图标（PNG / ICO）
│  └─ tools/make_icon.py           # 图标生成脚本
├─ HomeworkCanvas.Launcher/        # NativeAOT 启动器（内嵌 payload.zip）
├─ scripts/build-release.ps1       # 一条命令完成发布、压缩、启动器打包
├─ docs/
│  ├─ screenshots/                 # README 界面截图
│  ├─ previews/                    # 缩小预览的成品图片
│  └─ icon.png
├─ README.md                       # 中文说明（本文件）
├─ README.en.md                    # English README
├─ LICENSE                         # MIT 开源许可证
└─ .gitignore
```

> 仓库不包含 `bin/`、`obj/`、`publish/`、启动器内嵌的 `payload.zip`、本地演示数据或用户导出。它们由构建脚本生成，或属于个人使用数据。

## 从源码构建

### 前置条件

- Windows 10 1809+ x64（建议 Windows 11）
- [.NET SDK 10](https://dotnet.microsoft.com/download)（本项目使用 10.0.x SDK；主程序目标框架为 .NET 8，已随 SDK 支持）
- 如需生成 NativeAOT 启动器：安装 Visual Studio 2022 或 2026 的「使用 C++ 的桌面开发」工作负载（MSVC 链接器）
- 首次还原 NuGet 包需要网络（仅构建时需要；应用运行不需要）

### 直接运行 / 调试

```powershell
git clone https://github.com/Sakuramijichan/homework-canvas.git
cd homework-canvas

# 仅构建主程序
dotnet build .\HomeworkCanvas\HomeworkCanvas.csproj -c Release

# 运行主程序（调试时可设置独立数据目录，避免影响正式数据）
$env:HOMEWORKCANVAS_DATA = "$PWD\dev-data"
dotnet run --project .\HomeworkCanvas\HomeworkCanvas.csproj -c Release
```

`HOMEWORKCANVAS_DATA` 是可选的数据目录覆盖变量；不设置时使用 `%LOCALAPPDATA%\HomeworkCanvas\data`。

### 生成可执行发布包

```powershell
pwsh -ExecutionPolicy Bypass -File .\scripts\build-release.ps1
```

脚本会：

1. `dotnet publish` 主程序到 `HomeworkCanvas\publish\app\`（自包含、win-x64）；
2. 把发布目录压缩为 `HomeworkCanvas.Launcher\payload.zip`（文件位于压缩包根目录）；
3. 发布 NativeAOT 启动器到 `HomeworkCanvas.Launcher\publish\HomeworkCanvasLauncher.exe`；
4. 把最终单文件启动器复制到 `artifacts\HomeworkCanvasLauncher.exe`。

把 `HomeworkCanvasLauncher.exe` 改名为 `作业画板.exe` 即可分发。更新了主程序内容时，记得同时递增
`HomeworkCanvas.Launcher\Program.cs` 里的 `PayloadVersion`，否则已安装用户不会重新解压新组件。
当前版本号为 **1.2.0**。

> 主程序运行目录里不能残留旧的调试数据；发布脚本只复制 `dotnet publish` 输出。  
> 若只需调试渲染逻辑，可以直接在 `Rendering/` 下阅读 `BoardRenderer` 与 `BoardLayout`；它们不依赖窗口句柄。

### 本地化词条

`Services/Localization.cs` 维护中文字符串到英文的精确词条及动态计数正则（例如 `3 个学科 · 8 项作业`）。
新增界面文字时，请把中文原文作为键添加到 `En` 字典，或使用 `Localization.T(...)` / `Localization.Translate(...)`；
纯 XAML 文字与运行时创建的控件都能在页面加载后由 `Localization.Apply(...)` 自动翻译。

## AI 声明与已知限制

### AI 声明

- **代码与文档来源**：该项目 **100% 的代码、界面、脚本与文档均由 AI 完成，无人工代码贡献**。
- **完成工具**：由 **DeepSeek Harness** 智能体完成需求分析、编码、构建、调试、截图与打包。
- **含义**：AI 生成内容不代表任何组织或个人的正式保证；请在重要场景中自行检查结果。

### 已知限制

- **平台**：仅支持 Windows x64；没有 macOS、Linux、ARM64 或移动版。
- **签名**：可执行文件未做商业代码签名，SmartScreen 可能提示未知发布者。
- **首次启动**：因为单文件启动器需要把自包含运行时解压到本地，首次启动会比后续慢几秒。
- **AI 可能出错**：排版、分页、字体导入、颜色回滚等边界情况仍可能有 bug；遇到问题请通过 [Issues](https://github.com/Sakuramijichan/homework-canvas/issues) 反馈，并附上复现步骤、截图和 `%LOCALAPPDATA%\HomeworkCanvas\data` 中相关数据的脱敏副本。
- **英文模式**：只翻译系统界面、内置学科名、成品标题/页脚/提示语与导出文件名；手动输入的作业内容、自定义学科名、导入字体名不会自动翻译。
- **日期控件**：WinUI 的日期选择器月份/日期格式由 Windows 区域设置决定；即使界面语言为 English，日期控件文字也可能显示系统区域格式，但成品右上角日期为数字格式。
- **历史图片**：归档图片是当时导出的 PNG，不会随语言切换重新渲染；切换语言后重新导出即可得到英文成品的图片。
- **无云端功能**：没有账号、同步、协作、自动更新检查；需要手动从 Releases 下载新版。

## 致谢与署名

- **智教联盟**：@Sakuramiji
- **开发工具**：DeepSeek Harness（AI 编程智能体）
- **开源组件**：[Windows App SDK](https://github.com/microsoft/WindowsAppSDK)、[WinUI 3](https://github.com/microsoft/microsoft-ui-xaml)、[SkiaSharp](https://github.com/mono/SkiaSharp)、[.NET](https://github.com/dotnet/runtime)

> 特别说明：本项目纯使用 AI 开发，可能会出现各种问题；欢迎反馈，但请自行评估使用风险。

### 开源许可证

本项目采用 **MIT License** 开源。你可以在遵守许可证的前提下自由使用、复制、修改、合并、发布、分发、再许可和销售本软件，完整条款见 [LICENSE](LICENSE)。

版权声明：Copyright (c) 2026 Sakuramijichan。第三方依赖各自遵循其原始许可证。

### 免费软件声明

作业画板是**免费软件**，所有功能均可免费使用，不存在付费解锁、订阅、内购或功能限制。官方版本始终在本仓库的 Releases 页面免费提供；如果第三方渠道以本项目名义收费，请勿付款，并回到本仓库获取官方版本。

本项目同时以 MIT License 开源。许可证允许任何人在遵守条款的前提下分发或销售副本，但官方发布永久免费。

如果这个工具对你有帮助，欢迎给仓库一个 Star，或把它分享给需要的人。
