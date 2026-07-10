# Unshelf

**Unshelf** is a Windows desktop application (WPF, .NET 8) that acts as a personal game library and launcher. It lets you catalog your games, launch them directly from the app, and track your progress — independently of any specific storefront (Steam, Epic, GOG, etc.).

Developed by **The Kae Studio**.

## ✨ Features

- 🎮 **Personal game library**: add any game by linking its executable, cover, banner, genres, game modes, and platform
- ▶️ **One-click launch**: start a game directly from its card via the linked `.exe`
- 👤 **Multiple profiles**: several users/profiles on the same machine, each with their own avatar, library, and progress, protected by a password
- 📊 **Progress tracking**: status per game (Not Started, In Progress, Finished, Completed), hours played, last-played date, completion date
- ✅ **Objectives/checklists** per game (e.g. custom achievements or to-do items)
- ⭐ **Recent and favorite games** per profile
- 🎨 **Customizable appearance**: theme (dark/light), accent color, and custom wallpaper
- 💾 **Local, portable data**: games/profiles/platforms stored as JSON files, with the storage folder path configurable via the Windows Registry

## 🧱 Tech stack

| Component | Detail |
|---|---|
| Language | C# |
| Framework | .NET 8 (`net8.0-windows`), WPF |
| Data | JSON files (custom serializer), local storage |
| Configuration | Windows Registry (`HKCU\SOFTWARE\Unshelf`) |
| Architecture | Multi-project solution (UI / Data / Registry) |

## 📂 Project structure

```
Unshelf.sln
├── Unshelf.WPF/            # WPF application (UI): windows, pages, custom controls
│   ├── Controls/           # Reusable controls (game cards, nav bar, icon buttons, ...)
│   ├── Views/               # Pages and dialogs (Library, Profile, Settings, New/Update Game, ...)
│   └── Assets/              # Icons and images
├── Unshelf.Data/            # Domain models, enums, and data services
│   ├── Models/               # Game, Profile, GameProgress, Objective, Platform, ...
│   ├── Enums/                # Genre, GameMode, GameStatus
│   └── Services/             # DataService (CRUD), MyJsonSerializer, RawgService
└── Unshelf.Registry/        # Windows Registry-backed app settings (data folder, theme, colors, ...)
```

## 🚀 Getting started

### Prerequisites

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (recommended) or the `dotnet` CLI

### Clone the project

```bash
git clone https://github.com/TheKaeStudio/Unshelf.git
cd Unshelf
```

### Build and run

With Visual Studio: open `Unshelf.sln`, set `Unshelf.WPF` as the startup project, and run.

With the CLI:

```bash
dotnet build
dotnet run --project Unshelf.WPF
```

## 💾 Data storage

On first launch, Unshelf creates a local data folder (`C:\Unshelf\Data` by default, configurable in Settings) containing:

- `games.json` — your game library
- `profiles.json` — user profiles and their progress
- `platforms.json` — the platforms you've defined

Application preferences (data folder path, theme, accent color, wallpaper, last used profile) are stored in the Windows Registry under `HKCU\SOFTWARE\Unshelf`.

## 🗺️ Possible improvements

- Full integration with the RAWG API for automatic game metadata/cover fetching (service scaffolded but not yet implemented)
- Playtime auto-tracking (instead of manual entry)
- Cloud sync between profiles/devices
- Cross-platform support (currently Windows-only via WPF)
