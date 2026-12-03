namespace BadgeBar.Core.Badges;

/// <summary>
/// Works out a stable identity for the app behind a taskbar button.
/// </summary>
public interface IAppIdResolver
{
    /// <summary>Resolves an app ID.</summary>
    /// <param name="automationId">The button's automation ID.</param>
    /// <param name="appName">The app name parsed from the button, used when there is no automation ID.</param>
    /// <returns>An AppUserModelID, an executable path, or the app name.</returns>
    string Resolve(string automationId, string appName);
}
