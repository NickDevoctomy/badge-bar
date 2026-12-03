namespace BadgeBar.Core.Native;

/// <summary>
/// Brings a window to the front.
/// </summary>
public interface IWindowActivator
{
    /// <summary>Restores the window if it is minimised and makes it the foreground window.</summary>
    /// <param name="window">The window handle.</param>
    /// <returns><see langword="true"/> if Windows made it the foreground window.</returns>
    bool Activate(nint window);
}
