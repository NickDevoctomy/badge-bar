namespace BadgeBar.Core.Threading;

/// <summary>
/// Event data carrying the new value of something that changed.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
public sealed class ValueChangedEventArgs<T> : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValueChangedEventArgs{T}"/> class.
    /// </summary>
    /// <param name="value">The new value.</param>
    public ValueChangedEventArgs(T value)
    {
        Value = value;
    }

    /// <summary>Gets the new value.</summary>
    public T Value { get; }
}
