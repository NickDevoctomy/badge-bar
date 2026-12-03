using Microsoft.Extensions.Options;

namespace BadgeBar.UnitTests.TestDoubles;

/// <summary>
/// An <see cref="IOptionsMonitor{TOptions}"/> whose value tests can change, notifying listeners like a file reload would.
/// </summary>
/// <typeparam name="T">The options type.</typeparam>
public sealed class TestOptionsMonitor<T> : IOptionsMonitor<T>
{
    private readonly List<Action<T, string?>> _listeners = [];

    public TestOptionsMonitor(T value)
    {
        CurrentValue = value;
    }

    public T CurrentValue { get; private set; }

    public int ListenerCount => _listeners.Count;

    public T Get(string? name) => CurrentValue;

    public IDisposable OnChange(Action<T, string?> listener)
    {
        _listeners.Add(listener);
        return new Subscription(() => _listeners.Remove(listener));
    }

    public void Set(T value)
    {
        CurrentValue = value;
        foreach (var listener in _listeners.ToList())
        {
            listener(value, Options.DefaultName);
        }
    }

    private sealed class Subscription(Action unsubscribe) : IDisposable
    {
        public void Dispose() => unsubscribe();
    }
}
