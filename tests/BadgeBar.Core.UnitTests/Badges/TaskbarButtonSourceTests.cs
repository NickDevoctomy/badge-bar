using BadgeBar.Core.Badges;
using BadgeBar.Core.Native;
using BadgeBar.Core.Settings;
using BadgeBar.UnitTests.TestDoubles;

namespace BadgeBar.Core.UnitTests.Badges;

public sealed class TaskbarButtonSourceTests
{
    private const nint Taskbar = 100;
    private const nint XamlHost = 200;
    private const nint LegacyHost = 300;

    private readonly IWindowInspector _windows = Substitute.For<IWindowInspector>();
    private readonly ITaskbarAutomation _automation = Substitute.For<ITaskbarAutomation>();
    private readonly TestOptionsMonitor<BadgeBarSettings> _settings = new TestSettings().Monitor();

    public TaskbarButtonSourceTests()
    {
        _windows.FindTopLevelWindow("Shell_TrayWnd").Returns(Taskbar);
    }

    [Fact]
    public void GivenNoTaskbar_WhenGettingButtons_ThenTheListIsEmpty()
    {
        // Arrange
        _windows.FindTopLevelWindow("Shell_TrayWnd").Returns(0);

        // Act
        var buttons = CreateSource().GetButtons();

        // Assert
        Assert.Empty(buttons);
        _automation.DidNotReceiveWithAnyArgs().FindButtons(default, default);
    }

    [Fact]
    public void GivenTheWindows11XamlHost_WhenGettingButtons_ThenItsButtonsAreReturned()
    {
        // Arrange
        var button = CreateButton("Signal");
        _windows.FindDescendantWindow(Taskbar, "Windows.UI.Composition.DesktopWindowContentBridge").Returns(XamlHost);
        _automation.FindButtons(XamlHost, "Taskbar.TaskListButtonAutomationPeer").Returns([button]);

        // Act
        var buttons = CreateSource().GetButtons();

        // Assert
        Assert.Equal([button], buttons);
    }

    [Fact]
    public void GivenOnlyTheLegacyTaskList_WhenGettingButtons_ThenItsButtonsAreReturned()
    {
        // Arrange
        var button = CreateButton("Signal");
        _windows.FindDescendantWindow(Taskbar, "MSTaskListWClass").Returns(LegacyHost);
        _automation.FindButtons(LegacyHost, null).Returns([button]);

        // Act
        var buttons = CreateSource().GetButtons();

        // Assert
        Assert.Equal([button], buttons);
    }

    [Fact]
    public void GivenAHostWithNoButtons_WhenGettingButtons_ThenTheNextHostIsTried()
    {
        // Arrange
        var button = CreateButton("Signal");
        _windows.FindDescendantWindow(Taskbar, "Windows.UI.Composition.DesktopWindowContentBridge").Returns(XamlHost);
        _windows.FindDescendantWindow(Taskbar, "MSTaskListWClass").Returns(LegacyHost);
        _automation.FindButtons(XamlHost, Arg.Any<string?>()).Returns([]);
        _automation.FindButtons(LegacyHost, null).Returns([button]);

        // Act
        var buttons = CreateSource().GetButtons();

        // Assert
        Assert.Equal([button], buttons);
    }

    [Fact]
    public void GivenNoHostWindow_WhenGettingButtons_ThenTheListIsEmpty()
    {
        // Arrange
        var source = CreateSource();

        // Act
        var buttons = source.GetButtons();

        // Assert
        Assert.Empty(buttons);
    }

    private static TaskbarButton CreateButton(string name) => new(name, "Appid: " + name, null);

    private TaskbarButtonSource CreateSource() => new(_windows, _automation, _settings);
}
