using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IAppLocator"/> that reads <c>System.Link.TargetParsingPath</c> from <c>shell:AppsFolder\&lt;id&gt;</c>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin shell adapter; behaviour is exercised by running the app.")]
public sealed class ShellAppLocator : IAppLocator
{
    private const string AppsFolderPrefix = @"shell:AppsFolder\";

    // System.Link.TargetParsingPath
    private static readonly NativeMethods.PropertyKey TargetParsingPathKey = new()
    {
        FormatId = new Guid("B9B4B3FC-2B51-4A42-B5D8-324146AFCF25"),
        PropertyId = 2,
    };

    /// <inheritdoc />
    public string? GetExecutablePath(string appUserModelId)
    {
        IShellItem2 item;
        try
        {
            NativeMethods.SHCreateShellItem2FromParsingName(AppsFolderPrefix + appUserModelId, 0, typeof(IShellItem2).GUID, out item);
        }
        catch (Exception ex) when (ex is COMException or FileNotFoundException or ArgumentException)
        {
            return null;
        }

        try
        {
            var key = TargetParsingPathKey;
            if (item.GetString(ref key, out var value) != 0)
            {
                return null;
            }

            try
            {
                var path = Marshal.PtrToStringUni(value);
                return path is not null && Path.IsPathFullyQualified(path) ? path : null;
            }
            finally
            {
                Marshal.FreeCoTaskMem(value);
            }
        }
        finally
        {
            Marshal.ReleaseComObject(item);
        }
    }
}
