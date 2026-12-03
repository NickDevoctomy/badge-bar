using BadgeBar.Core.Hosting;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Counts down from the last activity and dims the bar when the countdown ends.
/// </summary>
public sealed class DimController : IDimController, IStartable, IDisposable
{
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private ITimer? _timer;

    /// <summary>
    /// Initializes a new instance of the <see cref="DimController"/> class.
    /// </summary>
    /// <param name="settings">The current settings.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public DimController(IOptionsMonitor<BadgeBarSettings> settings, TimeProvider time, IUiDispatcher dispatcher)
    {
        _settings = settings;
        _time = time;
        _dispatcher = dispatcher;
    }

    /// <inheritdoc />
    public event EventHandler<ValueChangedEventArgs<bool>>? Changed;

    /// <inheritdoc />
    public bool IsDimmed { get; private set; }

    /// <inheritdoc />
    public void Start() => NotifyActivity();

    /// <inheritdoc />
    public void NotifyActivity()
    {
        SetDimmed(false);
        _timer?.Dispose();
        _timer = null;

        var seconds = _settings.CurrentValue.Appearance.DimAfterSeconds;
        if (seconds > 0)
        {
            _timer = _time.CreateTimer(_ => _dispatcher.Post(() => SetDimmed(true)), null, TimeSpan.FromSeconds(seconds), Timeout.InfiniteTimeSpan);
        }
    }

    /// <inheritdoc />
    public void Dispose() => _timer?.Dispose();

    private void SetDimmed(bool isDimmed)
    {
        if (IsDimmed == isDimmed)
        {
            return;
        }

        IsDimmed = isDimmed;
        Changed?.Invoke(this, new ValueChangedEventArgs<bool>(isDimmed));
    }
}
