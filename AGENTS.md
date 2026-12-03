# AGENTS.md

Instructions for AI coding agents working on badge-bar.

## Rules

1. **Never run git commands in this repository.** Not even read-only ones. Version control here is the
   maintainer's alone: they review, commit and push.
   - The same applies to `gh` and any other tool that talks to GitHub.
   - To delete or move files, use plain file operations.
   - If a step seems to need git, stop and ask.
2. **NEVER touch any other repository unless the maintainer has discussed and agreed it beforehand.** That includes
   the other project folders next to this one (`E:\Source\misc\*`).
   - "Touch" means search, list, read, build or change.
   - Agreement must be explicit. An answer to a different question (e.g. about scope) is not agreement.
   - Agreement covers only the change discussed. A further change there needs agreeing again.
3. **No AI attribution.** Never add `Co-Authored-By`, "Generated with…" or similar lines to files, commits or PRs.
4. **Never publish anything.**
   - Don't create tags or GitHub releases, upload builds, or push packages.
   - `dotnet publish` to the local `publish/` folder is a build step and is fine.
5. **Leave the maintainer's machine as you found it.** Running Badge Bar changes real state outside the repository;
   see "Running the app" for the rules.
6. If an action is blocked or fails, stop and report it. Don't substitute a different or more destructive action.
7. **Report honestly how things were checked.**
   - Say exactly what was run: which suites, which configuration.
   - Say what was skipped, and why. In particular, say whether a change was seen working in the running app or only
     in unit tests.
   - A pass with rules or tests switched off is not a pass.
   - If something failed and you could not find out why, say so.
8. **When reviewing the maintainer's own edits, list the fixes.** Don't hand back a rewritten copy of their work.
9. **A question or an instruction for the maintainer always comes last.** Never ask a question, or give steps for them
   to follow, and then carry on with tool calls: their output pushes it off screen.
   - Either stop and wait for their answer,
   - or do the tool calls first, and ask or instruct at the end of the reply.

## Project

Badge Bar is a small, dock-style floating bar for Windows 11. It shows only the apps that have taskbar notification
badges, and only while the auto-hidden taskbar is hidden. It is built for OLED screens: everything on it moves
slowly and it dims when idle. The README covers the features, settings and architecture. `docs/feasibility.md` has
the platform facts the design rests on; read it before changing how badges are detected or how apps are activated.

It is a WPF app on .NET 10 (`global.json`). It reads the taskbar through UI Automation (FlaUI, UIA3) and Win32.

Layout:

- `src/BadgeBar.Core` (`net10.0`): all behaviour, with no Windows APIs.
  - Badge parsing and scanning, taskbar and full-screen tracking.
  - Bar presence, dimming, pixel shift and layout.
  - App activation, settings and launch at sign-in.
  - `Native/` holds the interfaces for everything the OS provides.
- `src/BadgeBar.Interop` (`net10.0-windows`): thin adapters that implement those interfaces over Win32, the shell,
  the registry and FlaUI. `NativeMethods` holds the P/Invoke declarations.
- `src/BadgeBar` (`net10.0-windows`, WPF): the composition root (`App.xaml.cs`), view models, the overlay window,
  the tray icon and the glow animation behaviour.
- `tests/BadgeBar.Core.UnitTests` and `tests/BadgeBar.UnitTests`: unit tests. `tests/Shared/` holds test doubles compiled into
  both.
- `docs/feasibility.md`: what the Phase 0 spike found on a real taskbar.
- `docs/plans/active/badge-bar.md`: the original plan, with progress ticked off.
- `.github/workflows/ci.yml`: builds, tests and publishes on Windows.

The project is in development and unreleased. Nobody else uses it yet.

## Platform facts

These were found the hard way and are easy to break. `docs/feasibility.md` has the detail.

- **While the taskbar is hidden, its XAML button tree is missing from the normal UI Automation view.** Buttons are
  read by finding the host window (`Windows.UI.Composition.DesktopWindowContentBridge`) with Win32 and calling
  `FromHandle` on it. Don't "simplify" this into a walk down from the desktop.
