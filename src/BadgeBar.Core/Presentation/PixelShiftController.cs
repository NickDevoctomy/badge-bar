using BadgeBar.Core.Geometry;
using BadgeBar.Core.Hosting;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Moves the bar along a slow Lissajous path, stepping every few seconds.
/// </summary>
/// <remarks>
/// The vertical cycle is the horizontal one scaled by the golden ratio, so the path takes a long time
/// to repeat and the bar's edges keep landing on different pixels.
/// </remarks>
public sealed class PixelShiftController : IPixelShiftController, IStartable, IDisposable
{
    private const double GoldenRatio = 1.618033988749895;

    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private ITimer? _timer;
    private long _startTimestamp;

    /// <summary>
    /// Initializes a new instance of the <see cref="PixelShiftController"/> class.
    /// </summary>
    /// <param name="settings">The current settings.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public PixelShiftController(IOptionsMonitor<BadgeBarSettings> settings, TimeProvider time, IUiDispatcher dispatcher)
    {
        _settings = settings;
        _time = time;
        _dispatcher = dispatcher;
    }

    /// <inheritdoc />
    public event EventHandler<ValueChangedEventArgs<PixelPoint>>? Changed;

    /// <inheritdoc />
    public PixelPoint Offset { get; private set; }

    /// <inheritdoc />
    public void Start()
    {
        if (_timer is not null)
        {
            return;
        }

        _startTimestamp = _time.GetTimestamp();
        var step = TimeSpan.FromSeconds(Math.Max(1, _settings.CurrentValue.Appearance.PixelShiftStepSeconds));
        _timer = _time.CreateTimer(_ => _dispatcher.Post(Step), null, step, step);
    }

    /// <inheritdoc />
    public void Dispose() => _timer?.Dispose();

    private void Step()
    {
        var appearance = _settings.CurrentValue.Appearance;
        var amplitude = Math.Max(0, appearance.PixelShiftAmount);
        var period = TimeSpan.FromMinutes(Math.Max(0.1, appearance.PixelShiftPeriodMinutes));
        var phase = 2 * Math.PI * (_time.GetElapsedTime(_startTimestamp) / period);

        var offset = new PixelPoint(
            (int)Math.Round(amplitude * Math.Sin(phase)),
            (int)Math.Round(amplitude * Math.Sin(phase / GoldenRatio)));

        if (offset == Offset)
        {
            return;
        }

        Offset = offset;
        Changed?.Invoke(this, new ValueChangedEventArgs<PixelPoint>(offset));
    }
}
