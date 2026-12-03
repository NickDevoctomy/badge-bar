using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using BadgeBar.Core.Settings;
using BadgeBar.Core.Threading;
using BadgeBar.ViewModels;
using H.NotifyIcon;
using H.NotifyIcon.Core;
using Microsoft.Extensions.Options;

namespace BadgeBar.Views;

/// <summary>
/// The notification-area icon, shown or hidden according to <see cref="BehaviorSettings.ShowTrayIcon"/>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "WPF/shell view; commands are in BarMenuViewModel.")]
public sealed class TrayIconHost : IDisposable
{
    private static readonly Uri IconUri = new("pack://application:,,,/Assets/badge-bar.ico", UriKind.Absolute);

    private readonly BarMenuViewModel _menu;
    private readonly IOptionsMonitor<BadgeBarSettings> _settings;
    private readonly IUiDispatcher _dispatcher;
    private TaskbarIcon? _icon;
    private IDisposable? _subscription;

    /// <summary>
    /// Initializes a new instance of the <see cref="TrayIconHost"/> class.
    /// </summary>
    /// <param name="menu">The menu's view model.</param>
    /// <param name="settings">The current settings.</param>
    /// <param name="dispatcher">The UI thread dispatcher.</param>
    public TrayIconHost(BarMenuViewModel menu, IOptionsMonitor<BadgeBarSettings> settings, IUiDispatcher dispatcher)
    {
        _menu = menu;
        _settings = settings;
        _dispatcher = dispatcher;
    }

    /// <summary>Creates the icon if enabled, and follows the setting from then on.</summary>
    public void Initialize()
    {
        Apply(_settings.CurrentValue.Behavior.ShowTrayIcon);
        _subscription = _settings.OnChange(s => _dispatcher.Post(() => Apply(s.Behavior.ShowTrayIcon)));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _subscription?.Dispose();
        _icon?.Dispose();
    }

    private void Apply(bool show)
    {
        if (show && _icon is null)
        {
            // The view model goes on the icon, not the menu: TaskbarIcon replaces its ContextMenu's DataContext
            // with its own DataContext (or itself when that is null), which would leave every command unbound.
            // DataContext must be set before ContextMenu for the menu to pick it up.
            _icon = new TaskbarIcon
            {
                DataContext = _menu,
                ContextMenu = (ContextMenu)Application.Current.FindResource("BarMenu"),
                ToolTipText = "Badge Bar",
                IconSource = new BitmapImage(IconUri),
                MenuActivation = PopupActivationMode.LeftOrRightClick,
            };
            _icon.ForceCreate(enablesEfficiencyMode: false);
        }
        else if (!show && _icon is not null)
        {
            _icon.Dispose();
            _icon = null;
        }
    }
}
