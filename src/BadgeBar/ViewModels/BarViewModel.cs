using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Media;
using BadgeBar.Core.Badges;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Presentation;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Taskbar;
using BadgeBar.Core.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Options;

namespace BadgeBar.ViewModels;

/// <summary>
/// The bar: which apps are shown, whether it is visible, how it looks and where it sits.
/// </summary>
public sealed partial class BarViewModel : ObservableObject, IDisposable
{
    /// <summary>Transparent space around the bar inside its window, for the glow, the bubble overhang and the slide animation.</summary>
    public const double WindowPadding = 12;

    /// <summary>How long a removed item animates out before it leaves the collection. Matches the view's exit storyboard.</summary>
    public static readonly TimeSpan ExitAnimationDuration = TimeSpan.FromMilliseconds(250);

    private static readonly Color DefaultBackground = Color.FromArgb(0xB0, 0x10, 0x10, 0x14);
    private static readonly Color DefaultGlow = Color.FromRgb(0x4F, 0xA3, 0xFF);
    private static readonly Color DefaultBadge = Color.FromRgb(0xC4, 0x2B, 0x1C);

    private readonly IBadgeMonitor _badges;
    private readonly IBarPresenceCoordinator _presence;
    private readonly IDimController _dim;
    private readonly IPixelShiftController _pixelShift;
    private readonly IBarLayoutCalculator _layout;
    private readonly IBadgeItemFactory _items;
    private readonly IBrushFactory _brushes;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private readonly Dictionary<BadgeItemViewModel, ITimer> _pendingRemovals = [];
    private readonly IDisposable? _settingsSubscription;
    private TaskbarState? _taskbar;
    private PixelSize _windowSize;
    private double _dpiScale = 1;

