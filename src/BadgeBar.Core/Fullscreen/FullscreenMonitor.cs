using BadgeBar.Core.Hosting;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Fullscreen;

/// <summary>
/// Polls <see cref="IFullscreenDetector"/> on the UI thread and reports changes.
/// </summary>
public sealed class FullscreenMonitor : IFullscreenMonitor, IStartable, IDisposable
{
    private readonly IFullscreenDetector _detector;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private ITimer? _timer;

    /// <summary>
    /// Initializes a new instance of the <see cref="FullscreenMonitor"/> class.
    /// </summary>
    /// <param name="detector">The full-screen detector.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public FullscreenMonitor(
        IFullscreenDetector detector,
        IOptionsMonitor<BadgeBarSettings> settings,
        TimeProvider time,
        IUiDispatcher dispatcher)
    {
        _detector = detector;
        _settings = settings;
        _time = time;
        _dispatcher = dispatcher;
    }

    /// <inheritdoc />
    public event EventHandler<ValueChangedEventArgs<bool>>? Changed;

    /// <inheritdoc />
    public bool IsFullscreen { get; private set; }

    /// <inheritdoc />
    public void Start()
    {
        if (_timer is not null)
        {
            return;
        }

        Check();
        var interval = TimeSpan.FromMilliseconds(Math.Max(100, _settings.CurrentValue.Behavior.FullscreenPollMilliseconds));
        _timer = _time.CreateTimer(_ => _dispatcher.Post(Check), null, interval, interval);
    }

    /// <inheritdoc />
    public void Dispose() => _timer?.Dispose();

    private void Check()
    {
        var isFullscreen = _settings.CurrentValue.Behavior.HideWhenFullscreen && _detector.IsFullscreenActive();
        if (isFullscreen == IsFullscreen)
        {
            return;
        }

        IsFullscreen = isFullscreen;
        Changed?.Invoke(this, new ValueChangedEventArgs<bool>(isFullscreen));
    }
}
