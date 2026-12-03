namespace BadgeBar.Core.Badges;

/// <summary>
/// Brings an app to the front.
/// </summary>
public interface IAppActivator
{
    /// <summary>Activates an app by clicking its taskbar button.</summary>
    /// <param name="appId">The app ID.</param>
    /// <param name="cancellationToken">A token that cancels the request before it starts.</param>
    /// <returns><see langword="true"/> if the button was found and clicked.</returns>
    Task<bool> ActivateAsync(string appId, CancellationToken cancellationToken = default);
}
