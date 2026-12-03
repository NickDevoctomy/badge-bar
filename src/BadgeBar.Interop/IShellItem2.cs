using System.Runtime.InteropServices;

namespace BadgeBar.Interop;

/// <summary>
/// A shell item with property access (only <see cref="GetString"/> is used; earlier slots keep the v-table layout).
/// </summary>
[ComImport]
[Guid("7e9fb0d3-919f-4307-ab2e-9b1860310c93")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellItem2
{
    /// <summary>IShellItem::BindToHandler (unused).</summary>
    void BindToHandler();

    /// <summary>IShellItem::GetParent (unused).</summary>
    void GetParent();

    /// <summary>IShellItem::GetDisplayName (unused).</summary>
    void GetDisplayName();

    /// <summary>IShellItem::GetAttributes (unused).</summary>
    void GetAttributes();

    /// <summary>IShellItem::Compare (unused).</summary>
    void Compare();

    /// <summary>GetPropertyStore (unused).</summary>
    void GetPropertyStore();

    /// <summary>GetPropertyStoreWithCreateObject (unused).</summary>
    void GetPropertyStoreWithCreateObject();

    /// <summary>GetPropertyStoreForKeys (unused).</summary>
    void GetPropertyStoreForKeys();

    /// <summary>GetPropertyDescriptionList (unused).</summary>
    void GetPropertyDescriptionList();

    /// <summary>Update (unused).</summary>
    void Update();

    /// <summary>GetProperty (unused).</summary>
    void GetProperty();

    /// <summary>GetCLSID (unused).</summary>
    void GetCLSID();

    /// <summary>GetFileTime (unused).</summary>
    void GetFileTime();

    /// <summary>GetInt32 (unused).</summary>
    void GetInt32();

    /// <summary>Reads a string property; the caller frees it with <c>CoTaskMemFree</c>.</summary>
    /// <param name="key">The property key.</param>
    /// <param name="value">Receives the string.</param>
    /// <returns>An HRESULT.</returns>
    [PreserveSig]
    int GetString(ref NativeMethods.PropertyKey key, out nint value);
}
