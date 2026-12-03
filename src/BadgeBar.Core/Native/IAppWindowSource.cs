namespace BadgeBar.Core.Native;

/// <summary>
/// Lists the windows the user can switch to.
/// </summary>
public interface IAppWindowSource
{
    /// <summary>Gets visible, un-owned, un-cloaked top-level windows, front-most first.</summary>
    /// <returns>The windows.</returns>
    IReadOnlyList<AppWindow> GetAppWindows();
}
