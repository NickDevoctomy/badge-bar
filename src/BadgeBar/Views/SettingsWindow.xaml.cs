using System.Diagnostics.CodeAnalysis;
using System.Windows;
using BadgeBar.ViewModels;

namespace BadgeBar.Views;

/// <summary>
/// The Settings dialog. Its behaviour is in <see cref="SettingsViewModel"/>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "WPF view; behaviour is in SettingsViewModel.")]
public partial class SettingsWindow : Window
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsWindow"/> class.
    /// </summary>
    /// <param name="viewModel">The dialog's view model.</param>
    public SettingsWindow(SettingsViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, _) => Close();
    }
}
