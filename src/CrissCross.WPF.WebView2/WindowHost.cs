// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Hosts a WPF window as a native child window inside another WPF window.</summary>
/// <typeparam name="TWindow">The type of the window to host.</typeparam>
/// <seealso cref="HwndHost" />
[System.Diagnostics.DebuggerDisplay("WindowHost: {WindowHandle}")]
public class WindowHost<TWindow> : HwndHost
    where TWindow : Window, new()
{
    /// <summary>Selects the window style when updating the native window.</summary>
    private const int GWLSTYLE = -0x10;

    /// <summary>Marks the hosted window as a native child window.</summary>
    private const uint WSCHILD = 0x40000000U;

    /// <summary>Stores the non-owning window handle wrapper.</summary>
    private readonly WindowSafeHandle _windowHandle = new();

    /// <summary>Initializes a new instance of the <see cref="WindowHost{TWindow}" /> class.</summary>
    /// <param name="name">The name to assign to the new hosted window.</param>
    public WindowHost(string name)
        : this(name, null) { }

    /// <summary>Initializes a new instance of the <see cref="WindowHost{TWindow}" /> class.</summary>
    /// <param name="name">The name to assign to the hosted window.</param>
    /// <param name="window">The window to host, or null to create one.</param>
    /// <remarks>Sets up and shows the window without a frame or taskbar button.</remarks>
    public WindowHost(string name, TWindow? window)
    {
        Window = window ??= new();
        Window.Name = name;
        Window.ResizeMode = ResizeMode.NoResize;
        Window.WindowStyle = WindowStyle.None;
        Window.ShowInTaskbar = false;
        Window.AllowsTransparency = true;
        Window.BorderBrush = Brushes.Transparent;
        Window.BorderThickness = new(0);
        Window.Background = Brushes.Transparent;
        Window.Loaded += HideFromAltTab;
        Window.Show();
    }

    /// <summary>Gets a safe, non-owning wrapper around the hosted window handle.</summary>
    /// <value>
    /// The window handle.
    /// </value>
    public SafeHandle WindowHandle => _windowHandle;

    /// <summary>Gets the hosted child window.</summary>
    public TWindow Window { get; }

    /// <summary>Closes the child window and releases the host's handle wrapper.</summary>
    public void Close()
    {
        Window.Close();
        DestroyWindowCore(new(Window, IntPtr.Zero));
        _windowHandle.Dispose();
    }

    /// <summary>Sets the hosted window's native style and parent so it can appear as a child window.</summary>
    /// <param name="hwndParent">The native handle of the parent window.</param>
    /// <returns>The native child window handle, or a default handle if the child handle is invalid.</returns>
    protected override HandleRef BuildWindowCore(HandleRef hwndParent)
    {
        HandleRef href = default;

        if (!_windowHandle.IsInvalid)
        {
            _ = NativeMethods.SetWindowLong(_windowHandle, GWLSTYLE, WSCHILD);
            _ = NativeMethods.SetParent(_windowHandle, hwndParent.Handle);
            href = _windowHandle.CreateHandleRef(this);
        }

        return href;
    }

    /// <summary>Changes the hosted window's native parent if the supplied handle differs from the hosted window's handle.</summary>
    /// <param name="hwnd">The native handle supplied by the caller.</param>
    protected override void DestroyWindowCore(HandleRef hwnd)
    {
        if (_windowHandle.Matches(hwnd.Handle))
        {
            return;
        }

        _ = NativeMethods.SetParent(_windowHandle, hwnd.Handle);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _windowHandle.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Captures the native handle and hides the child window from the Alt+Tab switcher after it loads.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The routed event arguments.</param>
    private void HideFromAltTab(object sender, RoutedEventArgs e)
    {
        Window.Loaded -= HideFromAltTab;
        _windowHandle.Initialize(new WindowInteropHelper(Window).Handle);
        NativeMethods.HideFromAltTab(_windowHandle);
    }

    /// <summary>Provides safe, non-owning access to a WPF-owned window handle.</summary>
    private sealed class WindowSafeHandle : SafeHandle
    {
        /// <summary>Initializes a new instance of the <see cref="WindowSafeHandle" /> class.</summary>
        public WindowSafeHandle()
            : base(IntPtr.Zero, ownsHandle: false)
        {
        }

        /// <inheritdoc />
        public override bool IsInvalid => handle == IntPtr.Zero || handle == new IntPtr(-1);

        /// <summary>Sets the wrapped handle after WPF creates the hosted window.</summary>
        /// <param name="windowHandle">The WPF-owned window handle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Initialize(IntPtr windowHandle) => SetHandle(windowHandle);

        /// <summary>Creates a handle reference for the WPF hosting infrastructure.</summary>
        /// <param name="wrapper">The managed object that owns the returned reference.</param>
        /// <returns>The handle reference used exclusively by WPF.</returns>
        public HandleRef CreateHandleRef(object wrapper) => new(wrapper, handle);

        /// <summary>Determines whether this wrapper contains the specified handle.</summary>
        /// <param name="windowHandle">The handle to compare.</param>
        /// <returns><see langword="true"/> when both handles are equal; otherwise, <see langword="false"/>.</returns>
        public bool Matches(IntPtr windowHandle) => handle == windowHandle;

        /// <inheritdoc />
        protected override bool ReleaseHandle() => true;
    }
}
