using System.Diagnostics.CodeAnalysis;
using BadgeBar.Core.Native;
using Microsoft.Win32;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IRunKey"/> over <c>HKCU\Software\Microsoft\Windows\CurrentVersion\Run</c>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin registry adapter; behaviour is exercised by running the app.")]
public sealed class RegistryRunKey : IRunKey
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

    /// <inheritdoc />
    public string? GetValue(string name)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        return key?.GetValue(name) as string;
    }

    /// <inheritdoc />
    public void SetValue(string name, string commandLine)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
        key.SetValue(name, commandLine, RegistryValueKind.String);
    }

    /// <inheritdoc />
    public void DeleteValue(string name)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        key?.DeleteValue(name, throwOnMissingValue: false);
    }
}
