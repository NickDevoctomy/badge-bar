using System.Reflection;
using System.Runtime.InteropServices;

namespace BadgeBar.Hosting;

/// <summary>
/// <see cref="IAppInfo"/> read from an assembly's attributes, which MSBuild fills in from <c>Directory.Build.props</c>.
/// </summary>
public sealed class AssemblyAppInfo : IAppInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AssemblyAppInfo"/> class.
    /// </summary>
    /// <param name="assembly">The app's main assembly.</param>
    public AssemblyAppInfo(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        var name = assembly.GetName();
        ProductName = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? $"{name.Name}";
        Description = assembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description ?? string.Empty;

        // The SDK appends "+<commit>" to the informational version; that is noise in an About box.
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        Version = informational?.Split('+')[0] ?? $"{name.Version}";
    }

    /// <inheritdoc />
    public string ProductName { get; }

    /// <inheritdoc />
    public string Version { get; }

    /// <inheritdoc />
    public string Description { get; }

    /// <inheritdoc />
    public string Runtime => RuntimeInformation.FrameworkDescription;
}
