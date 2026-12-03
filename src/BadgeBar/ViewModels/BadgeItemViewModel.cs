using System.Globalization;
using System.Windows.Media;
using BadgeBar.Core.Badges;
using BadgeBar.Core.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadgeBar.ViewModels;

/// <summary>
/// One badged app on the bar.
/// </summary>
public sealed partial class BadgeItemViewModel : ObservableObject, IDisposable
{
    /// <summary>The largest count shown before switching to "99+".</summary>
    public const int MaxDisplayedCount = 99;

    /// <summary>How long the count bubble stays in its pulsed state.</summary>
    public static readonly TimeSpan PulseDuration = TimeSpan.FromMilliseconds(700);

    private readonly IAppActivator _activator;
    private readonly TimeProvider _time;
    private readonly IUiDispatcher _dispatcher;
    private ITimer? _pulseTimer;

    /// <summary>
    /// Initializes a new instance of the <see cref="BadgeItemViewModel"/> class.
    /// </summary>
    /// <param name="badge">The badge to show.</param>
    /// <param name="icon">The app icon, or <see langword="null"/> to show a monogram.</param>
    /// <param name="glowPhase">How far into its breathing cycle this item's glow starts.</param>
    /// <param name="activator">Activates the app when the item is clicked.</param>
    /// <param name="time">The time provider.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public BadgeItemViewModel(
        TaskbarBadge badge,
        ImageSource? icon,
        TimeSpan glowPhase,
        IAppActivator activator,
        TimeProvider time,
        IUiDispatcher dispatcher)
    {
        ArgumentNullException.ThrowIfNull(badge);

        _activator = activator;
        _time = time;
        _dispatcher = dispatcher;
        AppId = badge.AppId;
        AppName = badge.AppName;
        Count = badge.Count;
        Description = badge.Description;
        Icon = icon;
        GlowPhase = glowPhase;
    }

    /// <summary>Gets the app's ID.</summary>
    public string AppId { get; }

    /// <summary>Gets the app's icon, or <see langword="null"/> if it has none.</summary>
    public ImageSource? Icon { get; }

    /// <summary>Gets a value indicating whether the app has an icon.</summary>
    public bool HasIcon => Icon is not null;

    /// <summary>Gets the letter shown when the app has no icon.</summary>
    public string Monogram
    {
        get
        {
            var letter = AppName.FirstOrDefault(char.IsLetterOrDigit);
            return letter == default ? "?" : char.ToUpper(letter, CultureInfo.CurrentCulture).ToString();
        }
    }

    /// <summary>Gets how far into its breathing cycle this item's glow starts.</summary>
    public TimeSpan GlowPhase { get; }

    /// <summary>Gets or sets the app's display name.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Monogram), nameof(Tooltip))]
    public partial string AppName { get; set; }

    /// <summary>Gets or sets the unread count, or <see langword="null"/> for a dot.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CountText), nameof(HasCount))]
    public partial int? Count { get; set; }

    /// <summary>Gets or sets the text the badge was read from.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Tooltip))]
    public partial string Description { get; set; }

    /// <summary>Gets or sets a value indicating whether the item is animating out before removal.</summary>
    [ObservableProperty]
    public partial bool IsLeaving { get; set; }

    /// <summary>Gets or sets a value indicating whether the count bubble is pulsing.</summary>
    [ObservableProperty]
    public partial bool IsPulsing { get; set; }

    /// <summary>Gets a value indicating whether the badge has a number.</summary>
    public bool HasCount => Count is not null;

    /// <summary>Gets the text in the count bubble.</summary>
    public string CountText => Count switch
    {
        null => string.Empty,
        > MaxDisplayedCount => $"{MaxDisplayedCount}+",
        { } count => count.ToString(CultureInfo.CurrentCulture),
    };

    /// <summary>Gets the hover text.</summary>
    public string Tooltip => $"{AppName} — {Description}";

    /// <summary>
    /// Applies a fresh reading of this app's badge.
    /// </summary>
    /// <param name="badge">The new badge.</param>
    /// <returns><see langword="true"/> if anything the user would notice changed (count, or returning from removal).</returns>
    public bool Update(TaskbarBadge badge)
    {
        ArgumentNullException.ThrowIfNull(badge);

        var changed = IsLeaving || badge.Count != Count;
        if (badge.Count > Count)
        {
            Pulse();
        }

        IsLeaving = false;
        AppName = badge.AppName;
        Count = badge.Count;
        Description = badge.Description;
        return changed;
    }

    /// <summary>Starts the exit animation.</summary>
    public void BeginLeave() => IsLeaving = true;

    /// <inheritdoc />
    public void Dispose() => _pulseTimer?.Dispose();

    [RelayCommand]
    private async Task ActivateAsync() => await _activator.ActivateAsync(AppId);

    private void Pulse()
    {
        // Drop to false first so the view's trigger fires again if a pulse is already running.
        IsPulsing = false;
        IsPulsing = true;
        _pulseTimer?.Dispose();
        _pulseTimer = _time.CreateTimer(_ => _dispatcher.Post(() => IsPulsing = false), null, PulseDuration, Timeout.InfiniteTimeSpan);
    }
}
