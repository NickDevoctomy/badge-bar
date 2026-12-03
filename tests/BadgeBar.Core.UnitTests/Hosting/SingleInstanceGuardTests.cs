using BadgeBar.Core.Hosting;

namespace BadgeBar.Core.UnitTests.Hosting;

public sealed class SingleInstanceGuardTests
{
    private readonly string _name = @"Local\BadgeBar.UnitTests." + Guid.NewGuid().ToString("N");

    [Fact]
    public void GivenNoOtherInstance_WhenAcquiringTwice_ThenBothSucceed()
    {
        // Arrange
        using var guard = new SingleInstanceGuard(_name);

        // Act
        var first = guard.TryAcquire();
        var second = guard.TryAcquire();

        // Assert
        Assert.True(first);
        Assert.True(second);
    }

    [Fact]
    public void GivenARunningInstance_WhenASecondAcquires_ThenItIsRefusedUntilTheFirstExits()
    {
        // Arrange
        using var first = new SingleInstanceGuard(_name);
        using var second = new SingleInstanceGuard(_name);
        first.TryAcquire();

        // Act
        var whileRunning = second.TryAcquire();
        first.Dispose();
        var afterExit = second.TryAcquire();

        // Assert
        Assert.False(whileRunning);
        Assert.True(afterExit);
    }

    [Fact]
    public void GivenAGuardThatNeverAcquired_WhenDisposedTwice_ThenNothingFails()
    {
        // Arrange
        var guard = new SingleInstanceGuard(_name);

        // Act
        var exception = Record.Exception(() =>
        {
            guard.Dispose();
            guard.Dispose();
        });

        // Assert
        Assert.Null(exception);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenABlankName_WhenCreated_ThenThrows(string name)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new SingleInstanceGuard(name));
    }
}
