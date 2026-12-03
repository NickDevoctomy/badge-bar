namespace BadgeBar.Core.Badges;

/// <summary>
/// Applies the user's allow and deny lists.
/// </summary>
public interface IAppFilter
{
    /// <summary>Determines whether an app's badges should be shown.</summary>
    /// <param name="appId">The app ID.</param>
    /// <param name="appName">The app's display name.</param>
    /// <returns><see langword="true"/> if the app may appear on the bar.</returns>
    bool IsAllowed(string appId, string appName);
}
