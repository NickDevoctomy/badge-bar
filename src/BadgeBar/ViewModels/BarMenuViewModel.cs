using BadgeBar.Hosting;
using CommunityToolkit.Mvvm.Input;

namespace BadgeBar.ViewModels;

/// <summary>
/// The commands on the notification-area icon's menu and the bar's right-click menu.
/// </summary>
public sealed partial class BarMenuViewModel
{
    private readonly IDialogService _dialogs;
    private readonly IAppLifetime _lifetime;

    /// <summary>
    /// Initializes a new instance of the <see cref="BarMenuViewModel"/> class.
    /// </summary>
    /// <param name="dialogs">Opens the Settings and About dialogs.</param>
    /// <param name="lifetime">The application lifetime.</param>
    public BarMenuViewModel(IDialogService dialogs, IAppLifetime lifetime)
    {
        _dialogs = dialogs;
        _lifetime = lifetime;
    }

    [RelayCommand]
    private void OpenSettings() => _dialogs.ShowSettings();

    [RelayCommand]
    private void OpenAbout() => _dialogs.ShowAbout();

    [RelayCommand]
    private void Exit() => _lifetime.Shutdown();
}
