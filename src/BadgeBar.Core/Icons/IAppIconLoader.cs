namespace BadgeBar.Core.Icons;

/// <summary>
/// Loads an app's icon from the Windows shell.
/// </summary>
public interface IAppIconLoader
{
    /// <summary>Loads an icon.</summary>
    /// <param name="appId">An AppUserModelID or executable path.</param>
    /// <param name="sizePixels">The wanted icon size in physical pixels.</param>
    /// <returns>The icon, or <see langword="null"/> if the shell has none for this app.</returns>
    IconBitmap? Load(string appId, int sizePixels);
}
