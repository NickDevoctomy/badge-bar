# Badge Bar

A small, dock-style floating bar for Windows that shows **only the apps with taskbar notification badges** while your auto-hidden taskbar is out of the way. It gets out of the way when the taskbar slides in and comes back when the taskbar slides away. Everything on it moves slowly, so no pixels sit still on an OLED panel.

![Badge Bar showing Outlook with an unread-mail dot](docs/images/bar.png)

## Features

- **Only badged apps.** Unread counts appear in a bubble (`99+` above 99). Badges with no number, such as Outlook's "new mail" envelope, show as a dot.
- **Follows the taskbar.** By default the bar shows only while the auto-hidden taskbar is hidden. It waits until the taskbar has stayed hidden for 50 ms before appearing, and hides the moment the taskbar starts to slide in. You can choose to keep it up while the taskbar is shown instead; it then moves clear of the taskbar when they share an edge.
- **Any edge.** The bar sits on the same edge as the taskbar, or on whichever edge you choose: bottom, top, left or right.
- **Stays out of the way.** The bar never takes focus and never appears in Alt+Tab. It hides over full-screen apps, games and presentations, and when nothing is badged.
- **OLED care.**
  - A slow "breathing" glow behind each icon, staggered so neighbours never pulse together.
  - The whole bar drifts a few pixels on a slow path, so its edges never land on the same pixels for long.
  - The bar dims after a quiet period and brightens again when a badge changes.
- **Animated.** Icons spring in and shrink out, the bar slides and fades in and out, and the count bubble pulses when a number goes up.
- **Click to switch.** Clicking an icon brings that app's window to the front. Hovering shows the app name and badge text.
- **Notification-area icon** with **Settings…**, **About** and **Exit**. Right-clicking the bar shows the same menu.
- **Settings dialog** with two tabs:
  - **Bar:** which edge the bar sits on, whether it hides while the taskbar is shown, and whether Badge Bar starts with Windows.
  - **Advanced:** opens `settings.json` for everything else.
- **About dialog:** version, .NET runtime, and a button to open the folder holding settings and logs.
- **Hot-reloaded settings** in `%AppData%\BadgeBar\settings.json`, plus optional launch at sign-in.
- **Lightweight.** Measured at about 2.5 % of one core while idle (most of that is the 30 fps glow), shipped as a single self-contained `.exe`.

## Requirements

