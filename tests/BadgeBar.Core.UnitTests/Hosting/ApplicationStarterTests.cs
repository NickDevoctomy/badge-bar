using BadgeBar.Core.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace BadgeBar.Core.UnitTests.Hosting;

public sealed class ApplicationStarterTests
{
    [Fact]
    public void GivenStartableServices_WhenStartingAll_ThenEachIsStartedInOrder()
    {
        // Arrange
        var first = Substitute.For<IStartable>();
        var second = Substitute.For<IStartable>();
        var starter = new ApplicationStarter([first, second], NullLogger<ApplicationStarter>.Instance);

        // Act
        starter.StartAll();

        // Assert
        Received.InOrder(() =>
        {
            first.Start();
            second.Start();
        });
    }
}
