namespace BadgeBar.Hosting;

/// <summary>
/// Facts about the running app, for the About dialog.
/// </summary>
public interface IAppInfo
{
    /// <summary>Gets the product name.</summary>
    string ProductName { get; }

    /// <summary>Gets the version, without build metadata.</summary>
    string Version { get; }

    /// <summary>Gets a one-line description of the app.</summary>
    string Description { get; }

    /// <summary>Gets the .NET runtime the app is running on.</summary>
    string Runtime { get; }
}
