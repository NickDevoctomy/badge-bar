using System.Windows.Media;
using BadgeBar.Core.Icons;
using BadgeBar.Icons;
using Microsoft.Extensions.Logging.Abstractions;

namespace BadgeBar.UnitTests.Icons;

public sealed class CachingAppIconProviderTests
{
    private readonly IAppIconLoader _loader = Substitute.For<IAppIconLoader>();
    private readonly IIconImageFactory _images = Substitute.For<IIconImageFactory>();
    private readonly ImageSource _image = new DrawingImage();

    [Fact]
    public void GivenAnAppWithAnIcon_WhenGettingItTwice_ThenItIsLoadedOnce()
    {
        // Arrange
        var bitmap = new IconBitmap(1, 1, new byte[4]);
        _loader.Load("signal", 64).Returns(bitmap);
        _images.Create(bitmap).Returns(_image);
        var provider = CreateProvider();

        // Act
        var first = provider.GetIcon("signal", 64);
        var second = provider.GetIcon("SIGNAL", 64);

        // Assert
        Assert.Same(_image, first);
        Assert.Same(_image, second);
        _loader.Received(1).Load(Arg.Any<string>(), 64);
    }

    [Fact]
    public void GivenAnAppWithoutAnIcon_WhenGettingItTwice_ThenTheMissIsRemembered()
    {
        // Arrange
        _loader.Load("legacy", 64).Returns((IconBitmap?)null);
        var provider = CreateProvider();

        // Act
        var first = provider.GetIcon("legacy", 64);
        var second = provider.GetIcon("legacy", 64);

        // Assert
        Assert.Null(first);
        Assert.Null(second);
        _loader.Received(1).Load("legacy", 64);
    }

    [Fact]
    public void GivenTheLoaderFails_WhenGettingAnIcon_ThenNullIsReturned()
    {
        // Arrange
        _loader.Load("broken", 64).Returns(_ => throw new InvalidOperationException("shell error"));
        var provider = CreateProvider();

        // Act
        var icon = provider.GetIcon("broken", 64);

        // Assert
        Assert.Null(icon);
    }

    private CachingAppIconProvider CreateProvider() => new(_loader, _images, NullLogger<CachingAppIconProvider>.Instance);
}
