using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using BadgeBar.Core.Icons;

namespace BadgeBar.Interop;

/// <summary>
/// <see cref="IAppIconLoader"/> over <c>IShellItemImageFactory</c>.
/// </summary>
/// <remarks>
/// Packaged and Start-menu apps are found through <c>shell:AppsFolder\&lt;AppUserModelID&gt;</c>;
/// apps whose taskbar ID is an executable path are loaded from that file.
/// </remarks>
[ExcludeFromCodeCoverage(Justification = "Thin shell/GDI adapter; behaviour is exercised by running the app.")]
public sealed class ShellIconLoader : IAppIconLoader
{
    private const string AppsFolderPrefix = @"shell:AppsFolder\";

    /// <inheritdoc />
    public IconBitmap? Load(string appId, int sizePixels)
    {
        var parsingName = Path.IsPathFullyQualified(appId) ? appId : AppsFolderPrefix + appId;

        IShellItemImageFactory factory;
        try
        {
            NativeMethods.SHCreateItemFromParsingName(parsingName, 0, typeof(IShellItemImageFactory).GUID, out factory);
        }
        catch (Exception ex) when (ex is COMException or FileNotFoundException or ArgumentException)
        {
            return null;
        }

        try
        {
            var size = new NativeMethods.Size { Cx = sizePixels, Cy = sizePixels };
            var hr = factory.GetImage(size, NativeMethods.SiigbfIconOnly | NativeMethods.SiigbfBiggerSizeOk, out var bitmap);
            if (hr < 0 || bitmap == 0)
            {
                return null;
            }

            try
            {
                return ReadPixels(bitmap);
            }
            finally
            {
                NativeMethods.DeleteObject(bitmap);
            }
        }
        finally
        {
            Marshal.ReleaseComObject(factory);
        }
    }

    private static IconBitmap? ReadPixels(nint bitmap)
    {
        if (NativeMethods.GetObject(bitmap, Marshal.SizeOf<NativeMethods.BitmapHeader>(), out var header) == 0)
        {
            return null;
        }

        var width = header.BmWidth;
        var height = Math.Abs(header.BmHeight);
        var info = new NativeMethods.BitmapInfoHeader
        {
            BiSize = (uint)Marshal.SizeOf<NativeMethods.BitmapInfoHeader>(),
            BiWidth = width,
            BiHeight = -height, // Negative height asks for top-down rows.
            BiPlanes = 1,
            BiBitCount = 32,
            BiCompression = NativeMethods.BiRgb,
        };

        var pixels = new byte[width * height * 4];
        var screen = NativeMethods.GetDC(0);
        try
        {
            if (NativeMethods.GetDIBits(screen, bitmap, 0, (uint)height, pixels, ref info, NativeMethods.DibRgbColors) == 0)
            {
                return null;
            }
        }
        finally
        {
            _ = NativeMethods.ReleaseDC(0, screen);
        }

        MakeOpaqueIfAlphaMissing(pixels);
        return new IconBitmap(width, height, pixels);
    }

    // Some legacy icons come back with an all-zero alpha channel, which would render invisible.
    private static void MakeOpaqueIfAlphaMissing(byte[] pixels)
    {
        for (var i = 3; i < pixels.Length; i += 4)
        {
            if (pixels[i] != 0)
            {
                return;
            }
        }

        for (var i = 3; i < pixels.Length; i += 4)
        {
            pixels[i] = 0xFF;
        }
    }
}
