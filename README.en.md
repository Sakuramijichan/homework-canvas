<div align="center">

<img src="docs/icon.png" width="128" alt="Homework Canvas icon" />

# Homework Canvas

**Turn this week's homework into one poster.**

A Windows desktop app for teachers, parents, and students. Pick this week's subjects, type each assignment, and export a polished **3840 × 2160 (4K)** homework poster with automatic numbering and layout.

[![Release](https://img.shields.io/badge/release-v1.2.0-22d3ee?style=flat-square)](https://github.com/Sakuramijichan/homework-canvas/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow?style=flat-square)](LICENSE)
![Free software](https://img.shields.io/badge/Free%20software-no%20paywall-22c55e?style=flat-square)
[![Platform](https://img.shields.io/badge/Windows-10%201809%2B-0078D6?style=flat-square&logo=windows&logoColor=white)](#-requirements)
[![.NET](https://img.shields.io/badge/.NET-8%20%2F%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)](#-tech-stack)
[![Language](https://img.shields.io/badge/简体中文%20%2F%20English-switchable-34d399?style=flat-square)](#-chinese--english-switching)

[简体中文 README](README.md) · [Download latest](https://github.com/Sakuramijichan/homework-canvas/releases/latest) · [Report an issue](https://github.com/Sakuramijichan/homework-canvas/issues)

</div>

---

> [!IMPORTANT]
> **This project is 100% AI-written code, with no human contributions. It was built by DeepSeek Harness.**
>
> Requirements, interface design, code, testing, packaging, screenshots, and documentation were all produced by the AI coding agent **DeepSeek Harness**. No human wrote or edited code. AI-generated software can contain mistakes; review results before relying on them. See [AI statement and limitations](#-ai-statement-and-limitations).

> [!NOTE]
> **Homework Canvas is free and open-source software.** Every feature is free to use: no paywall, no in-app purchases, no ads, and no paid license or subscription. Official builds are always free, and the source code is released under the MIT License.

## Contents

- [Download and install](#-download-and-install)
- [Screenshots](#-screenshots)
- [Features](#-features)
- [Chinese / English switching](#-chinese--english-switching)
- [How to use](#-how-to-use)
- [Exported artwork](#-exported-artwork)
- [Requirements](#-requirements)
- [Data and privacy](#-data-and-privacy)
- [Tech stack](#-tech-stack)
- [Project structure](#-project-structure)
- [Build from source](#-build-from-source)
- [AI statement and limitations](#-ai-statement-and-limitations)
- [Free software statement](#-free-software-statement)
- [Credits](#-credits)

## Download and install

Download the latest Windows executable (asset name: `HomeworkCanvas-v1.2.0-win-x64.exe`) from **[Releases](https://github.com/Sakuramijichan/homework-canvas/releases/latest)**. You can run it as downloaded or rename it to `作业画板.exe`.

1. Put `HomeworkCanvas-v1.2.0-win-x64.exe` in any folder (optionally rename it to `作业画板.exe`) and double-click it.
2. On first launch the launcher extracts its runtime to `%LOCALAPPDATA%\HomeworkCanvas\app` and shows a short preparation window. Later launches are faster.
3. No .NET runtime or Windows App SDK installation is needed — the app is self-contained and x64.

> **SmartScreen**: the executable is not commercially code-signed, so Windows may show an "Unknown publisher" warning. Confirm that you downloaded it from this repository's Releases page. If you prefer, [build it yourself](#-build-from-source).

- **Version**: v1.2.0 — adds a live 简体中文 / English language switch
- **Type**: self-contained WinUI 3 / Windows App SDK desktop app with a NativeAOT single-file launcher
- **Updates**: replace the old executable with a newer release asset; the launcher checks its payload version and updates the runtime while keeping user data
- **Offline**: no sign-in, cloud, telemetry, or network calls
- **Free and open source**: all features are free to use — no paid unlock, subscription, in-app purchases, or ads; the source is open under the MIT License

## Screenshots

### Home: pick this week's subjects

![Chinese home page](docs/screenshots/home-zh.png)

Subjects are grouped into Core, Humanities, Sciences, and Other. Subjects and their home-page visibility can be managed in Settings. Confirming locks this week's selection and brings in fixed weekly items.

### Editor: fill on the left, preview live on the right

| 简体中文 | English |
| --- | --- |
| ![Chinese editor](docs/screenshots/editor-zh.png) | ![English editor](docs/screenshots/editor-en.png) |

### More screens

| Colors & background (Chinese) | Colors & background (English) |
| --- | --- |
| ![Chinese style tab](docs/screenshots/style-zh.png) | ![English style tab](docs/screenshots/style-en.png) |

| History (Chinese) | Settings (English) |
| --- | --- |
| ![Chinese history](docs/screenshots/history-zh.png) | ![English settings](docs/screenshots/settings-en.png) |

## Features

- **True 4K output** — renders PNG files at exactly **3840 × 2160**. Two-page plans export both pages; the attachment page is generated separately.
- **Multiple subjects, one poster** — combine Chinese, Math, English, and more; sections receive Chinese ordinals 一、二、三 in the configured order.
- **Automatic numbering and sizing** — every task gets a colored, auto-numbered card whose width adapts to its text; long text wraps or moves to another page.
- **Live preview** — the editor previews the same layout that will be exported and supports page navigation.
- **Subject categories** — Core / Humanities / Sciences / Other with 17 built-in subjects (Chinese, Math, English, Ethics & Law, History, Geography, Physics, Chemistry, Biology, Science, IT, PE, Music, Art, Labor, Mental Health, Calligraphy) and support for custom subjects, initials, and accent colors.
- **Fixed weekly items** — tasks such as "read for 20 minutes" or "one page of mental math" are added to the matching subject automatically every week and remain editable for the current week.
- **Backgrounds and colors** — eight presets (Midnight Glass, Twilight Gradient, Sea Salt Acrylic, Warm Cream, Pure White, Deep Space, Sakura Gradient, Lime Acrylic) across glass, gradient, solid, and acrylic modes; colors can be set globally, per section, or per task.
- **Fonts** — choose a font for generated images from installed fonts or import local TTF / OTF / TTC files; the UI font is independent.
- **Attachments as a separate page** — PNG, JPG, WEBP, BMP, and GIF images are arranged with aspect-ratio-preserving layout on a separate 4K page and never mixed into the main poster.
- **Auto two-page layout** — split long content across two pages, or turn it off and shrink to fit one page.
- **History** — exporting or entering a new week archives a record and its images; records are sorted by period, newest first, and can be loaded back into the editor, opened, or deleted.
- **Date period** — this week / next week shortcuts, automatic or manual week rollover, and optional reset to the current week. Dates appear only in the top-right corner of the exported image, not in the editor.
- **Interface themes** — glass (Mica, default) and a solid performance mode that disables transparency and blur.
- **Bilingual by design** — switch between Simplified Chinese and English instantly from Settings; the choice is saved.
- **Local-first** — settings, boards, attachments, and history stay on your PC as local JSON and files. No account, cloud, or telemetry.

## Chinese / English switching

Open **Settings → Interface theme & language → Interface language** and choose:

- `简体中文`
- `English`

The interface changes immediately, is saved to `settings.json`, and is restored on the next launch.

- **What switches**: home, editor, colors and background, attachments, import/export dialogs, history, settings, hints, confirmation dialogs, and the launcher preparation window during an update.
- **Exported artwork**: in English mode the system title (`Weekly Homework`), built-in subject names, summary, footer, attachment-page title, and empty-state hints switch to English. The file prefix becomes `WeeklyHomework_`; page suffixes become `_page1`, `_page2`, and `_attachments`.
- **What does not change**: homework text you typed, custom subject names, imported font names, and previously archived images are left alone.
- **Built-in subjects**: canonical Chinese names saved in data are displayed as Chinese / Math / English / Physics and so on in English mode.
- **Ordinals**: subject and task numbering keeps the Chinese numeral style 一、二、三 as a deliberate design choice.

## How to use

1. **Pick subjects** — choose one or more subjects on the home page and click **Start creating**. The first confirmation locks this week's list; adjust it in **Settings → This week's subjects**.
2. **Fill content** — choose a section on the left and type each task. Every task gets an automatic number and auto-width card, and the preview updates live. Use **Add a task** to add another row.
3. **Style it** — open **Colors & background** to pick a preset, custom background, subject title/detail colors, per-task color, and image font. Toggle **Auto two-page layout for long content**. Use **Attachments** to add images.
4. **Export** — click **Export 4K image**. The app writes PNG files locally and shows where they were saved; you can open the containing folder. A history record is archived automatically.
5. **Review and reuse** — **History** lists each week's boards, with actions to open the image, open the folder, load it back into the editor, or delete a record. When a new week arrives, the app archives the previous week and brings in fixed items automatically.

## Exported artwork

| Main poster (Chinese) | Main poster (English) |
| --- | --- |
| ![Chinese exported poster](docs/previews/sample-zh.jpg) | ![English exported poster](docs/previews/sample-en.jpg) |

![Separate attachment page](docs/previews/attachments-zh.jpg)

*These are scaled previews of the 3840 × 2160 output; the real exports are full-resolution PNGs.*

- Every main page and the attachment page is **3840 × 2160**.
- Two-page exports are named with `_第1页` / `_第2页` (Chinese) or `_page1` / `_page2` (English).
- The attachment page is exported only when **Export the attachment page with the main image** is on and images exist.
- The default export folder is the user's `Pictures\作业画板`; a fallback folder is used if the Pictures folder is unavailable.

## Requirements

| Item | Requirement |
| --- | --- |
| OS | Windows 10 version 1809 (build 17763) or later, x64 |
| Recommended | Windows 11 (Mica material looks best) |
| Runtime | None — .NET 8 and Windows App SDK 2.5.1 are bundled |
| Disk | About 350 MB for the extracted runtime, plus exported images |
| Display | 1460 × 920 or higher is recommended |
| Network | Not needed at runtime |
| Architecture | x64 only; no ARM64 build yet |

## Data and privacy

The app runs entirely on your device. It has no login, cloud sync, telemetry, ads, or network requests.

| Data | Location |
| --- | --- |
| Settings, current week, history | `%LOCALAPPDATA%\HomeworkCanvas\data\settings.json` |
| Attachment copies | `%LOCALAPPDATA%\HomeworkCanvas\data\Attachments\` |
| Archived history images | `%LOCALAPPDATA%\HomeworkCanvas\data\History\` |
| Extracted runtime | `%LOCALAPPDATA%\HomeworkCanvas\app\` |
| Default export folder | `Pictures\作业画板` in the current user profile |

- **Open data folder** in Settings opens the exact data location; **Storage & About** shows the path.
- To clean up, close the app and delete `%LOCALAPPDATA%\HomeworkCanvas`. This removes history and attachment copies, so back up your exported files first.
- Nothing in your boards or images is uploaded. The GitHub repository contains source and documentation only — no user data and no demo data from a personal installation.

## Tech stack

| Layer | Technology |
| --- | --- |
| UI | C# 12, WinUI 3, XAML, Windows App SDK 2.5.1 |
| Framework | .NET 8 (`net8.0-windows10.0.26100.0`, minimum OS 10.0.17763.0) |
| Rendering | [SkiaSharp](https://github.com/mono/SkiaSharp) 3.119.0 draws 3840 × 2160 bitmaps off-screen and encodes PNG |
| Launcher | .NET 10 NativeAOT single executable with an embedded compressed payload; version-checked extraction on first run |
| Storage | System.Text.Json — automatic local persistence |
| Localization | Lightweight in-repo layer `Services/Localization.cs`: exact terms and count patterns applied to XAML and runtime-created controls; live language switch |
| Theme | WinUI Mica glass and solid performance mode, with custom deep-blue gradients, cyan accents, and glass cards |
| Icon | Self-drawn 1024 px PNG and multi-size ICO generated by a Pillow script |

The poster is not a screenshot: `BoardRenderer` lays out and paints the 3840 × 2160 image directly on a worker thread. The editor preview renders the same layout at a smaller preview size.

## Project structure

```text
homework-canvas/
├─ HomeworkCanvas/                 # WinUI 3 app
│  ├─ App.xaml / App.xaml.cs
│  ├─ MainWindow.xaml(.cs)         # custom title bar, left navigation, theme
│  ├─ Pages/                       # StartPage, EditorPage, SettingsPage, HistoryPage
│  ├─ Models/BoardModels.cs        # document model, default subjects, presets
│  ├─ Services/
│  │  ├─ AppState.cs               # local JSON, archives, export records
│  │  ├─ AppPaths.cs               # data and export directory resolution
│  │  └─ Localization.cs           # Chinese/English terms and UI application
│  ├─ Rendering/                   # BoardRenderer, BoardLayout, AttachmentRenderer,
│  │                               # BackgroundPainter, FontProvider, ColorUtil, ImageLoader
│  ├─ Controls/                    # ColorChoice, WrapPanel
│  ├─ Styles/AppStyles.xaml
│  ├─ Assets/                      # self-drawn app icon (PNG / ICO)
│  └─ tools/make_icon.py
├─ HomeworkCanvas.Launcher/        # NativeAOT launcher (embeds payload.zip)
├─ scripts/build-release.ps1       # publish app → zip payload → publish launcher
├─ docs/screenshots / docs/previews / docs/icon.png
├─ README.md (Chinese) · README.en.md (this file)
├─ LICENSE
└─ .gitignore
```

`bin/`, `obj/`, `publish/`, the generated `payload.zip`, local demo data, and exported images are intentionally not tracked.

## Build from source

### Prerequisites

- Windows 10 1809+ x64 (Windows 11 recommended)
- [.NET SDK 10](https://dotnet.microsoft.com/download) (the main app targets .NET 8, which this SDK can build)
- For the NativeAOT launcher: Visual Studio 2022/2026 **Desktop development with C++** workload (MSVC linker)
- Internet access for the first NuGet restore (not needed at runtime)

### Run / debug

```powershell
git clone https://github.com/Sakuramijichan/homework-canvas.git
cd homework-canvas

dotnet build .\HomeworkCanvas\HomeworkCanvas.csproj -c Release

# Optional: use a separate data folder for development
$env:HOMEWORKCANVAS_DATA = "$PWD\dev-data"
dotnet run --project .\HomeworkCanvas\HomeworkCanvas.csproj -c Release
```

`HOMEWORKCANVAS_DATA` is an optional data-folder override honored by both the app and launcher. Without it the app uses `%LOCALAPPDATA%\HomeworkCanvas\data`.

### Build a distributable executable

```powershell
pwsh -ExecutionPolicy Bypass -File .\scripts\build-release.ps1
```

The script:

1. publishes the app self-contained for win-x64 into `HomeworkCanvas\publish\app\`;
2. zips that folder into `HomeworkCanvas.Launcher\payload.zip` with files at the archive root;
3. publishes the NativeAOT launcher to `HomeworkCanvas.Launcher\publish\HomeworkCanvasLauncher.exe`;
4. copies the final launcher to `artifacts\HomeworkCanvasLauncher.exe`.

Rename `HomeworkCanvasLauncher.exe` to `作业画板.exe` for distribution. Whenever the app payload changes, also increment `PayloadVersion` in `HomeworkCanvas.Launcher\Program.cs` so existing installations re-extract the new runtime. The current version is **1.2.0**.

### Localization

`Services/Localization.cs` holds the Chinese-to-English dictionary and regex rules for dynamic counts such as `3 个学科 · 8 项作业`.
When adding UI text, add the Chinese literal to the `En` dictionary or use `Localization.T(...)` / `Localization.Translate(...)`; `Localization.Apply(...)` walks the visual tree and translates both XAML literals and runtime-built controls.

## AI statement and limitations

### AI statement

- **This project is 100% AI-generated — code, UI, scripts, and documentation — with no human code contributions.**
- **Created by the DeepSeek Harness AI coding agent**, including requirements, implementation, builds, testing, screenshots, and packaging.
- AI output is provided as-is and is not a guarantee from any organization or person. Review its behavior before relying on it for important work.

### Known limitations

- **Platform**: Windows x64 only; no macOS, Linux, ARM64, or mobile build.
- **Signing**: no commercial code-signing certificate; SmartScreen may warn about an unknown publisher.
- **First launch**: the launcher extracts a self-contained runtime, so the first launch is slower than later launches.
- **AI-generated bugs**: layout, pagination, font import, and color rollback may still have edge-case bugs. Report them through [Issues](https://github.com/Sakuramijichan/homework-canvas/issues) with reproduction steps and a redacted data copy if possible.
- **English mode**: system text, built-in subject names, poster headings/footers/hints, and export filenames are translated. Typed homework content, custom subject names, and imported font names are not translated.
- **Date picker**: the WinUI date picker follows the Windows regional format; month/day labels may remain in the system locale even when the app language is English. Dates drawn on the poster are numeric.
- **Archived images**: history images are the PNGs exported at that time and are not re-rendered when the language changes. Re-export after switching languages to get an English poster image.
- **No cloud features**: no accounts, sync, collaboration, or automatic update check; download new versions from Releases.

## Credits

- **智教联盟 (AI Education Alliance)**: @Sakuramiji
- **Development tool**: DeepSeek Harness (AI coding agent)
- **Open-source components**: [Windows App SDK](https://github.com/microsoft/WindowsAppSDK), [WinUI 3](https://github.com/microsoft/microsoft-ui-xaml), [SkiaSharp](https://github.com/mono/SkiaSharp), [.NET](https://github.com/dotnet/runtime)

> This project was developed purely with AI and may contain various issues. Feedback is welcome; please evaluate the risks yourself.

### Open-source license

This project is released under the **MIT License**. You are free to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the software, subject to the conditions in [LICENSE](LICENSE).

Copyright (c) 2026 Sakuramijichan. Third-party dependencies remain under their own licenses.

### Free software statement

Homework Canvas is **free software**. All features are available at no cost, with no paid unlock, subscription, in-app purchase, or feature gating. Official builds are always offered free of charge on this repository's Releases page. If a third party is charging you for this project, do not pay — get the official build from this repository.

The project is also open source under the MIT License. That license allows anyone to distribute or sell copies under its terms, but official releases remain permanently free.

If this tool helps you, consider giving the repository a Star or sharing it with someone who needs it.
