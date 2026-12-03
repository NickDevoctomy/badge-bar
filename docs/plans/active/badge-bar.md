# Badge Bar – Project Plan

> **Status (2 December 2026):** M1 to M4 are implemented. The Phase 0 findings are in [`docs/feasibility.md`](../../feasibility.md), and usage and architecture are in the [README](../../../README.md). Still open: multi-monitor bars and testing on Windows 10.
>
> **Since then:**
> - The notification-area menu is now **Settings…**, **About** and **Exit**, and Pause has been removed.
> - A tabbed Settings dialog sets the bar's edge and whether it hides while the taskbar is shown.
> - An About dialog has been added.
> - The Settings dialog has a "Start with Windows" option, and `scripts/bump-version.ps1` sets the version.
> - A WiX installer (`installer/`, built by `scripts/build-installer.ps1`) has been added. The maintainer has installed it successfully. **Open:** updating an installed copy to a newer version is untested.

A small, Mac-dock-style floating bar for Windows that shows **only the apps with taskbar notification badges** while the real (auto-hidden) taskbar is hidden. It disappears when the real taskbar slides in and reappears when it slides away. Icons animate gently so nothing sits static on an OLED panel.

---

## 1. Goals

- See at a glance which apps have unread badges, without moving the mouse.
- Zero interference: never steals focus, never shows in Alt+Tab, hides over fullscreen apps.
- OLED-friendly: no static pixels, low brightness, motion at all times.
- Lightweight: low CPU when idle, a single-exe install, launches at login.

## Non-goals (for v1)

- Replacing the taskbar or showing all running apps.
- Reading notification *content* (Action Center / toasts).
- macOS-style magnification or drag-to-reorder.

---

## 2. Tech stack

| Concern | Choice | Why |
|---|---|---|
| Language / runtime | C# on .NET 8+ | First-class Win32 interop and UI Automation |
| UI | WPF | Transparent, borderless, topmost windows plus a mature animation system |
| Badge detection | UI Automation via **FlaUI** (UIA3) | Only practical way to read other apps' taskbar badges |
| Taskbar visibility | Win32 (`FindWindow`, `GetWindowRect`, `SetWinEventHook`) | Cheap, event-driven |
| Config | JSON file in `%AppData%\BadgeBar\` | Simple, hand-editable |
| Packaging | `dotnet publish` single-file, self-contained | No installer needed |

---

## 3. Architecture

```
┌──────────────────────┐     badge list      ┌──────────────────────┐
│  BadgeWatcher        │ ──────────────────▶ │  BarViewModel        │
│  (UIA, taskbar tree) │                     │  (ObservableCollection│
└──────────────────────┘                     │   of BadgeItem)      │
                                             └──────────┬───────────┘
