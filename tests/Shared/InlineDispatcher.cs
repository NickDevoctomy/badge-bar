using BadgeBar.Core.Threading;

namespace BadgeBar.UnitTests.TestDoubles;

/// <summary>
/// Runs posted work immediately, as if the caller were already on the UI thread.
/// </summary>
public sealed class InlineDispatcher : IUiDispatcher
{
    public void Post(Action action) => action();
}
