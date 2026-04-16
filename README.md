# Git Account Checker

> **Automatically shows your active Git identity when tracked apps launch or gain focus — lives quietly in the system tray.**

![Windows](https://img.shields.io/badge/Windows-10%2F11-0078D4?logo=windows)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green)
![Release](https://img.shields.io/badge/release-v1.0-blue)

---

## What it does

When you switch between work and personal projects, it's easy to accidentally commit with the wrong Git identity. Git Account Checker solves this silently:

- **Watches** apps you choose (Rider, VS Code, GitHub Desktop, etc.)
- **Shows a popup** near the tray the moment one of them launches or gets focus
- **Displays your current Git identity** (name + email) so you always know which account is active
- **Lets you switch accounts** in one click from the popup or tray menu

No terminal commands, no `.gitconfig` editing — just click and switch.

---

## Screenshots

| Accounts | Watched Apps | Notifications |
|---|---|---|
| Manage multiple git identities | Pick which apps to monitor | Configure when and how long popups appear |

---

## Installation

### Requirements
- Windows 10 or 11
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) (already installed on most machines via Windows Update)
- Git installed and in PATH

### Quick install

1. Download **[GitAccountChecker-v1.0.zip](../../releases/latest)** from Releases
2. Extract to a permanent folder (e.g. `C:\Tools\GitAccountChecker\`)
3. Right-click `Install.ps1` → **Run with PowerShell**

The installer will:
- Register the app to auto-start at Windows login (via Task Scheduler)
- Create a Start Menu shortcut
- Launch the app immediately

> [!NOTE]
> If PowerShell blocks the script, run this first:
> ```powershell
> Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
> ```

### Manual run (no auto-start)
Just double-click `GitAccountChecker.exe` — it appears in the system tray.

---

## Usage

**Right-click the tray icon → Settings** to open the dashboard.

### Accounts tab
- **Add** your Git identities (label, name, email)
- **Switch** to activate one — runs `git config --global user.name/email`
- **Double-click** a row to edit
- The active account is highlighted in green

### Watched Apps tab  
- **＋ From running** — picks from currently running processes (fastest)
- **✎ Add manually** — type the `.exe` name directly
- The app notifies you whenever one of these launches or gains focus

### Notifications tab
- Toggle launch / focus notifications independently
- **Focus cooldown** — minimum seconds between repeat focus alerts (avoids spam)
- **Popup duration** — how long the balloon stays visible (1–30 sec)
- All changes save automatically

---

## How it works

```
┌─────────────────┐     polls every      ┌──────────────────────┐
│  ProcessWatcher  │ ──── 1.5 seconds ──▶ │  Windows Process API  │
└────────┬────────┘                       └──────────────────────┘
         │ launch / focus event
         ▼
┌─────────────────┐     reads            ┌──────────────────────┐
│     App.cs       │ ──── git config ───▶ │   git config --global │
└────────┬────────┘                       └──────────────────────┘
         │
         ▼
┌─────────────────┐
│   TrayPopup      │  Custom WinForms popup, bottom-right corner
│  (6 sec timer)   │  Click → opens Settings
└─────────────────┘
```

- **No WMI / no admin rights required** — uses `Process.GetProcesses()` polling
- **No Windows notification suppression** — uses a custom WinForms popup, not Toast
- Settings stored in `%APPDATA%\GitAccountChecker\settings.json`
- Logs at `%APPDATA%\GitAccountChecker\app.log`

---

## Build from source

```powershell
git clone https://github.com/YOUR_USERNAME/GitAccountChecker
cd GitAccountChecker

# Run (dev)
dotnet run --project src/GitAccountChecker.csproj

# Publish (single-file, framework-dependent, ~6 MB)
dotnet publish src/GitAccountChecker.csproj -c Release -r win-x64 `
  --self-contained false -p:PublishSingleFile=true -o publish
```

### Dependencies
| Package | Purpose |
|---|---|
| .NET 8 Windows Forms | UI framework |
| `System.Text.Json` 8.0 | Settings persistence |

---

## Uninstall

```powershell
# Remove startup task
Unregister-ScheduledTask -TaskName "GitAccountChecker_Startup" -Confirm:$false

# Remove Start Menu shortcut
Remove-Item "$env:APPDATA\Microsoft\Windows\Start Menu\Programs\GitAccountChecker.lnk"

# Remove settings/logs (optional)
Remove-Item "$env:APPDATA\GitAccountChecker" -Recurse
```

Then delete the folder you extracted to.

---

## License

MIT — free to use, modify, and distribute.
