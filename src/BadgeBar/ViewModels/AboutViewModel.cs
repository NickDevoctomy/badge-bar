using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.Hosting;
using CommunityToolkit.Mvvm.Input;

namespace BadgeBar.ViewModels;

/// <summary>
/// The About dialog.
/// </summary>
public sealed partial class AboutViewModel
{
    private readonly IAppPaths _paths;
    private readonly IShellLauncher _shell;

    /// <summary>
    /// Initializes a new instance of the <see cref="AboutViewModel"/> class.
    /// </summary>
    /// <param name="info">Facts about the running app.</param>
    /// <param name="paths">Where settings and logs live.</param>
    /// <param name="shell">Opens the data folder.</param>
    public AboutViewModel(IAppInfo info, IAppPaths paths, IShellLauncher shell)
    {
        ArgumentNullException.ThrowIfNull(info);

        _paths = paths;
        _shell = shell;
        ProductName = info.ProductName;
        VersionText = $"Version {info.Version}";
        Description = info.Description;
        Runtime = info.Runtime;
    }

    /// <summary>Raised when the dialog should close.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Gets the product name.</summary>
    public string ProductName { get; }

    /// <summary>Gets the version line.</summary>
    public string VersionText { get; }

    /// <summary>Gets a one-line description of the app.</summary>
    public string Description { get; }

    /// <summary>Gets the .NET runtime the app is running on.</summary>
    public string Runtime { get; }

    /// <summary>Gets the folder holding the settings file and logs.</summary>
    public string DataDirectory => _paths.DataDirectory;

    [RelayCommand]
    private void OpenDataFolder() => _shell.Open(_paths.DataDirectory);

    [RelayCommand]
    private void Close() => CloseRequested?.Invoke(this, EventArgs.Empty);
}
