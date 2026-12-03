namespace BadgeBar.Core.Native;

/// <summary>
/// Installs out-of-context WinEvent hooks.
/// </summary>
public interface IWinEventHookFactory
{
    /// <summary>
    /// Listens for window move and resize events raised by one process.
    /// Must be called on a thread that pumps messages; callbacks arrive on that thread.
    /// </summary>
    /// <param name="processId">The process whose windows to watch.</param>
    /// <param name="onLocationChanged">Called with the handle of the window that moved.</param>
    /// <returns>A handle that removes the hook when disposed (on the same thread).</returns>
    IDisposable HookLocationChanges(int processId, Action<nint> onLocationChanged);
}
