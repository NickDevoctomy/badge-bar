namespace BadgeBar.Core.Native;

/// <summary>
/// Looks apps up in the shell's Apps folder (the Start menu's app list).
/// </summary>
public interface IAppLocator
{
    /// <summary>Finds the executable an AppUserModelID launches.</summary>
    /// <param name="appUserModelId">The AppUserModelID.</param>
    /// <returns>The executable path, or <see langword="null"/> for packaged apps or unknown IDs.</returns>
    string? GetExecutablePath(string appUserModelId);
}
