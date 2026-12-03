using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using BadgeBar.Hosting;

namespace BadgeBar.UnitTests.Hosting;

public sealed class AssemblyAppInfoTests
{
    [Fact]
    public void GivenTheAppAssembly_WhenReadingInfo_ThenItComesFromTheBuildProperties()
    {
        // Arrange
        var fileVersion = typeof(App).Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()!.Version;

        // Act
        var info = new AssemblyAppInfo(typeof(App).Assembly);

        // Assert
        Assert.Equal("Badge Bar", info.ProductName);
        Assert.Matches(@"^\d+\.\d+\.\d+(\.\d+)?$", info.Version);
        Assert.StartsWith(info.Version, fileVersion, StringComparison.Ordinal);
        Assert.StartsWith("A dock-style bar", info.Description, StringComparison.Ordinal);
        Assert.Equal(RuntimeInformation.FrameworkDescription, info.Runtime);
    }

    [Fact]
    public void GivenAnAssemblyWithoutAttributes_WhenReadingInfo_ThenTheNameAndVersionAreUsed()
    {
        // Arrange
        var assembly = AssemblyBuilder.DefineDynamicAssembly(
            new AssemblyName("Bare") { Version = new Version(2, 3, 4) },
            AssemblyBuilderAccess.Run);

        // Act
        var info = new AssemblyAppInfo(assembly);

        // Assert
        Assert.Equal("Bare", info.ProductName);
        Assert.Equal("2.3.4.0", info.Version);
        Assert.Equal(string.Empty, info.Description);
    }

    [Fact]
    public void GivenANamelessAssembly_WhenReadingInfo_ThenTheNameIsEmpty()
    {
        // Arrange
        var assembly = new NamelessAssembly();

        // Act
        var info = new AssemblyAppInfo(assembly);

        // Assert
        Assert.Equal(string.Empty, info.ProductName);
        Assert.Equal(string.Empty, info.Version);
    }

    [Fact]
    public void GivenNoAssembly_WhenCreated_ThenThrows()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new AssemblyAppInfo(null!));
    }

    private sealed class NamelessAssembly : Assembly
    {
        public override AssemblyName GetName(bool copiedName) => new();

        public override object[] GetCustomAttributes(Type attributeType, bool inherit) =>
            (object[])Array.CreateInstance(attributeType, 0);
    }
}
