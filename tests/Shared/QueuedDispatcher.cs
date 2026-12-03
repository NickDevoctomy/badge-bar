using BadgeBar.Core.Threading;

namespace BadgeBar.UnitTests.TestDoubles;

/// <summary>
/// Holds posted work until the test runs it, to model work that is queued but not yet executed.
/// </summary>
public sealed class QueuedDispatcher : IUiDispatcher
{
    private readonly Queue<Action> _queue = new();

    public int Pending => _queue.Count;

    public void Post(Action action) => _queue.Enqueue(action);

    public void RunAll()
    {
        while (_queue.TryDequeue(out var action))
        {
            action();
        }
    }
}
