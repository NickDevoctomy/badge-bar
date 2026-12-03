using System.Runtime.InteropServices;

namespace BadgeBar.Interop;

/// <summary>
/// The shell's image factory for a shell item (icons and thumbnails).
/// </summary>
[ComImport]
[Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellItemImageFactory
{
    /// <summary>Renders the item's image.</summary>
    /// <param name="size">The requested size in pixels.</param>
    /// <param name="flags">SIIGBF flags.</param>
    /// <param name="phbm">Receives a 32-bit HBITMAP the caller must delete.</param>
    /// <returns>An HRESULT.</returns>
    [PreserveSig]
    int GetImage(NativeMethods.Size size, int flags, out nint phbm);
}
