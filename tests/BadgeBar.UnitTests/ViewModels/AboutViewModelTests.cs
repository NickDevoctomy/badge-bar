using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.Hosting;
using BadgeBar.ViewModels;

namespace BadgeBar.UnitTests.ViewModels;

public sealed class AboutViewModelTests
{
    private readonly IAppInfo _info = Substitute.For<IAppInfo>();
    private readonly IShellLauncher _shell = Substitute.For<IShellLauncher>();
    private readonly AppPaths _paths = new(@"C:\data\BadgeBar");

    public AboutViewModelTests()
    {
        _info.ProductName.Returns("Badge Bar");
        _info.Version.Returns("1.2.3");
        _info.Description.Returns("Shows badges.");
        _info.Runtime.Returns(".NET 10.0.14");
    }

    [Fact]
    public void GivenAppInfo_WhenOpened_ThenItIsShown()
    {
        // Act
        var about = CreateDialog();

        // Assert
        Assert.Equal("Badge Bar", about.ProductName);
        Assert.Equal("Version 1.2.3", about.VersionText);
        Assert.Equal("Shows badges.", about.Description);
        Assert.Equal(".NET 10.0.14", about.Runtime);
        Assert.Equal(_paths.DataDirectory, about.DataDirectory);
    }

    [Fact]
    public void GivenTheDialog_WhenOpeningTheDataFolder_ThenItIsOpenedInTheShell()
    {
        // Arrange
        var about = CreateDialog();

        // Act
        about.OpenDataFolderCommand.Execute(null);

        // Assert
        _shell.Received(1).Open(_paths.DataDirectory);
    }

    [Fact]
    public void GivenTheDialog_WhenClosed_ThenCloseIsRequested()
    {
        // Arrange
        var about = CreateDialog();
        var closed = 0;
        about.CloseRequested += (_, _) => closed++;

        // Act
        about.CloseCommand.Execute(null);

        // Assert
        Assert.Equal(1, closed);
    }

    [Fact]
    public void GivenNoSubscribers_WhenClosed_ThenNothingFails()
    {
        // Arrange
        var about = CreateDialog();

        // Act
        var exception = Record.Exception(() => about.CloseCommand.Execute(null));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void GivenNoAppInfo_WhenCreated_ThenThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new AboutViewModel(null!, _paths, _shell));
    }

    private AboutViewModel CreateDialog() => new(_info, _paths, _shell);
}
