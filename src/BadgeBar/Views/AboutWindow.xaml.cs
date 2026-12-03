using System.Diagnostics.CodeAnalysis;
using System.Windows;
using BadgeBar.ViewModels;

namespace BadgeBar.Views;

/// <summary>
/// The About dialog. Its behaviour is in <see cref="AboutViewModel"/>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "WPF view; behaviour is in AboutViewModel.")]
public partial class AboutWindow : Window
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AboutWindow"/> class.
    /// </summary>
    /// <param name="viewModel">The dialog's view model.</param>
    public AboutWindow(AboutViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, _) => Close();
    }
}
