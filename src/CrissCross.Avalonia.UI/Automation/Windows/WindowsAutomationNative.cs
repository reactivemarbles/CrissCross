// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>
/// Calls the documented native interface of Windows UI Automation, which is the Windows accessibility system.
/// Each method releases the COM (Component Object Model) references that it takes.
/// </summary>
[SupportedOSPlatform("windows")]
[RequiresDynamicCode("Windows UI Automation uses built-in COM callable wrappers and VARIANT marshaling.")]
[RequiresUnreferencedCode("Built-in COM callable wrappers require public provider interface metadata.")]
internal static class WindowsAutomationNative
{
    /// <summary>The identifier of the native simple provider interface. A provider is an object that describes a control to accessibility tools.</summary>
    private static readonly Guid SimpleProviderId = new("d6dd68d1-86fd-4332-8666-9abedea2d24c");

    /// <summary>Hands a provider to Windows in answer to a window message that asks for accessibility information.</summary>
    /// <param name="hwnd">The handle of the window that received the message.</param>
    /// <param name="wordParameter">The word parameter of the window message.</param>
    /// <param name="longParameter">The long parameter of the window message.</param>
    /// <param name="provider">The provider to return.</param>
    /// <returns>The value that the window procedure must return for the message.</returns>
    /// <exception cref="COMException">The provider interface cannot be obtained.</exception>
    internal static nint ReturnProvider(nint hwnd, nint wordParameter, nint longParameter, IWindowsRawElementProviderSimple provider)
    {
        var pointer = GetProviderPointer(provider);
        try
        {
            return NativeMethods.UiaReturnRawElementProvider(hwnd, wordParameter, longParameter, pointer);
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>Gets the host provider, which is the provider that Windows supplies for a native window.</summary>
    /// <param name="hwnd">The window handle.</param>
    /// <returns>The host provider, or <see langword="null"/> if Windows returns none.</returns>
    /// <exception cref="COMException">Windows reports that the call failed.</exception>
    internal static IWindowsRawElementProviderSimple? HostProvider(nint hwnd)
    {
        Marshal.ThrowExceptionForHR(NativeMethods.UiaHostProviderFromHwnd(hwnd, out var pointer));
        if (pointer == 0)
        {
            return null;
        }

        try
        {
            return (IWindowsRawElementProviderSimple)Marshal.GetObjectForIUnknown(pointer);
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>Tells Windows UI Automation that an accessibility event happened.</summary>
    /// <param name="provider">The provider that the event is about.</param>
    /// <param name="eventId">The Windows UI Automation identifier of the event.</param>
    /// <exception cref="COMException">The provider interface cannot be obtained, or Windows cannot raise the event.</exception>
    internal static void RaiseEvent(IWindowsRawElementProviderSimple provider, int eventId)
    {
        var pointer = GetProviderPointer(provider);
        try
        {
            Marshal.ThrowExceptionForHR(NativeMethods.UiaRaiseAutomationEvent(pointer, eventId));
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>Tells Windows UI Automation that a property changed. The values are passed as VARIANT values, the COM type that can hold many kinds of data.</summary>
    /// <param name="provider">The provider whose property changed.</param>
    /// <param name="propertyId">The Windows UI Automation identifier of the property.</param>
    /// <param name="oldValue">The value before the change. It may be null.</param>
    /// <param name="newValue">The value after the change. It may be null.</param>
    /// <exception cref="COMException">The provider interface cannot be obtained, or Windows cannot raise the event.</exception>
    internal static unsafe void RaisePropertyChanged(IWindowsRawElementProviderSimple provider, int propertyId, object? oldValue, object? newValue)
    {
        var pointer = GetProviderPointer(provider);
        WindowsAutomationVariant previous = default;
        WindowsAutomationVariant current = default;
        try
        {
            Marshal.GetNativeVariantForObject(oldValue, (nint)(&previous));
            Marshal.GetNativeVariantForObject(newValue, (nint)(&current));
            Marshal.ThrowExceptionForHR(NativeMethods.UiaRaiseAutomationPropertyChangedEvent(pointer, propertyId, previous, current));
        }
        finally
        {
            _ = NativeMethods.VariantClear((nint)(&previous));
            _ = NativeMethods.VariantClear((nint)(&current));
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>Tells accessibility tools to read the child elements again because their cached copy is out of date.</summary>
    /// <param name="provider">The provider whose children changed.</param>
    /// <exception cref="COMException">The provider interface cannot be obtained, or Windows cannot raise the event.</exception>
    internal static void RaiseChildrenChanged(IWindowsRawElementProviderSimple provider)
    {
        var pointer = GetProviderPointer(provider);
        try
        {
            Marshal.ThrowExceptionForHR(NativeMethods.UiaRaiseStructureChangedEvent(pointer, WindowsStructureChangeType.ChildrenInvalidated, 0, 0));
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>Gets the special Windows value which means that a text attribute differs across a range of text.</summary>
    /// <returns>The reserved COM object for a mixed attribute value.</returns>
    /// <exception cref="COMException">Windows cannot supply the value.</exception>
    internal static object GetReservedMixedAttributeValue()
    {
        Marshal.ThrowExceptionForHR(NativeMethods.UiaGetReservedMixedAttributeValue(out var pointer));
        return TakeUnknown(pointer);
    }

    /// <summary>Gets the special Windows value which means that a text attribute is not supported.</summary>
    /// <returns>The reserved COM object for an unsupported attribute.</returns>
    /// <exception cref="COMException">Windows cannot supply the value.</exception>
    internal static object GetReservedNotSupportedValue()
    {
        Marshal.ThrowExceptionForHR(NativeMethods.UiaGetReservedNotSupportedValue(out var pointer));
        return TakeUnknown(pointer);
    }

    /// <summary>Gets a pointer to the native simple provider interface of a provider.</summary>
    /// <param name="provider">The provider to query.</param>
    /// <returns>An interface reference that the caller owns and must release.</returns>
    /// <exception cref="COMException">The object does not give the interface.</exception>
    private static nint GetProviderPointer(IWindowsRawElementProviderSimple provider)
    {
        var unknown = Marshal.GetIUnknownForObject(provider);
        try
        {
            var id = SimpleProviderId;
            Marshal.ThrowExceptionForHR(Marshal.QueryInterface(unknown, in id, out var pointer));
            return pointer;
        }
        finally
        {
            _ = Marshal.Release(unknown);
        }
    }

    /// <summary>Wraps a COM reference in a .NET object and releases the original reference.</summary>
    /// <param name="pointer">The COM reference that the caller owns. This method releases it.</param>
    /// <returns>The .NET object that represents the COM object.</returns>
    private static object TakeUnknown(nint pointer)
    {
        try
        {
            return Marshal.GetObjectForIUnknown(pointer);
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }
}
