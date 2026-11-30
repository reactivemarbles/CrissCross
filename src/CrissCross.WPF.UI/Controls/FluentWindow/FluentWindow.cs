// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Shell;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides a WPF window with Fluent chrome, corner options and Windows backdrop effects.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(FluentWindow), "FluentWindow.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class FluentWindow : System.Windows.Window, ICanShowMessages
{
    /// <summary>Property for <see cref="WindowCornerPreference"/>.</summary>
    public static readonly DependencyProperty WindowCornerPreferenceProperty = DependencyProperty.Register(
        nameof(WindowCornerPreference),
        typeof(WindowCornerPreference),
        typeof(FluentWindow),
        new(WindowCornerPreference.Round, OnCornerPreferenceChanged));

    /// <summary>Property for <see cref="WindowBackdropType"/>.</summary>
    public static readonly DependencyProperty WindowBackdropTypeProperty = DependencyProperty.Register(
        nameof(WindowBackdropType),
        typeof(WindowBackdropType),
        typeof(FluentWindow),
        new(WindowBackdropType.None, OnBackdropTypeChanged));

    /// <summary>Property for <see cref="ExtendsContentIntoTitleBar"/>.</summary>
    public static readonly DependencyProperty ExtendsContentIntoTitleBarProperty = DependencyProperty.Register(
        nameof(ExtendsContentIntoTitleBar),
        typeof(bool),
        typeof(FluentWindow),
        new(false, OnExtendsContentIntoTitleBarChanged));

    /// <summary>The resize border thickness used when resize is enabled.</summary>
    private const double ResizeBorderThickness = 4D;

    /// <summary>The helper that supplies the native window handle after creation.</summary>
    private WindowInteropHelper? _interopHelper;

    /// <summary>Initializes static members of the <see cref="FluentWindow"/> class.</summary>
    static FluentWindow() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(FluentWindow),
            new FrameworkPropertyMetadata(typeof(FluentWindow)));

    /// <summary>Initializes a new instance of the <see cref="FluentWindow"/> class.</summary>
    public FluentWindow() => SetResourceReference(StyleProperty, typeof(FluentWindow));

    /// <summary>Gets or sets the requested native window corner shape. The default requests rounded corners.</summary>
    public WindowCornerPreference WindowCornerPreference
    {
        get => (WindowCornerPreference)GetValue(WindowCornerPreferenceProperty);
        set => SetValue(WindowCornerPreferenceProperty, value);
    }

    /// <summary>Gets or sets the requested Windows backdrop effect. The default is no effect.</summary>
    /// <remarks>A non-default effect needs title-bar extension and operating system support. High contrast uses no backdrop.</remarks>
    public WindowBackdropType WindowBackdropType
    {
        get => (WindowBackdropType)GetValue(WindowBackdropTypeProperty);
        set => SetValue(WindowBackdropTypeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether a backdrop may extend into the title bar.</summary>
    /// <remarks>The default window chrome uses a custom title bar regardless of this setting.</remarks>
    public bool ExtendsContentIntoTitleBar
    {
        get => (bool)GetValue(ExtendsContentIntoTitleBarProperty);
        set => SetValue(ExtendsContentIntoTitleBarProperty, value);
    }

    /// <summary>Gets the window name used to identify the owner of messages.</summary>
    string ICanShowMessages.Owner => Name;

    /// <summary>Gets the helper that exposes this window's native handle.</summary>
    protected WindowInteropHelper InteropHelper => _interopHelper ??= new WindowInteropHelper(this);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Applies the corner shape, custom chrome and backdrop when the native window is created.</summary>
    /// <param name="e">The event data for source initialization.</param>
    protected override void OnSourceInitialized(EventArgs e)
    {
        OnCornerPreferenceChanged(default, WindowCornerPreference);
        OnExtendsContentIntoTitleBarChanged(default, ExtendsContentIntoTitleBar);
        OnBackdropTypeChanged(default, WindowBackdropType);

        base.OnSourceInitialized(e);
    }

    /// <summary>Applies the requested corner preference once the native window exists.</summary>
    /// <param name="oldValue">The prior corner preference. The base method ignores it.</param>
    /// <param name="newValue">The preference to pass to Windows.</param>
    protected virtual void OnCornerPreferenceChanged(WindowCornerPreference oldValue, WindowCornerPreference newValue)
    {
        if (InteropHelper.Handle == IntPtr.Zero)
        {
            return;
        }

        _ = UnsafeNativeMethods.ApplyWindowCornerPreference(InteropHelper.Handle, newValue);
    }

    /// <summary>Applies a supported backdrop to the native window or removes it in high contrast.</summary>
    /// <param name="oldValue">The prior backdrop preference. The base method ignores it.</param>
    /// <param name="newValue">The requested backdrop to apply.</param>
    /// <exception cref="InvalidOperationException">A backdrop is requested for an open window without <see cref="ExtendsContentIntoTitleBar"/> enabled.</exception>
    protected virtual void OnBackdropTypeChanged(WindowBackdropType oldValue, WindowBackdropType newValue)
    {
        if (Appearance.ApplicationThemeManager.GetAppTheme() == Appearance.ApplicationTheme.HighContrast)
        {
            newValue = WindowBackdropType.None;
        }

        if (InteropHelper.Handle == IntPtr.Zero)
        {
            return;
        }

        if (newValue == WindowBackdropType.None)
        {
            _ = WindowBackdrop.RemoveBackdrop(this);
            return;
        }

        if (!ExtendsContentIntoTitleBar)
        {
            throw new InvalidOperationException(
                $"Cannot apply backdrop effect if {nameof(ExtendsContentIntoTitleBar)} is false.");
        }

        if (!WindowBackdrop.IsSupported(newValue) || !WindowBackdrop.RemoveBackground(this))
        {
            return;
        }

        _ = WindowBackdrop.ApplyBackdrop(this, newValue);
        _ = WindowBackdrop.RemoveTitlebarBackground(this);
    }

    /// <summary>Installs the custom window chrome and removes the native title-bar contents.</summary>
    /// <param name="oldValue">The prior extension setting. The base method ignores it.</param>
    /// <param name="newValue">The new extension setting. The base method uses the same chrome for either setting.</param>
    protected virtual void OnExtendsContentIntoTitleBarChanged(bool oldValue, bool newValue)
    {
        WindowStyle = WindowStyle.SingleBorderWindow;

        WindowChrome.SetWindowChrome(
            this,
            new WindowChrome
            {
                CaptionHeight = 0,
                CornerRadius = default,
                GlassFrameThickness = new(-1),
                ResizeBorderThickness =
                    ResizeMode == ResizeMode.NoResize ? default : new Thickness(ResizeBorderThickness),
                UseAeroCaptionButtons = false,
            });

        _ = UnsafeNativeMethods.RemoveWindowTitlebarContents(this);
    }

    /// <summary>Passes a corner preference change to the window's override.</summary>
    /// <param name="d">The window whose corner preference changed.</param>
    /// <param name="e">The old and new corner preferences.</param>
    private static void OnCornerPreferenceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FluentWindow window)
        {
            return;
        }

        if (e.OldValue == e.NewValue)
        {
            return;
        }

        window.OnCornerPreferenceChanged((WindowCornerPreference)e.OldValue, (WindowCornerPreference)e.NewValue);
    }

    /// <summary>Passes a backdrop preference change to the window's override.</summary>
    /// <param name="d">The window whose backdrop preference changed.</param>
    /// <param name="e">The old and new backdrop preferences.</param>
    private static void OnBackdropTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FluentWindow window)
        {
            return;
        }

        if (e.OldValue == e.NewValue)
        {
            return;
        }

        window.OnBackdropTypeChanged((WindowBackdropType)e.OldValue, (WindowBackdropType)e.NewValue);
    }

    /// <summary>Passes a title-bar extension change to the window's override.</summary>
    /// <param name="d">The window whose extension setting changed.</param>
    /// <param name="e">The old and new extension settings.</param>
    private static void OnExtendsContentIntoTitleBarChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FluentWindow window)
        {
            return;
        }

        if (e.OldValue == e.NewValue)
        {
            return;
        }

        window.OnExtendsContentIntoTitleBarChanged((bool)e.OldValue, (bool)e.NewValue);
    }
}
