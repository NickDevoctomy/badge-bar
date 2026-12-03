using BadgeBar.Core.Badges;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using BadgeBar.Icons;
using Microsoft.Extensions.Options;

namespace BadgeBar.ViewModels;

/// <summary>
/// Default <see cref="IBadgeItemFactory"/>.
/// </summary>
/// <remarks>
/// Each new item's glow starts at a different point in the breathing cycle (stepping by the golden
/// ratio), so neighbouring icons never pulse in step.
/// </remarks>
public sealed class BadgeItemFactory : IBadgeItemFactory
{
    /// <summary>Icons are loaded at this multiple of the display size so they stay sharp on high-DPI screens.</summary>
    public const int IconOversampling = 2;

    private const double GoldenRatioFraction = 0.6180339887498949;

    private readonly IAppIconProvider _icons;
    private readonly IAppActivator _activator;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private int _created;

    /// <summary>
    /// Initializes a new instance of the <see cref="BadgeItemFactory"/> class.
    /// </summary>
    /// <param name="icons">The icon provider.</param>
    /// <param name="activator">The app activator.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public BadgeItemFactory(
        IAppIconProvider icons,
        IAppActivator activator,
        IOptionsMonitor<BadgeBarSettings> settings,
        TimeProvider time,
        IUiDispatcher dispatcher)
    {
        _icons = icons;
        _activator = activator;
        _settings = settings;
        _time = time;
        _dispatcher = dispatcher;
    }

    /// <inheritdoc />
    public BadgeItemViewModel Create(TaskbarBadge badge)
    {
        ArgumentNullException.ThrowIfNull(badge);

        var appearance = _settings.CurrentValue.Appearance;
        var icon = _icons.GetIcon(badge.AppId, appearance.IconSize * IconOversampling);
        var cycle = (_created++ * GoldenRatioFraction) % 1;
        var phase = TimeSpan.FromSeconds(appearance.BreathingPeriodSeconds * cycle);

        return new BadgeItemViewModel(badge, icon, phase, _activator, _time, _dispatcher);
    }
}