- **Overlay badges are in the button's HelpText,** not its name: e.g. Outlook's `"You have new unread email
  messages."`. A count of zero (Signal's `"0 Unread Notifications"`) means no badge.
- **Read optional UIA properties with `ValueOrDefault`.** Reading `HelpText` directly throws
  `PropertyNotSupportedException` on elements that don't have it.
- **Taskbar buttons can't be clicked programmatically while the taskbar is hidden.** They don't support `Invoke`, and
  `LegacyIAccessible.DoDefaultAction` does nothing. Activation finds the app's window by AppUserModelID or executable
  (through `shell:AppsFolder`) and brings it forward, or launches the app.
- **Many desktop apps (Signal, Outlook) set their AppUserModelID only for their whole process,** where other processes
  can't read it. That is why windows are also matched by executable path.

## Design rules

- **Dependency injection throughout.**
  - Every piece of behaviour is an injectable class behind an interface.
  - Each project registers its services in an instance `IServiceModule` class (`CoreServiceModule`,
    `InteropServiceModule`, `AppServiceModule`), not in static `Add*` extension methods.
  - `App.xaml.cs` is the only composition root.
  - Background services implement `IStartable`; `IApplicationStarter` starts them on the UI thread.
- **No static helper classes.** The only statics are the P/Invoke declarations in `NativeMethods` and the WPF attached
  properties in `BreathingGlow`, which the platform requires. Private static methods inside a class are fine.
- **Core has no Windows dependencies.** New OS access gets an interface in `BadgeBar.Core/Native` and an adapter in
  `BadgeBar.Interop`.
  - Adapters stay thin: they call the OS and return the result. Any decision belongs in Core, where it can be tested.
  - Adapters are marked `[ExcludeFromCodeCoverage(Justification = "...")]`.
- **One UI thread for state.**
  - UI Automation scans run on the thread pool. Timer ticks, scan results and hook callbacks are posted through
    `IUiDispatcher`, so the services they feed need no locks.
  - The WinEvent hook must be installed and removed on the UI thread.
- **Use `TimeProvider` for time and timers.** Tests use `FakeTimeProvider`, or `ManualTimeProvider` (in
  `tests/Shared`) where a callback must fire while another is still running.
- **MVVM.**
  - View models use CommunityToolkit.Mvvm (`[ObservableProperty]` on partial properties, `[RelayCommand]`).
  - Code-behind in `Views/` is limited to animations and Win32 window placement. Logic goes in view models.
  - Storyboards inside templates can't take bindings; per-item animation values are applied from code
    (`BreathingGlow`).
- **Settings.**
  - Settings live in `%AppData%\BadgeBar\settings.json`. They are bound to `BadgeBarSettings` and read through
    `IOptionsMonitor`, so edits apply while the app runs.
  - List defaults go in `SettingsDefaults` (applied after binding), not in property initialisers: configuration
    binding appends to pre-filled lists.
  - A new or changed setting also goes in the README's configuration table.
- **Logging** uses source-generated `[LoggerMessage]` partial methods on the class that logs, not
  `logger.LogX(...)` calls.
- **Keep it cheap.** The bar runs all day. Measure idle CPU after changing animations, polling or the window, and
  report the number.

## Build and test

Prerequisites: the .NET SDK pinned in `global.json`.

**Build from the folder's real path, `E:\Source\Misc\badge-bar` (capital M).** From a differently-cased path
(e.g. `E:\Source\misc\...`) MSBuild can pass `.editorconfig` and the source files to the compiler with different
casing. The compiler then ignores `.editorconfig`, and hundreds of SA1101, SA1309 and SA1633 errors appear in files
nobody changed. Change to the correctly-cased folder before building; don't suppress the errors.

```powershell
dotnet build BadgeBar.slnx
dotnet test BadgeBar.slnx
dotnet publish src/BadgeBar -p:PublishProfile=win-x64   # single-file exe in publish/win-x64/
```

- **Warnings are errors.** StyleCop.Analyzers and the .NET `latest-recommended` analyzers run on every project. House
  style is in `.editorconfig` and `stylecop.json`.
  - Fix warnings; don't suppress them without the maintainer's agreement.
  - The existing suppressions (catch-all `CA1031` in best-effort code, and two in `App.xaml.cs`) each carry a reason.
- **Coverage must stay at 100 %** for lines, branches and methods. `dotnet test` runs coverlet and fails below that
  (`tests/Directory.Build.props`). Reports go to `artifacts/coverage/<project>/coverage.cobertura.xml`; read them to
  find the gaps.
  - Close a gap with a test. Use `[ExcludeFromCodeCoverage]` only for code that just forwards to the OS or WPF, and
    always with a justification.
  - Coverlet counts `event?.Invoke` and `?.` as branches: cover the "no subscriber" and "null" cases too.
- **Unit tests:**
  - xUnit v3 and NSubstitute.
  - One test class per file, named after the class under test.
  - Name them `Given<State>_When<Action>_Then<Outcome>` (e.g.
    `GivenAnOverlayCountOfZero_WhenParsing_ThenThereIsNoBadgeEvenIfTheNameHasOne`).
  - Mark the parts of every test method with `// Arrange`, `// Act` and `// Assert` comments (`// Act & Assert` where
    the assert does the acting, e.g. `Assert.Throws`). Leave out `// Arrange` when there is nothing to arrange.
  - Test projects end in `.UnitTests`, and their namespaces must contain that suffix. The shared test doubles are in
    `BadgeBar.UnitTests.TestDoubles`.
  - NSubstitute returns `""`, not `null`, from unconfigured string members. Configure `.Returns((string?)null)` when a
    test needs a missing value.
- **Never work around a build failure.**
  - If a build fails for a reason you don't understand, stop and show the maintainer the full error. Don't retry with
    something changed until it passes.
  - Never add a build flag, environment variable, clean-up step (deleting `bin` or `obj`) or build server shutdown to
    get past a failure: not in workflows, scripts, project files or test code, and not in your own shell.

## Running the app

A running Badge Bar touches real state on the maintainer's machine.

- **`%AppData%\BadgeBar`** holds the maintainer's `settings.json` and logs.
  - Never delete or overwrite their settings. To try a setting, change only that value, and put it back afterwards.
  - Read the logs there to check behaviour. Set `LogLevel` to `Trace` to log every taskbar button's name and overlay
    text.
- **Launch at sign-in.** With `LaunchAtLogin` on (the default), the app writes its own path to
  `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. A Debug or scratch build would replace the maintainer's real
  entry.
  - Before running anything but their installed copy, make sure `LaunchAtLogin` is `false`.
  - Afterwards, check that the `BadgeBar` value is what it was before.
- **Only one copy runs at a time** (a named mutex). If the maintainer's copy is running, a new one exits at once.
  - Don't stop their copy without asking.
  - Stop the copies you start when you are done.
- **Don't act on the maintainer's apps.** Clicking a badge brings that app to the front, and the fallback launches it.
  - Test activation, overlay badges and window handling on a throwaway window you create (e.g. a WinForms form using
    `ITaskbarList3::SetOverlayIcon`), not on their Outlook, Signal or other apps.
  - Ask before anything that would change which window they are using.
- **Spikes and experiments** go in the session scratchpad, never in the repository.
- **Screenshots** of the screen show the maintainer's desktop. Capture only the bar's area, and don't add new ones to
  the repository without asking.

## Plan and docs

- Keep `docs/plans/active/badge-bar.md` up to date: tick items as they are done, and note where the approach differs
  from the plan.
- Record new platform findings in `docs/feasibility.md`.
- Keep the README in step with features, settings and the project layout.
- The version is `Version` in `Directory.Build.props`. Don't change it unless asked.
