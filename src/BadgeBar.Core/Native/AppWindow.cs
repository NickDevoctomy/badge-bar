namespace BadgeBar.Core.Native;

/// <summary>
/// A top-level window that would appear on the taskbar.
/// </summary>
/// <param name="Handle">The window handle.</param>
/// <param name="AppUserModelId">
/// The window's AppUserModelID (from the window itself or its app package), or <see langword="null"/> when the app
/// sets it only process-wide, which cannot be read from outside the process.
/// </param>
/// <param name="ExecutablePath">The full path of the owning process's executable, if it can be read.</param>
public sealed record AppWindow(nint Handle, string? AppUserModelId, string? ExecutablePath);
