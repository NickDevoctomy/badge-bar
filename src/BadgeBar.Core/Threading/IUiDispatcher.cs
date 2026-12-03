namespace BadgeBar.Core.Threading;

/// <summary>
/// Queues work onto the UI thread.
/// </summary>
/// <remarks>
/// Badge Bar keeps all state on the UI thread: background timers and scans post their results here,
/// so the services they feed need no locks.
/// </remarks>
public interface IUiDispatcher
{
    /// <summary>Queues an action to run on the UI thread without waiting for it.</summary>
    /// <param name="action">The action to run.</param>
    void Post(Action action);
}
