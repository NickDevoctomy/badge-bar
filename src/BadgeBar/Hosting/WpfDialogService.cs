using System.Diagnostics.CodeAnalysis;
using System.Windows;
using BadgeBar.Views;

namespace BadgeBar.Hosting;

/// <summary>
/// <see cref="IDialogService"/> that shows one modeless window per dialog.
/// </summary>
/// <remarks>
/// A tray app has no main window to own its dialogs, so they are modeless and appear in the taskbar.
/// Asking for a dialog that is already open brings it forward instead of opening a second copy.
/// </remarks>
[ExcludeFromCodeCoverage(Justification = "Creates and shows WPF windows; the dialogs' behaviour is in their view models.")]
public sealed class WpfDialogService : IDialogService
{
    private readonly Func<SettingsWindow> _createSettings;
    private readonly Func<AboutWindow> _createAbout;
    private SettingsWindow? _settings;
    private AboutWindow? _about;

    /// <summary>
    /// Initializes a new instance of the <see cref="WpfDialogService"/> class.
    /// </summary>
    /// <param name="createSettings">Creates a Settings window.</param>
    /// <param name="createAbout">Creates an About window.</param>
    public WpfDialogService(Func<SettingsWindow> createSettings, Func<AboutWindow> createAbout)
    {
        _createSettings = createSettings;
        _createAbout = createAbout;
    }

    /// <inheritdoc />
    public void ShowSettings() => _settings = ShowSingle(_settings, _createSettings, () => _settings = null);

    /// <inheritdoc />
    public void ShowAbout() => _about = ShowSingle(_about, _createAbout, () => _about = null);

    private static T ShowSingle<T>(T? open, Func<T> create, Action closed)
        where T : Window
    {
        if (open is not null)
        {
            if (open.WindowState == WindowState.Minimized)
            {
                open.WindowState = WindowState.Normal;
            }

            open.Activate();
            return open;
        }

        var window = create();
        window.Closed += (_, _) => closed();
        window.Show();
        window.Activate();
        return window;
    }
}
