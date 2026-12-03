using BadgeBar.Core.Hosting;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Badges;

/// <summary>
/// Polls the taskbar on a background timer and publishes changes on the UI thread.
/// </summary>
/// <remarks>
/// Polling is used rather than UI Automation property events, which are not raised reliably by the
/// Windows 11 taskbar while it is hidden. Each scan starts from the taskbar window handle again,
/// so an Explorer restart is picked up on the next tick.
/// </remarks>
public sealed partial class BadgeMonitor : IBadgeMonitor, IStartable, IDisposable
{
    private const int MinimumIntervalMilliseconds = 250;

    private readonly IBadgeScanner _scanner;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private readonly ILogger<BadgeMonitor> _logger;
    private ITimer? _timer;
    private IDisposable? _settingsSubscription;
    private int _scanning;
    private int _consecutiveFailures;

    /// <summary>
    /// Initializes a new instance of the <see cref="BadgeMonitor"/> class.
    /// </summary>
    /// <param name="scanner">The badge scanner.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    /// <param name="logger">The logger.</param>
    public BadgeMonitor(
        IBadgeScanner scanner,
        IOptionsMonitor<BadgeBarSettings> settings,
        TimeProvider time,
        IUiDispatcher dispatcher,
        ILogger<BadgeMonitor> logger)
    {
        _scanner = scanner;
        _settings = settings;
        _time = time;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    /// <inheritdoc />
    public event EventHandler<ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>>>? BadgesChanged;

    /// <inheritdoc />
    public IReadOnlyList<TaskbarBadge> Current { get; private set; } = [];

    /// <inheritdoc />
    public void Start()
    {
        if (_timer is not null)
        {
            return;
        }

        var timer = _time.CreateTimer(_ => Poll(), null, TimeSpan.Zero, GetInterval(_settings.CurrentValue));
        _timer = timer;
        _settingsSubscription = _settings.OnChange(settings => timer.Change(GetInterval(settings), GetInterval(settings)));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _settingsSubscription?.Dispose();
        _timer?.Dispose();
    }

    private static TimeSpan GetInterval(BadgeBarSettings settings) =>
        TimeSpan.FromMilliseconds(Math.Max(MinimumIntervalMilliseconds, settings.Detection.PollingIntervalMilliseconds));

    private void Poll()
    {
        if (Interlocked.Exchange(ref _scanning, 1) == 1)
        {
            return;
        }

        try
        {
            var badges = _scanner.Scan();
            _consecutiveFailures = 0;
            _dispatcher.Post(() => Publish(badges));
        }
#pragma warning disable CA1031 // A failed scan (Explorer restarting, UIA timeout) must not stop polling.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            if (++_consecutiveFailures == 1)
            {
                LogScanFailed(ex);
            }
            else
            {
                LogScanStillFailing(_consecutiveFailures, ex);
            }
        }
        finally
        {
            Volatile.Write(ref _scanning, 0);
        }
    }

    private void Publish(IReadOnlyList<TaskbarBadge> badges)
    {
        if (badges.SequenceEqual(Current))
        {
            return;
        }

        Current = badges;
        LogBadgesChanged(badges.Count);
        BadgesChanged?.Invoke(this, new ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>>(badges));
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Taskbar badge scan failed; will keep retrying")]
    private partial void LogScanFailed(Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Taskbar badge scan failed {Count} times in a row")]
    private partial void LogScanStillFailing(int count, Exception exception);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Badges changed: {Count} app(s) badged")]
    private partial void LogBadgesChanged(int count);
}
