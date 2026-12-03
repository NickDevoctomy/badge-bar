using BadgeBar.Core.Threading;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Dims the bar after a period without badge changes.
/// </summary>
public interface IDimController
{
    /// <summary>Raised on the UI thread when <see cref="IsDimmed"/> changes.</summary>
    event EventHandler<ValueChangedEventArgs<bool>>? Changed;

    /// <summary>Gets a value indicating whether the bar should be dimmed.</summary>
    bool IsDimmed { get; }

    /// <summary>Restores full brightness and restarts the idle countdown.</summary>
    void NotifyActivity();
}
