using BadgeBar.Core.Geometry;
using BadgeBar.Core.Hosting;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Taskbar;

/// <summary>
/// Tracks the primary taskbar using a WinEvent location hook on Explorer, with a slow poll as a safety net.
/// </summary>
/// <remarks>
/// <para>
/// "Taskbar shown" is published immediately, so the bar gets out of the way as soon as the taskbar starts
/// to slide in. "Taskbar hidden" is published only after it has stayed hidden for the debounce period,
/// so the bar never overlaps a taskbar that is mid-slide or flickering.
/// </para>
/// <para>
/// All work happens on the UI thread: the hook calls back there and timer ticks are posted there.
/// If Explorer restarts, the next poll finds the new taskbar and re-installs the hook.
/// </para>
/// </remarks>
public sealed partial class TaskbarTracker : ITaskbarTracker, IStartable, IDisposable
{
    private readonly IWindowInspector _windows;
    private readonly IWinEventHookFactory _hooks;
    private readonly ITaskbarGeometryAnalyzer _analyzer;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private readonly ILogger<TaskbarTracker> _logger;
    private nint _taskbar;
    private int _hookedProcessId;
    private IDisposable? _hook;
    private ITimer? _pollTimer;
    private ITimer? _debounceTimer;
    private TaskbarState? _pending;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskbarTracker"/> class.
    /// </summary>
    /// <param name="windows">Win32 window queries.</param>
    /// <param name="hooks">The WinEvent hook factory.</param>
    /// <param name="analyzer">The taskbar geometry analyser.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    /// <param name="logger">The logger.</param>
    public TaskbarTracker(
        IWindowInspector windows,
        IWinEventHookFactory hooks,
        ITaskbarGeometryAnalyzer analyzer,
        IOptionsMonitor<BadgeBarSettings> settings,
        TimeProvider time,
        IUiDispatcher dispatcher,
        ILogger<TaskbarTracker> logger)
    {
        _windows = windows;
        _hooks = hooks;
        _analyzer = analyzer;
        _settings = settings;
        _time = time;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    /// <inheritdoc />
    public event EventHandler<ValueChangedEventArgs<TaskbarState>>? StateChanged;

    /// <inheritdoc />
    public TaskbarState? Current { get; private set; }

    /// <inheritdoc />
    public void Start()
    {
        if (_pollTimer is not null)
        {
            return;
        }

        Evaluate();
        var interval = TimeSpan.FromMilliseconds(Math.Max(100, _settings.CurrentValue.Behavior.TaskbarFallbackPollMilliseconds));
        _pollTimer = _time.CreateTimer(_ => _dispatcher.Post(Evaluate), null, interval, interval);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _disposed = true;
        _pollTimer?.Dispose();
        CancelPending();
        _hook?.Dispose();
    }

    private void Evaluate()
    {
        if (_disposed)
        {
            return;
        }

        var settings = _settings.CurrentValue;
        var taskbar = _windows.FindTopLevelWindow(settings.Detection.TaskbarWindowClassName);
        if (taskbar == 0)
        {
            RemoveHook();
            return;
        }

        _taskbar = taskbar;
        EnsureHook(taskbar);

        var bounds = _windows.GetWindowBounds(taskbar);
        var monitor = _windows.GetMonitorBounds(taskbar);
        if (bounds is null || monitor is null)
        {
            return;
        }

        var state = _analyzer.Analyze(bounds.Value, monitor.Value, settings.Behavior.HiddenTaskbarThreshold);
        Apply(state, settings.Behavior);
    }

    private void EnsureHook(nint taskbar)
    {
        var processId = _windows.GetProcessId(taskbar);
        if (_hook is not null && processId == _hookedProcessId)
        {
            return;
        }

        _hook?.Dispose();
        _hook = _hooks.HookLocationChanges(processId, OnLocationChanged);
        _hookedProcessId = processId;
        LogHooked(processId);
    }

    private void RemoveHook()
    {
        if (_hook is null)
        {
            return;
        }

        LogTaskbarLost();
        _hook.Dispose();
        _hook = null;
        _hookedProcessId = 0;
        _taskbar = 0;
    }

    private void OnLocationChanged(nint window)
    {
        if (window == _taskbar)
        {
            Evaluate();
        }
    }

    private void Apply(TaskbarState state, BehaviorSettings behavior)
    {
        if (!state.IsHidden)
        {
            CancelPending();
            Publish(state);
            return;
        }

        if (state == Current)
        {
            CancelPending();
            return;
        }

        if (state == _pending)
        {
            return;
        }

        CancelPending();
        _pending = state;
        var delay = TimeSpan.FromMilliseconds(Math.Max(0, behavior.TaskbarDebounceMilliseconds));
        _debounceTimer = _time.CreateTimer(_ => _dispatcher.Post(PublishPending), null, delay, Timeout.InfiniteTimeSpan);
    }

    private void PublishPending()
    {
        if (_pending is null)
        {
            return;
        }

        var state = _pending;
        CancelPending();
        Publish(state);
    }

    private void CancelPending()
    {
        _pending = null;
        _debounceTimer?.Dispose();
        _debounceTimer = null;
    }

    private void Publish(TaskbarState state)
    {
        if (state == Current)
        {
            return;
        }

        Current = state;
        LogStateChanged(state.IsHidden, state.Placement.Edge);
        StateChanged?.Invoke(this, new ValueChangedEventArgs<TaskbarState>(state));
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Watching taskbar owned by process {ProcessId}")]
    private partial void LogHooked(int processId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Taskbar window disappeared (Explorer restarting?)")]
    private partial void LogTaskbarLost();

    [LoggerMessage(Level = LogLevel.Debug, Message = "Taskbar hidden={IsHidden} edge={Edge}")]
    private partial void LogStateChanged(bool isHidden, ScreenEdge edge);
}
