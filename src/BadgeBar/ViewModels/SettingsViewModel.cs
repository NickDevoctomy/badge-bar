using System.IO;
using System.Text.Json.Nodes;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;

namespace BadgeBar.ViewModels;

/// <summary>
/// The Settings dialog. Saving writes the changed values into <c>settings.json</c>; the running bar picks them up
/// through its normal settings reload.
/// </summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsWriter _writer;
    private readonly IShellLauncher _shell;
    private readonly IAppPaths _paths;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsViewModel"/> class.
    /// </summary>
    /// <param name="settings">The current settings, used for the initial values.</param>
    /// <param name="writer">Writes changed values to the settings file.</param>
    /// <param name="shell">Opens the settings file.</param>
    /// <param name="paths">Where the settings file lives.</param>
    public SettingsViewModel(IOptionsMonitor<BadgeBarSettings> settings, ISettingsWriter writer, IShellLauncher shell, IAppPaths paths)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _writer = writer;
        _shell = shell;
        _paths = paths;

        var current = settings.CurrentValue;
        SelectedPosition = current.Appearance.BarPosition;
        HideWhenTaskbarShown = current.Behavior.HideWhenTaskbarShown;
        StartWithWindows = current.Behavior.LaunchAtLogin;
    }

    /// <summary>Raised when the dialog should close, after saving or cancelling.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Gets the choices for where the bar sits.</summary>
    public IReadOnlyList<BarPositionOption> PositionOptions { get; } =
    [
        new(BarPosition.SameAsTaskbar, "Same side as the taskbar"),
        new(BarPosition.Bottom, "Bottom"),
        new(BarPosition.Top, "Top"),
        new(BarPosition.Left, "Left"),
        new(BarPosition.Right, "Right"),
    ];

    /// <summary>Gets the full path of the settings file.</summary>
    public string SettingsFilePath => _paths.SettingsFile;

    /// <summary>Gets or sets which side of the screen the bar sits on.</summary>
    [ObservableProperty]
    public partial BarPosition SelectedPosition { get; set; }

    /// <summary>Gets or sets a value indicating whether the bar hides while the taskbar is shown.</summary>
    [ObservableProperty]
    public partial bool HideWhenTaskbarShown { get; set; }

    /// <summary>Gets or sets a value indicating whether Badge Bar starts when you sign in to Windows.</summary>
    [ObservableProperty]
    public partial bool StartWithWindows { get; set; }

    /// <summary>Gets or sets the reason the last save failed, or <see langword="null"/>.</summary>
    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    [RelayCommand]
    private void Save()
    {
        try
        {
            _writer.Write(
            [
                new SettingValue(nameof(BadgeBarSettings.Appearance), nameof(AppearanceSettings.BarPosition), JsonValue.Create(SelectedPosition.ToString())),
                new SettingValue(nameof(BadgeBarSettings.Behavior), nameof(BehaviorSettings.HideWhenTaskbarShown), JsonValue.Create(HideWhenTaskbarShown)),
                new SettingValue(nameof(BadgeBarSettings.Behavior), nameof(BehaviorSettings.LaunchAtLogin), JsonValue.Create(StartWithWindows)),
            ]);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            ErrorMessage = $"Couldn't save the settings: {ex.Message}";
            return;
        }

        ErrorMessage = null;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void OpenSettingsFile() => _shell.Open(_paths.SettingsFile);
}
