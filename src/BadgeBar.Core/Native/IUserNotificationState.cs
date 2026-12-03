namespace BadgeBar.Core.Native;

/// <summary>
/// Windows' own view of whether now is a bad time to show notifications.
/// </summary>
public interface IUserNotificationState
{
    /// <summary>
    /// Determines whether a full-screen app, a Direct3D game or presentation mode is active.
    /// </summary>
    /// <returns><see langword="true"/> if Windows reports a busy or full-screen state.</returns>
    bool IsFullscreenOrBusy();
}
