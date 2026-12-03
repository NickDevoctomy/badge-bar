using System.Windows.Media;
using BadgeBar.Core.Badges;
using BadgeBar.Icons;
using BadgeBar.UnitTests.TestDoubles;
using BadgeBar.ViewModels;
using Microsoft.Extensions.Time.Testing;

namespace BadgeBar.UnitTests.ViewModels;

public sealed class BadgeItemFactoryTests
{
    private readonly IAppIconProvider _icons = Substitute.For<IAppIconProvider>();

    [Fact]
    public void GivenTwoBadges_WhenCreatingItems_ThenIconsAreOversampledAndGlowsStaggered()
    {
        // Arrange
        var icon = new DrawingImage();
        _icons.GetIcon("signal", 64).Returns(icon);
        var factory = new BadgeItemFactory(
            _icons,
            Substitute.For<IAppActivator>(),
            new TestSettings().Monitor(s =>
            {
                s.Appearance.IconSize = 32;
                s.Appearance.BreathingPeriodSeconds = 4;
            }),
            new FakeTimeProvider(),
            new InlineDispatcher());

        // Act
        using var first = factory.Create(new TaskbarBadge("signal", "Signal", 1, "d"));
        using var second = factory.Create(new TaskbarBadge("other", "Other", 1, "d"));

        // Assert
        Assert.Same(icon, first.Icon);
        Assert.Null(second.Icon);
        Assert.Equal(TimeSpan.Zero, first.GlowPhase);
        Assert.Equal(TimeSpan.FromSeconds(4 * 0.6180339887498949), second.GlowPhase);
    }

    [Fact]
    public void GivenNoBadge_WhenCreatingAnItem_ThenThrows()
    {
        // Arrange
        var factory = new BadgeItemFactory(_icons, Substitute.For<IAppActivator>(), new TestSettings().Monitor(), new FakeTimeProvider(), new InlineDispatcher());

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => factory.Create(null!));
    }
}
