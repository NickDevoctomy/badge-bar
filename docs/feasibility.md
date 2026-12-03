# Phase 0: feasibility findings

These are the results of the Phase 0 spike, run against a live Windows 11 taskbar (build 26200, 3440×1440 primary monitor, auto-hide on) on 2 December 2026.

## 1. Where the buttons are

The Windows 11 taskbar's UI Automation tree looks like this:

```
Pane   Shell_TrayWnd                              'Taskbar'
  Pane Windows.UI.Input.InputSite.WindowClass     (XAML island)
    Pane Taskbar.TaskbarFrameAutomationPeer       aid=TaskbarFrame
      Button ToggleButton                         'Start'
      Button Taskbar.TaskListButtonAutomationPeer 'Signal - 1 running window pinned'  aid='Appid: org.whispersystems.signal-desktop'
      Button Taskbar.TaskListButtonAutomationPeer 'Outlook (classic) - 1 running window pinned'  aid='Appid: Microsoft.Office.OUTLOOK.EXE.15'
      ...
```

- App buttons have the class name `Taskbar.TaskListButtonAutomationPeer`.
- The automation ID is `"Appid: "` followed by the AppUserModelID, or by the executable path for apps that have no ID.
- The name is `<app> [- N running window(s)] [pinned]`.
- The managed `System.Windows.Automation` client (UIA2) can't see the XAML island at all. FlaUI's UIA3 client can.

## 2. The tree disappears while the taskbar is hidden

**This is the critical finding.** When the auto-hidden taskbar has slid away (its rectangle is at y=1438 on a 1440-pixel-high screen, with 2 px still showing), the XAML island is missing from the normal UI Automation view and from the raw view. Only `TrayNotifyWnd` and `MSTaskSwWClass` remain. That is exactly when Badge Bar needs to read badges.

**Workaround.** The island's Win32 host windows still exist (they are just invisible):

- `Windows.UI.Composition.DesktopWindowContentBridge`
- `Windows.UI.Input.InputSite.WindowClass`

Finding one with `EnumChildWindows` and calling `IUIAutomation::ElementFromHandle` on it exposes every button, even while the taskbar is hidden. `TaskbarButtonSource` does this.

## 3. Where badge text appears

| App | Name | HelpText (overlay description) |
|---|---|---|
| Outlook (classic), unread mail | `Outlook (classic) - 1 running window pinned` | `You have new unread email messages.` |
| Signal, nothing unread | `Signal - 1 running window pinned` | `0 Unread Notifications` |
| Test window with `ITaskbarList3::SetOverlayIcon(…, "5 unread messages")` | `spike2 - 1 running window` | `5 unread messages` |

- The text passed to `SetOverlayIcon` is exposed as the button's **HelpText**, not its name.
- Badges without a number (Outlook) are worded as "new"/"unread" phrases, so they become dot badges.
- An explicit zero must count as "no badge".
- Packaged apps that use badge notifications (`BadgeUpdateManager`) weren't available to test. The parser also checks the status part of the name, and the patterns can be configured.
- Reading `HelpText` on elements that don't support it throws `PropertyNotSupportedException` in FlaUI. Use `Properties.HelpText.ValueOrDefault`.

## 4. Clicking an icon

- The buttons support only the `LegacyIAccessible`, `ScrollItem` and `Drag` patterns. They don't support `Invoke`.
- `LegacyIAccessible.DoDefaultAction()` ("Press") does nothing while the taskbar is hidden: a minimised test window stayed minimised.
- Apps such as Signal and Outlook set their AppUserModelID only for the whole process. Their windows have no `System.AppUserModel.ID` property, and `GetApplicationUserModelId` fails for them. Packaged apps (Terminal, Snipping Tool, Claude) and Edge do expose an ID.
- `shell:AppsFolder\<id>` → `System.Link.TargetParsingPath` resolves desktop apps to their executable, for example `Signal.exe` and `OUTLOOK.EXE`. Windows can then be matched by process image path.

`WindowAppActivator` combines these:

1. Match a window by AppUserModelID or by executable.
2. Restore it and bring it to the front.
3. If no window matches, launch `shell:AppsFolder\<id>`.

This was verified by restoring a minimised test window.

## 5. Cost

The published app was measured over 10 seconds while idle with one badge showing. It used **about 2.5 % of one core** (0.09 % of total CPU on a 28-thread machine) and a 134 MB working set. Most of that is the 30 fps glow animation on a layered window. Lower `AnimationFrameRate` or set `BreathingPeriodSeconds` higher to cut it further.
