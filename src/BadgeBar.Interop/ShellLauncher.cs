using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IShellLauncher"/> over <see cref="Process.Start(ProcessStartInfo)"/> with shell execute.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin shell adapter; behaviour is exercised by running the app.")]
public sealed class ShellLauncher : IShellLauncher
{
    /// <inheritdoc />
    public void Open(string path)
    {
        using var process = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }
}
