using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using BadgeBar.Core.Native;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IAppWindowSource"/> over <c>EnumWindows</c>, reading each window's AppUserModelID and executable.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Thin Win32/shell adapter; behaviour is exercised by running the app.")]
public sealed class Win32AppWindowSource : IAppWindowSource
{
    private const int MaxPath = 32768;
    private const int MaxAppUserModelId = 130;

    // System.AppUserModel.ID
    private static readonly NativeMethods.PropertyKey AppUserModelIdKey = new()
    {
        FormatId = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"),
        PropertyId = 5,
    };

    /// <inheritdoc />
    public IReadOnlyList<AppWindow> GetAppWindows()
    {
        var windows = new List<AppWindow>();
        NativeMethods.EnumWindows(
            (window, _) =>
            {
                if (IsSwitchable(window) && NativeMethods.GetWindowThreadProcessId(window, out var processId) != 0)
                {
                    var (packageId, executable) = ReadProcess(processId);
                    windows.Add(new AppWindow(window, ReadWindowAppId(window) ?? packageId, executable));
                }

                return true;
            },
            0);
        return windows;
    }

    private static bool IsSwitchable(nint window)
    {
        if (!NativeMethods.IsWindowVisible(window)
            || NativeMethods.GetWindow(window, NativeMethods.GwOwner) != 0
            || NativeMethods.GetWindowTextLength(window) == 0)
        {
            return false;
        }

        var exStyle = (long)NativeMethods.GetWindowLongPtr(window, NativeMethods.GwlExStyle);
        if ((exStyle & NativeMethods.WsExToolWindow) != 0)
        {
            return false;
        }

        return NativeMethods.DwmGetWindowAttribute(window, NativeMethods.DwmwaCloaked, out var cloaked, sizeof(int)) != 0 || cloaked == 0;
    }

    private static string? ReadWindowAppId(nint window)
    {
        if (NativeMethods.SHGetPropertyStoreForWindow(window, typeof(IPropertyStore).GUID, out var store) != 0)
        {
            return null;
        }

        try
        {
            var key = AppUserModelIdKey;
            if (store.GetValue(ref key, out var value) != 0)
            {
                return null;
            }

            try
            {
                return value.VarType == NativeMethods.VtLpwstr ? Marshal.PtrToStringUni(value.Pointer) : null;
            }
            finally
            {
                _ = NativeMethods.PropVariantClear(ref value);
            }
        }
        finally
        {
            Marshal.ReleaseComObject(store);
        }
    }

    private static (string? PackageAppId, string? Executable) ReadProcess(uint processId)
    {
        var process = NativeMethods.OpenProcess(NativeMethods.ProcessQueryLimitedInformation, false, processId);
        if (process == 0)
        {
            return (null, null);
        }

        try
        {
            var idBuffer = new char[MaxAppUserModelId];
            var idLength = (uint)idBuffer.Length;
            var packageId = NativeMethods.GetApplicationUserModelId(process, ref idLength, idBuffer) == 0
                ? new string(idBuffer, 0, (int)idLength - 1)
                : null;

            var pathBuffer = new char[MaxPath];
            var pathLength = (uint)pathBuffer.Length;
            var executable = NativeMethods.QueryFullProcessImageName(process, 0, pathBuffer, ref pathLength)
                ? new string(pathBuffer, 0, (int)pathLength)
                : null;

            return (packageId, executable);
        }
        finally
        {
            NativeMethods.CloseHandle(process);
        }
    }
}