- Windows 11 (the Windows 10 task list is supported through configuration, but has not been tested)
- An **auto-hidden** taskbar: *Settings → Personalisation → Taskbar → Taskbar behaviours → Automatically hide the taskbar*
- [.NET 10 SDK](https://dotnet.microsoft.com/download) to build

## Build, test and run

```powershell
dotnet build BadgeBar.slnx
dotnet test BadgeBar.slnx          # also enforces 100 % line/branch/method coverage
dotnet run --project src/BadgeBar
```

### Publish a single-file exe

```powershell
dotnet publish src/BadgeBar -p:PublishProfile=win-x64
# -> publish/win-x64/BadgeBar.exe (self-contained, no install needed)
```

Copy `BadgeBar.exe` anywhere and run it. With `LaunchAtLogin` on (the default), it registers itself under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` using its current path, so run it from where you intend to keep it.

### Build the installer

```powershell
.\scriptsuild-installer.ps1
# -> artifacts/installer/BadgeBar-<version>-x64.msi
```

This publishes the exe and packages it with [WiX](https://docs.firegiant.com/wix/) 5, which NuGet restores. The installer is for the current user, so it needs no administrator rights. Uninstalling keeps your settings and logs.

To update an installed copy, change the version first (see below): the installer won't replace a copy of the same version. If a build fails, the errors are in the failure message and the full output is in `artifacts/logs`.

### Change the version

```powershell
.\scriptsump-version.ps1                 # next minor version, e.g. 1.2.0.x -> 1.3.0.<time>
.\scriptsump-version.ps1 -Major          # next major version, e.g. 1.2.0.x -> 2.0.0.<time>
.\scriptsump-version.ps1 -Version 2.5.1  # a specific version    -> 2.5.1.<time>
```

The version has four parts. The last is the time of the bump, as in .NET's automatic versions (seconds since midnight, halved), unless you give all four.

## Configuration

The first run writes `%AppData%\BadgeBar\settings.json` with every default filled in. Edits are picked up while the app is running.

The Settings dialog (**Settings…** on the notification-area icon or the bar's right-click menu) changes the three most common options. It writes only the values it changes, so the rest of your file, including its order, is kept. JSON comments in the file are not kept when the dialog saves. The dialog's **Advanced** tab opens the file for everything else.

| Setting | Default | Meaning |
|---|---|---|
| `Detection.PollingIntervalMilliseconds` | `1000` | How often the taskbar is scanned (minimum 250) |
| `Detection.AutomationTimeoutMilliseconds` | `2000` | UI Automation timeout, so a busy Explorer can't hang the scan |
| `Detection.BadgePatterns` | English patterns | Regexes tried in order. A named group `count` captures the number; a match without it is shown as a dot. A count of `0` means "no badge" |
| `Detection.TreatUnmatchedOverlayAsBadge` | `false` | Show a dot for any overlay icon, even when its text matches no pattern |
| `Detection.AllowList` / `DenyList` | `[]` | App names or IDs to include or exclude (deny wins) |
| `Detection.NameSeparator`, `IgnoredNameSuffixes`, `AppIdPrefix`, `TaskbarHosts`, `TaskbarWindowClassName` | Windows defaults | How button names and the taskbar tree are read. Change these only for other languages or Windows versions |
| `Appearance.BarPosition` | `SameAsTaskbar` | Which edge the bar sits on: `SameAsTaskbar`, `Bottom`, `Top`, `Left` or `Right` |
| `Appearance.IconSize` | `32` | Icon size (DIPs) |
| `Appearance.EdgeMargin`, `OffsetX`, `OffsetY` | `6`, `0`, `0` | Placement relative to the taskbar edge (DIPs) |
| `Appearance.BackgroundColor`, `GlowColor`, `BadgeColor` | dark / blue / red | `#RRGGBB`, `#AARRGGBB` or a colour name |
| `Appearance.GlowMinOpacity`, `GlowMaxOpacity`, `BreathingPeriodSeconds` | `0.3`, `0.7`, `4` | The breathing glow |
| `Appearance.DimAfterSeconds`, `DimmedOpacity` | `30`, `0.4` | Idle dimming (`0` turns it off) |
| `Appearance.PixelShiftAmount`, `PixelShiftPeriodMinutes`, `PixelShiftStepSeconds` | `3`, `6`, `10` | Burn-in drift in physical pixels (`0` turns it off) |
| `Appearance.AnimationFrameRate` | `30` | Frame-rate cap for all animations (applied at start-up) |
| `Appearance.ShowCountlessBadges` | `true` | Show dot badges |
| `Behavior.HideWhenTaskbarShown` | `true` | Hide the bar while the taskbar is shown. When `false`, the bar stays up and moves clear of the taskbar if they share an edge |
| `Behavior.HiddenTaskbarThreshold` | `4` | Pixels of taskbar that may stay on screen while it still counts as hidden |
| `Behavior.TaskbarDebounceMilliseconds` | `50` | How long the taskbar must stay hidden before the bar shows |
| `Behavior.TaskbarFallbackPollMilliseconds`, `FullscreenPollMilliseconds` | `1000` | Safety-net polling |
| `Behavior.HideWhenFullscreen` | `true` | Hide over full-screen apps |
| `Behavior.ShowTrayIcon` | `true` | Notification-area icon |
| `Behavior.LaunchAtLogin` | `true` | Start with Windows: keeps the `Run` registry entry in sync |
| `Behavior.LogLevel` | `Information` | `Trace`/`Verbose`, `Debug`, `Information`, `Warning`, `Error` |

Logs are written to `%AppData%\BadgeBar\logs` and kept for 7 days. Set `LogLevel` to `Trace` to log every taskbar button's name and overlay text, which is the quickest way to write a pattern for an app that isn't detected.

## How it works

See [docs/feasibility.md](docs/feasibility.md) for what the Phase 0 spike found on a real Windows 11 taskbar.

- **Finding badges.** On Windows 11 the taskbar's XAML button tree disappears from the normal UI Automation view while an auto-hidden taskbar is hidden. Badge Bar finds the XAML host window (`Windows.UI.Composition.DesktopWindowContentBridge`) with Win32 instead, then reads the buttons from that window's handle. Each scan fetches every button's name, automation ID (which holds the AppUserModelID) and help text in one cached UI Automation request.
- **Reading badges.** Apps that use overlay icons (classic Outlook, Signal, Teams and others) put the overlay's description in the button's **help text**, for example `"You have new unread email messages."` or `"0 Unread Notifications"`. That text is checked first, then the status part of the button name.
- **Following the taskbar.** A `WinEvent` location hook on Explorer, plus a one-second poll as a safety net. When Explorer restarts, the next poll finds the new taskbar and installs a new hook.
- **Clicking.** Pressing the hidden taskbar's buttons through UI Automation does nothing, so Badge Bar finds the app's window directly:
  1. It matches windows by AppUserModelID or by the executable the ID launches, found through `shell:AppsFolder`.
  2. It restores the window and brings it to the front.
  3. If the app has no window (for example it is minimised to the tray), Badge Bar launches it through `shell:AppsFolder`, which brings single-instance messaging apps forward.
- **Icons** come from the shell (`IShellItemImageFactory` on `shell:AppsFolder\<id>`, or the exe), loaded at twice the display size and cached. Apps without an icon get a letter tile.

### Known limitations

- Only the primary taskbar is followed, and the bar appears on the primary monitor.
- Default badge patterns are English. Add patterns for other display languages.
- An app that shows a badge only as a picture, with no overlay description and no text in its button name, can't be detected.

## Project layout

```
src/
  BadgeBar.Core       net10.0         All behaviour: parsing, scanning, taskbar/fullscreen tracking, presence,
                                      dimming, pixel shift, layout, activation, settings, start-up. No Windows APIs.
  BadgeBar.Interop    net10.0-windows Thin adapters behind Core's Native interfaces: Win32, shell, registry, FlaUI (UIA3).
  BadgeBar            net10.0-windows WPF app: composition root, view models, overlay window, tray icon.
tests/
  BadgeBar.Core.UnitTests             Unit tests for Core.
  BadgeBar.UnitTests                  Unit tests for the WPF app's view models and services.
  Shared/                             Test doubles shared by both (options monitor, dispatchers, time provider).
installer/                            WiX project for the installer (not in the solution; built by the script).
scripts/                              Build the installer, change the version.
.github/workflows/ci.yml             Build, test (with the coverage gate) and publish on Windows.
docs/
  feasibility.md                      Phase 0 findings.
  plans/active/badge-bar.md           The original plan, with progress.
```

### Design notes

- **Dependency injection throughout.** Each project registers its services in an `IServiceModule` class (`CoreServiceModule`, `InteropServiceModule`, `AppServiceModule`). `App.xaml.cs` is the only composition root. Background services implement `IStartable` and are started together by `IApplicationStarter`.
- **No static helpers.** Behaviour lives in injectable instance classes. Time comes from `TimeProvider` and thread hops from `IUiDispatcher`, so timers and threading are deterministic in tests. The only static members are P/Invoke declarations and the WPF attached properties in `BreathingGlow`, both of which the platform requires.
- **One UI thread for state.** UI Automation scans run on the thread pool. Every result, timer tick and hook callback is posted to the UI thread, so the services they feed need no locks.
- **Code quality.**
  - StyleCop.Analyzers and the .NET `latest-recommended` analyzers run with warnings as errors. Code style is enforced at build time from `.editorconfig`.
  - Package versions are managed centrally in `Directory.Packages.props`.
  - Public APIs have XML documentation.

### Test coverage policy

`dotnet test` runs coverlet and **fails below 100 % line, branch and method coverage** (configured in `tests/Directory.Build.props`). Reports are written to `artifacts/coverage/<project>/coverage.cobertura.xml`.

Code that only forwards to the operating system or the UI framework is marked `[ExcludeFromCodeCoverage]` with a reason, and is kept as thin as possible so the logic stays in testable classes:

- every class in `BadgeBar.Interop`
- the composition root (`App`)
- the WPF window code-behind, tray icon and animation behaviour
- the dispatcher and lifetime adapters

## Licence

No licence has been chosen yet.
