using BadgeBar.Core.Badges;
using BadgeBar.Core.Fullscreen;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Hosting;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Taskbar;
using BadgeBar.Core.Threading;
using Microsoft.Extensions.Options;

namespace BadgeBar.Core.Presentation;

/// <summary>
/// Shows the bar when at least one app is badged, nothing is full-screen and the taskbar has been found, and
/// (unless <see cref="BehaviorSettings.HideWhenTaskbarShown"/> is off) the taskbar is hidden. Picks the bar's edge
/// from <see cref="AppearanceSettings.BarPosition"/>.
/// </summary>
public sealed class BarPresenceCoordinator : IBarPresenceCoordinator, IStartable, IDisposable
{
    private readonly ITaskbarTracker _taskbar;
    private readonly IFullscreenMonitor _fullscreen;
    private readonly IBadgeMonitor _badges;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly IUiDispatcher _dispatcher;
    private IDisposable? _settingsSubscription;
    private bool _started;

    /// <summary>
    /// Initializes a new instance of the <see cref="BarPresenceCoordinator"/> class.
    /// </summary>
    /// <param name="taskbar">The taskbar tracker.</param>
    /// <param name="fullscreen">The full-screen monitor.</param>
    /// <param name="badges">The badge monitor.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public BarPresenceCoordinator(
        ITaskbarTracker taskbar,
        IFullscreenMonitor fullscreen,
        IBadgeMonitor badges,
        IOptionsMonitor<BadgeBarSettings> settings,
        IUiDispatcher dispatcher)
    {
        _taskbar = taskbar;
        _fullscreen = fullscreen;
        _badges = badges;
        _settings = settings;
        _dispatcher = dispatcher;
    }

    /// <inheritdoc />
    public event EventHandler<ValueChangedEventArgs<BarPresence>>? PresenceChanged;

    /// <inheritdoc />
    public BarPresence Current { get; private set; } = new(false, ScreenEdge.Bottom, null);

    /// <inheritdoc />
    public void Start()
    {
        if (_started)
        {
            return;
        }

        _started = true;
        _taskbar.StateChanged += OnInputChanged;
        _fullscreen.Changed += OnInputChanged;
        _badges.BadgesChanged += OnInputChanged;
        _settingsSubscription = _settings.OnChange(_ => _dispatcher.Post(Recompute));
        Recompute();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _taskbar.StateChanged -= OnInputChanged;
        _fullscreen.Changed -= OnInputChanged;
        _badges.BadgesChanged -= OnInputChanged;
        _settingsSubscription?.Dispose();
    }

    private static ScreenEdge ResolveEdge(BarPosition position, TaskbarState? taskbar) => position switch
    {
        BarPosition.Bottom => ScreenEdge.Bottom,
        BarPosition.Top => ScreenEdge.Top,
        BarPosition.Left => ScreenEdge.Left,
        BarPosition.Right => ScreenEdge.Right,
        _ => taskbar?.Placement.Edge ?? ScreenEdge.Bottom,
    };

    private void OnInputChanged(object? sender, EventArgs e) => Recompute();

    private void Recompute()
    {
        var settings = _settings.CurrentValue;
        var taskbar = _taskbar.Current;
        var isVisible = taskbar is not null
            && (taskbar.IsHidden || !settings.Behavior.HideWhenTaskbarShown)
            && !_fullscreen.IsFullscreen
            && _badges.Current.Count > 0;

        var presence = new BarPresence(isVisible, ResolveEdge(settings.Appearance.BarPosition, taskbar), taskbar);
        if (presence == Current)
        {
            return;
        }

        Current = presence;
        PresenceChanged?.Invoke(this, new ValueChangedEventArgs<BarPresence>(presence));
    }
}
