using System.Runtime.InteropServices;

namespace BadgeBar.Interop;

/// <summary>
/// A shell property store (only <see cref="GetValue"/> is used).
/// </summary>
[ComImport]
[Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPropertyStore
{
    /// <summary>Gets the number of properties.</summary>
    /// <param name="count">Receives the count.</param>
    void GetCount(out uint count);

    /// <summary>Gets a property key by index.</summary>
    /// <param name="index">The index.</param>
    /// <param name="key">Receives the key.</param>
    void GetAt(uint index, out NativeMethods.PropertyKey key);

    /// <summary>Reads a property value; the caller must clear it.</summary>
    /// <param name="key">The property key.</param>
    /// <param name="value">Receives the value.</param>
    /// <returns>An HRESULT.</returns>
    [PreserveSig]
    int GetValue(ref NativeMethods.PropertyKey key, out NativeMethods.PropVariant value);
}
