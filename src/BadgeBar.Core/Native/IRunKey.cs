namespace BadgeBar.Core.Native;

/// <summary>
/// The current user's <c>Run</c> registry key, which lists programs started at sign-in.
/// </summary>
public interface IRunKey
{
    /// <summary>Reads a value.</summary>
    /// <param name="name">The value name.</param>
    /// <returns>The command line, or <see langword="null"/> if the value does not exist.</returns>
    string? GetValue(string name);

    /// <summary>Creates or replaces a value.</summary>
    /// <param name="name">The value name.</param>
    /// <param name="commandLine">The command line to run at sign-in.</param>
    void SetValue(string name, string commandLine);

    /// <summary>Deletes a value if it exists.</summary>
    /// <param name="name">The value name.</param>
    void DeleteValue(string name);
}
