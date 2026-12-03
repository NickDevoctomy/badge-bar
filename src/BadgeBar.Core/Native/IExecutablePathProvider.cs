namespace BadgeBar.Core.Native;

/// <summary>
/// Provides the path of the running executable.
/// </summary>
public interface IExecutablePathProvider
{
    /// <summary>Gets the full path of the running executable.</summary>
    string ExecutablePath { get; }
}
