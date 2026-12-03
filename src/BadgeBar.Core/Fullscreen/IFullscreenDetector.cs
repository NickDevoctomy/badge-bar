namespace BadgeBar.Core.Fullscreen;

/// <summary>
/// Detects whether a full-screen app is in front.
/// </summary>
public interface IFullscreenDetector
{
    /// <summary>Checks the current foreground state.</summary>
    /// <returns><see langword="true"/> if a full-screen app, game or presentation is active.</returns>
    bool IsFullscreenActive();
}
