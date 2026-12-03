using BadgeBar.Core.Badges;
using BadgeBar.Core.Native;
using Microsoft.Extensions.Logging.Abstractions;

namespace BadgeBar.Core.UnitTests.Badges;

public sealed class WindowAppActivatorTests
{
    private const string SignalId = "org.whispersystems.signal-desktop";
    private const string SignalExe = @"C:\Users\me\AppData\Local\Programs\signal-desktop\Signal.exe";

    private readonly IAppWindowSource _windows = Substitute.For<IAppWindowSource>();
    private readonly IAppLocator _locator = Substitute.For<IAppLocator>();
    private readonly IWindowActivator _windowActivator = Substitute.For<IWindowActivator>();
    private readonly IShellLauncher _shell = Substitute.For<IShellLauncher>();

    public WindowAppActivatorTests()
    {
        _windowActivator.Activate(Arg.Any<nint>()).Returns(true);
        _windows.GetAppWindows().Returns([]);
    }

    [Fact]
    public async Task GivenAWindowWithTheAppId_WhenActivating_ThenThatWindowIsFocused()
    {
        // Arrange
        _windows.GetAppWindows().Returns(
        [
            new AppWindow(1, "Other.App", @"C:\other.exe"),
            new AppWindow(2, "MSEDGE", @"C:\edge\msedge.exe"),
        ]);

        // Act
        var activated = await Activate("MSEdge");

        // Assert
        Assert.True(activated);
        _windowActivator.Received(1).Activate(2);
        _shell.DidNotReceiveWithAnyArgs().Open(default!);
    }

    [Fact]
    public async Task GivenAWindowRunningTheAppsExecutable_WhenActivating_ThenThatWindowIsFocused()
    {
        // Arrange
        _locator.GetExecutablePath(SignalId).Returns(SignalExe);
        _windows.GetAppWindows().Returns(
        [
            new AppWindow(1, null, @"C:\other.exe"),
            new AppWindow(2, null, SignalExe.ToUpperInvariant()),
        ]);

        // Act
        var activated = await Activate(SignalId);

        // Assert
        Assert.True(activated);
        _windowActivator.Received(1).Activate(2);
    }

    [Fact]
    public async Task GivenAnExecutablePathAppId_WhenActivating_ThenItIsMatchedAsTheExecutable()
    {
        // Arrange
        _windows.GetAppWindows().Returns([new AppWindow(5, null, SignalExe)]);

        // Act
        var activated = await Activate(SignalExe);

        // Assert
        Assert.True(activated);
        _windowActivator.Received(1).Activate(5);
        _locator.DidNotReceiveWithAnyArgs().GetExecutablePath(default!);
    }

    [Fact]
    public async Task GivenWindowsRefusesTheForeground_WhenActivating_ThenTheAppIsNotRelaunched()
    {
        // Arrange
        _windowActivator.Activate(Arg.Any<nint>()).Returns(false);
        _windows.GetAppWindows().Returns([new AppWindow(2, SignalId, null)]);

        // Act
        var activated = await Activate(SignalId);

        // Assert
        Assert.True(activated);
        _shell.DidNotReceiveWithAnyArgs().Open(default!);
    }

    [Fact]
    public async Task GivenNoMatchingWindow_WhenActivating_ThenTheAppIsLaunchedThroughTheAppsFolder()
    {
        // Arrange
        _locator.GetExecutablePath(SignalId).Returns((string?)null);
        _windows.GetAppWindows().Returns([new AppWindow(1, null, null)]);

        // Act
        var activated = await Activate(SignalId);

        // Assert
        Assert.True(activated);
        _shell.Received(1).Open(@"shell:AppsFolder\" + SignalId);
        _windowActivator.DidNotReceiveWithAnyArgs().Activate(default);
    }

    [Fact]
    public async Task GivenAnExecutablePathAppIdWithNoWindow_WhenActivating_ThenTheExecutableIsLaunched()
    {
        // Act
        var activated = await Activate(SignalExe);

        // Assert
        Assert.True(activated);
        _shell.Received(1).Open(SignalExe);
    }

    [Fact]
    public async Task GivenWindowEnumerationFails_WhenActivating_ThenReturnsFalse()
    {
        // Arrange
        _windows.GetAppWindows().Returns(_ => throw new InvalidOperationException("enumeration failed"));

        // Act
        var activated = await Activate(SignalId);

        // Assert
        Assert.False(activated);
    }

    private Task<bool> Activate(string appId) =>
        new WindowAppActivator(_windows, _locator, _windowActivator, _shell, NullLogger<WindowAppActivator>.Instance)
            .ActivateAsync(appId, TestContext.Current.CancellationToken);
}
