using System.Windows.Media;

namespace BadgeBar.Icons;

/// <summary>
/// Provides app icons for the bar.
/// </summary>
public interface IAppIconProvider
{
    /// <summary>Gets an app's icon.</summary>
    /// <param name="appId">An AppUserModelID or executable path.</param>
    /// <param name="sizePixels">The wanted size in physical pixels.</param>
    /// <returns>The icon, or <see langword="null"/> if none is available.</returns>
    ImageSource? GetIcon(string appId, int sizePixels);
}
