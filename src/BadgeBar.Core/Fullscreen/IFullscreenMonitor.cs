using BadgeBar.Core.Threading;

namespace BadgeBar.Core.Fullscreen;

/// <summary>
/// Keeps track of whether a full-screen app is in front.
/// </summary>
public interface IFullscreenMonitor
{
    /// <summary>Raised on the UI thread when <see cref="IsFullscreen"/> changes.</summary>
    event EventHandler<ValueChangedEventArgs<bool>>? Changed;

    /// <summary>Gets a value indicating whether a full-screen app is in front (and hiding for it is enabled).</summary>
    bool IsFullscreen { get; }
}
