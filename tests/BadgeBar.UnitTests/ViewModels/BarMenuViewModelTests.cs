using BadgeBar.Hosting;
using BadgeBar.ViewModels;

namespace BadgeBar.UnitTests.ViewModels;

public sealed class BarMenuViewModelTests
{
    private readonly IDialogService _dialogs = Substitute.For<IDialogService>();
    private readonly IAppLifetime _lifetime = Substitute.For<IAppLifetime>();

    [Fact]
    public void GivenTheMenu_WhenSettingsIsChosen_ThenTheSettingsDialogOpens()
    {
        // Arrange
        var menu = CreateMenu();

        // Act
        menu.OpenSettingsCommand.Execute(null);

        // Assert
        _dialogs.Received(1).ShowSettings();
    }

    [Fact]
    public void GivenTheMenu_WhenAboutIsChosen_ThenTheAboutDialogOpens()
    {
        // Arrange
        var menu = CreateMenu();

        // Act
        menu.OpenAboutCommand.Execute(null);

        // Assert
        _dialogs.Received(1).ShowAbout();
    }

    [Fact]
    public void GivenTheMenu_WhenExitIsChosen_ThenTheAppShutsDown()
    {
        // Arrange
        var menu = CreateMenu();

        // Act
        menu.ExitCommand.Execute(null);

        // Assert
        _lifetime.Received(1).Shutdown();
    }

    private BarMenuViewModel CreateMenu() => new(_dialogs, _lifetime);
}
