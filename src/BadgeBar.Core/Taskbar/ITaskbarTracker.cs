using BadgeBar.Core.Threading;

namespace BadgeBar.Core.Taskbar;

/// <summary>
/// Follows the taskbar as it auto-hides and reappears.
/// </summary>
public interface ITaskbarTracker
{
    /// <summary>Raised on the UI thread when the taskbar's state changes.</summary>
    event EventHandler<ValueChangedEventArgs<TaskbarState>>? StateChanged;

    /// <summary>Gets the current state, or <see langword="null"/> if the taskbar has not been found yet.</summary>
    TaskbarState? Current { get; }
}