┌──────────────────────┐   visible/hidden               │ binds
│  TaskbarWatcher      │ ──────────────────▶ ┌──────────▼───────────┐
│  (Win32 hooks)       │                     │  OverlayWindow (WPF) │
└──────────────────────┘                     │  animations, glow    │
┌──────────────────────┐   fullscreen?       └──────────────────────┘
│  FullscreenWatcher   │ ──────────────────▶        ▲
└──────────────────────┘                            │
┌──────────────────────┐                            │
│  Settings (JSON)     │ ───────────────────────────┘
└──────────────────────┘
```

**BadgeItem**: `AppName`, `Count` (int or "•" when there's no number), `Icon` (ImageSource), `UiaElement` reference (for click-to-activate).

---

## 4. Phases

### Phase 0 – Feasibility spike (do this first) ⚠️

The whole idea depends on this step working.

- [x] Use **Accessibility Insights** or **FlaUInspect** to inspect the taskbar on your Windows version.
- [x] Find the taskbar button elements (Win 11: under `Shell_TrayWnd` → `Taskbar.TaskbarFrame`; Win 10: `MSTaskListWClass`).
- [x] Confirm the button **Name** contains badge text (e.g. `"Teams - 3 new notifications"`) for a few real apps: Teams, Outlook, Discord, WhatsApp, Slack. *(Mostly it doesn't: overlay badges appear in the button's **HelpText**. See `docs/feasibility.md`.)*
- [x] Write a console app that prints `AppName: count` once per second. *(Spike used, then replaced by the real app; set `LogLevel` to `Trace` to log every button.)*
- [x] Note which apps *don't* expose badges this way (overlay icons set via `ITaskbarList3::SetOverlayIcon` may only show a description string, or nothing).

**Exit criteria:** console reliably lists badged apps and updates within ~1–2 s of a change.

### Phase 1 – Badge detection service

- [x] `BadgeWatcher` class wrapping FlaUI.
- [x] Parse names with a configurable regex list (handles "1 new notification", "3 notifications", locale differences).
- [x] Prefer **UIA PropertyChanged events** on `Name`; fall back to polling every 1–2 s if events are unreliable. *(Decided to poll: the XAML tree is only reachable from its host window handle while hidden, and polling picks up Explorer restarts for free.)*
- [x] Re-acquire the taskbar tree when Explorer restarts (watch for `TaskbarCreated` window message). *(Each scan starts from `Shell_TrayWnd`; the taskbar tracker re-hooks when Explorer's process ID changes, so no `TaskbarCreated` handler is needed.)*
- [x] Extract app icons (from the UIA element's process exe, or `SHGetFileInfo`), and cache them.
- [x] Optional per-app allow/deny list in config.

### Phase 2 – Taskbar visibility tracking

- [x] Locate `Shell_TrayWnd` (primary). `Shell_SecondaryTrayWnd` (other monitors) is deferred; see the open questions.
- [x] `SetWinEventHook(EVENT_OBJECT_LOCATIONCHANGE)` scoped to Explorer's process; check whether the taskbar rect intersects the visible monitor area.
- [x] Debounce (~50 ms) to avoid flicker during the slide animation.
- [x] Raise `TaskbarShown` / `TaskbarHidden` events.

### Phase 3 – Overlay window

- [x] WPF window: `WindowStyle=None`, `AllowsTransparency=True`, `Topmost=True`, `ShowInTaskbar=False`.
- [x] Extended styles: `WS_EX_TOOLWINDOW` (no Alt+Tab), `WS_EX_NOACTIVATE` (no focus stealing).
- [x] Size the window tightly around the icons so the rest of the screen stays clickable.
- [x] Position: centred on the taskbar edge, small margin, follows taskbar side (bottom/top/left/right).
- [x] Per-monitor DPI awareness v2.
- [x] Hide entirely when there are zero badges.
- [x] Hide when the foreground app is fullscreen (`SHQueryUserNotificationState` or a foreground-window rect check).

### Phase 4 – Animation & OLED care

- [x] **Enter:** icon scales from 0.6→1.0 with spring/back easing plus a fade-in; the bar width animates to fit.
- [x] **Exit:** shrink and fade; the bar collapses smoothly.
- [x] **Bar show/hide** (taskbar toggle): slide and fade, ~150 ms.
- [x] **Idle glow:** slow "breathing" glow behind each icon (opacity 0.3↔0.7, 3–5 s period, staggered per icon).
- [x] **Pixel shift:** whole bar drifts ±2–4 px on a slow loop (minutes) so edges never burn.
- [x] **Badge pulse:** count bubble gently pulses when the number increases.
- [x] **Auto-dim:** drop to ~40 % opacity after N seconds of no change; restore on change.
- [x] Keep it cheap: GPU-composited WPF animations only, no per-frame CPU work; target <1 % CPU idle.

### Phase 5 – Interaction

- [x] Click icon → activate that app (UIA `InvokePattern` on the taskbar button, the same as clicking it). *(The UIA press does nothing on a hidden taskbar, so the app's window is found by AUMID or exe and brought forward, falling back to `shell:AppsFolder`.)*
- [x] Hover → tooltip with the full name and count.
- [x] Right-click bar → menu: Settings, Pause, Exit.
- [x] Tray icon (or no tray icon, configurable) for control.

### Phase 6 – Settings & polish

- [x] `settings.json`: position offset, icon size, glow colour/intensity, dim timeout, pixel-shift amount, polling interval, app allow/deny list, badge regexes.
- [x] Hot-reload settings on file change.
- [x] Launch at login (registry `HKCU\...\Run` or Startup folder shortcut).
- [x] Logging to file for debugging UIA weirdness.
- [x] Single-file publish; README with screenshots.

---

## 5. Risks & mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| Some apps don't expose badges via UIA | Missing notifications | Test early (Phase 0); document unsupported apps; investigate the overlay-icon description fallback |
| Windows updates change the taskbar tree or name format | Detection breaks | Configurable regexes and element paths; log unknown names |
| UIA calls are slow or hang when Explorer is busy | Laggy bar | Run UIA on a background thread with timeouts |
| Explorer restarts | Watchers go stale | Listen for `TaskbarCreated`; rebuild watchers |
| Multi-monitor / mixed DPI | Wrong placement | Per-monitor DPI v2; test 2-screen setups early |
| Bar overlaps the taskbar mid-animation | Visual glitch | Hide on the *start* of the taskbar slide, show after it fully leaves |

---

## 6. Milestones

1. **M1 – Proof:** console app prints live badge counts. *(Phase 0)*
2. **M2 – Ugly but working:** a plain bar shows/hides with the taskbar and lists badged icons. *(Phases 1–3)*
3. **M3 – Pretty:** animations, glow, pixel shift, dimming. *(Phase 4)*
4. **M4 – Daily driver:** click to activate, settings, autostart, fullscreen hiding. *(Phases 5–6)*

---

## 7. Open questions

- Windows 10, 11, or both? → **Built and tested on 11.** The Windows 10 task list (`MSTaskListWClass`) is a configured fallback host but has not been tested.
- Single monitor, or should the bar appear on every monitor that has a taskbar? → **Primary only for v1.** Placement is computed per taskbar, so adding more is an extension.
- Show a dot for apps with a badge but no number (e.g. "new activity")? → **Yes**, configurable with `ShowCountlessBadges`.
- Should clicking an icon also clear or dismiss anything, or just focus the app? → **Just focus.**