    /// <summary>
    /// Initializes a new instance of the <see cref="BarViewModel"/> class.
    /// </summary>
    /// <param name="badges">The badge monitor.</param>
    /// <param name="presence">Decides when the bar is shown.</param>
    /// <param name="dim">The idle-dim controller.</param>
    /// <param name="pixelShift">The pixel-shift controller.</param>
    /// <param name="layout">Positions the bar window.</param>
    /// <param name="items">Creates item view models.</param>
    /// <param name="brushes">Creates brushes from settings colours.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public BarViewModel(
        IBadgeMonitor badges,
        IBarPresenceCoordinator presence,
        IDimController dim,
        IPixelShiftController pixelShift,
        IBarLayoutCalculator layout,
        IBadgeItemFactory items,
        IBrushFactory brushes,
        IOptionsMonitor<BadgeBarSettings> settings,
        TimeProvider time,
        IUiDispatcher dispatcher)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _badges = badges;
        _presence = presence;
        _dim = dim;
        _pixelShift = pixelShift;
        _layout = layout;
        _items = items;
        _brushes = brushes;
        _time = time;
        _dispatcher = dispatcher;

        ApplySettings(settings.CurrentValue);
        ApplyBadges(_badges.Current);
        ApplyPresence(_presence.Current);
        IsDimmed = _dim.IsDimmed;

        _badges.BadgesChanged += OnBadgesChanged;
        _presence.PresenceChanged += OnPresenceChanged;
        _dim.Changed += OnDimChanged;
        _pixelShift.Changed += OnPixelShiftChanged;
        _settingsSubscription = settings.OnChange(changed => _dispatcher.Post(() => ApplySettings(changed)));
    }

    /// <summary>Gets the badged apps, including any that are animating out.</summary>
    public ObservableCollection<BadgeItemViewModel> Items { get; } = [];

    /// <summary>Gets or sets a value indicating whether the bar should be on screen.</summary>
    [ObservableProperty]
    public partial bool IsBarVisible { get; set; }

    /// <summary>Gets or sets a value indicating whether the bar is dimmed after a quiet period.</summary>
    [ObservableProperty]
    public partial bool IsDimmed { get; set; }

    /// <summary>Gets or sets the screen edge the bar sits on.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Orientation))]
    public partial ScreenEdge Edge { get; set; }

    /// <summary>Gets or sets where the bar window's top-left corner should be, in physical pixels.</summary>
    [ObservableProperty]
    public partial PixelPoint? WindowPosition { get; set; }

    /// <summary>Gets or sets the icon size in device-independent pixels.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MonogramFontSize))]
    public partial double IconSize { get; set; }

    /// <summary>Gets the font size of the letter shown for apps without an icon.</summary>
    public double MonogramFontSize => IconSize / 2;

    /// <summary>Gets or sets the bar background.</summary>
    [ObservableProperty]
    public partial Brush BackgroundBrush { get; set; }

    /// <summary>Gets or sets the glow drawn behind each icon.</summary>
    [ObservableProperty]
    public partial Brush GlowBrush { get; set; }

    /// <summary>Gets or sets the count bubble's background.</summary>
    [ObservableProperty]
    public partial Brush BadgeBrush { get; set; }

    /// <summary>Gets or sets the glow opacity at the bottom of a breath.</summary>
    [ObservableProperty]
    public partial double GlowMinOpacity { get; set; }

    /// <summary>Gets or sets the glow opacity at the top of a breath.</summary>
    [ObservableProperty]
    public partial double GlowMaxOpacity { get; set; }

    /// <summary>Gets or sets the length of one breath.</summary>
    [ObservableProperty]
    public partial TimeSpan BreathingPeriod { get; set; }

    /// <summary>Gets or sets the bar opacity while dimmed.</summary>
    [ObservableProperty]
    public partial double DimmedOpacity { get; set; }

    /// <summary>Gets the direction icons are laid out in.</summary>
    public Orientation Orientation => Edge is ScreenEdge.Left or ScreenEdge.Right ? Orientation.Vertical : Orientation.Horizontal;

    /// <summary>
    /// Records the window's rendered size so it can be positioned. Called by the view whenever its size or DPI changes.
    /// </summary>
    /// <param name="width">The window width in device-independent pixels.</param>
    /// <param name="height">The window height in device-independent pixels.</param>
    /// <param name="dpiScale">Physical pixels per device-independent pixel.</param>
    public void UpdateWindowSize(double width, double height, double dpiScale)
    {
        _dpiScale = dpiScale > 0 ? dpiScale : 1;
        _windowSize = new PixelSize((int)Math.Round(width * _dpiScale), (int)Math.Round(height * _dpiScale));
        UpdatePosition();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _badges.BadgesChanged -= OnBadgesChanged;
        _presence.PresenceChanged -= OnPresenceChanged;
        _dim.Changed -= OnDimChanged;
        _pixelShift.Changed -= OnPixelShiftChanged;
        _settingsSubscription?.Dispose();

        foreach (var timer in _pendingRemovals.Values)
        {
            timer.Dispose();
        }

        foreach (var item in Items)
        {
            item.Dispose();
        }
    }

    private void OnBadgesChanged(object? sender, ValueChangedEventArgs<IReadOnlyList<TaskbarBadge>> e) => ApplyBadges(e.Value);

    private void OnPresenceChanged(object? sender, ValueChangedEventArgs<BarPresence> e) => ApplyPresence(e.Value);

    private void OnDimChanged(object? sender, ValueChangedEventArgs<bool> e) => IsDimmed = e.Value;

    private void OnPixelShiftChanged(object? sender, ValueChangedEventArgs<PixelPoint> e) => UpdatePosition();

    private void ApplySettings(BadgeBarSettings settings)
    {
        var appearance = settings.Appearance;
        IconSize = Math.Max(8, appearance.IconSize);
        BackgroundBrush = _brushes.CreateSolid(appearance.BackgroundColor, DefaultBackground);
        GlowBrush = _brushes.CreateGlow(appearance.GlowColor, DefaultGlow);
        BadgeBrush = _brushes.CreateSolid(appearance.BadgeColor, DefaultBadge);
        GlowMinOpacity = Math.Clamp(appearance.GlowMinOpacity, 0, 1);
        GlowMaxOpacity = Math.Clamp(appearance.GlowMaxOpacity, GlowMinOpacity, 1);
        BreathingPeriod = TimeSpan.FromSeconds(Math.Max(0.5, appearance.BreathingPeriodSeconds));
        DimmedOpacity = Math.Clamp(appearance.DimmedOpacity, 0.05, 1);
        UpdatePosition();
    }

    private void ApplyPresence(BarPresence presence)
    {
        _taskbar = presence.Taskbar;
        Edge = presence.Edge;
        IsBarVisible = presence.IsVisible;
        UpdatePosition();
    }

    private void ApplyBadges(IReadOnlyList<TaskbarBadge> badges)
    {
        var changed = false;
        var incoming = badges.Select(b => b.AppId).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var item in Items)
        {
            if (item.IsLeaving || incoming.Contains(item.AppId))
            {
                continue;
            }

            item.BeginLeave();
            ScheduleRemoval(item);
            changed = true;
        }

        foreach (var badge in badges)
        {
            var existing = Items.FirstOrDefault(i => string.Equals(i.AppId, badge.AppId, StringComparison.OrdinalIgnoreCase));
            if (existing is null)
            {
                Items.Add(_items.Create(badge));
                changed = true;
                continue;
            }

            CancelRemoval(existing);
            changed |= existing.Update(badge);
        }

        if (changed)
        {
            _dim.NotifyActivity();
        }
    }

    private void ScheduleRemoval(BadgeItemViewModel item)
    {
        _pendingRemovals[item] = _time.CreateTimer(
            _ => _dispatcher.Post(() => Remove(item)),
            null,
            ExitAnimationDuration,
            Timeout.InfiniteTimeSpan);
    }

    private void CancelRemoval(BadgeItemViewModel item)
    {
        if (_pendingRemovals.Remove(item, out var timer))
        {
            timer.Dispose();
        }
    }

    private void Remove(BadgeItemViewModel item)
    {
        if (!_pendingRemovals.Remove(item, out var timer))
        {
            return;
        }

        timer.Dispose();
        Items.Remove(item);
        item.Dispose();
    }

    private void UpdatePosition()
    {
        if (_taskbar is null || _windowSize.Width <= 0 || _windowSize.Height <= 0)
        {
            return;
        }

        WindowPosition = _layout.Calculate(Edge, _taskbar, _windowSize, _dpiScale, WindowPadding);
    }
}
