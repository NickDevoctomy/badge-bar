namespace BadgeBar.Hosting;

/// <summary>
/// Opens the app's dialogs.
/// </summary>
public interface IDialogService
{
    /// <summary>Shows the Settings dialog, or brings it forward if it is already open.</summary>
    void ShowSettings();

    /// <summary>Shows the About dialog, or brings it forward if it is already open.</summary>
    void ShowAbout();
}
