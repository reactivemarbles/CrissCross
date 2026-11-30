// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents TitleBarButton.</summary>
/// <seealso cref="Button" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class TitleBarButton : Button
{
    /// <summary>Property for <see cref="ButtonType"/>.</summary>
    public static readonly DependencyProperty ButtonTypeProperty = DependencyProperty.Register(
        nameof(ButtonType),
        typeof(TitleBarButtonType),
        typeof(TitleBarButton),
        new(TitleBarButtonType.Unknown, ButtonTypePropertyCallback));

    /// <summary>Property for <see cref="ButtonsForeground"/>.</summary>
    public static readonly DependencyProperty ButtonsForegroundProperty = DependencyProperty.Register(
        nameof(ButtonsForeground),
        typeof(Brush),
        typeof(TitleBarButton),
        new FrameworkPropertyMetadata(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits));

    /// <summary>Property for <see cref="MouseOverButtonsForeground"/>.</summary>
    public static readonly DependencyProperty MouseOverButtonsForegroundProperty = DependencyProperty.Register(
        nameof(MouseOverButtonsForeground),
        typeof(Brush),
        typeof(TitleBarButton),
        new FrameworkPropertyMetadata(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits));

    /// <summary>Property for <see cref="RenderButtonsForeground"/>.</summary>
    public static readonly DependencyProperty RenderButtonsForegroundProperty = DependencyProperty.Register(
        nameof(RenderButtonsForeground),
        typeof(Brush),
        typeof(TitleBarButton),
        new FrameworkPropertyMetadata(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits));

    /// <summary>The transparent background used when the pointer is not over the button.</summary>
    private readonly Brush _defaultBackgroundBrush = Brushes.Transparent; // TODO: Should it be transparent?

    /// <summary>The native hit-test code that identifies this button's role.</summary>
    private User32.WM_NCHITTEST _returnValue;

    /// <summary>Tracks whether the button received a native mouse press that has not triggered a click.</summary>
    private bool _isClickedDown;

    /// <summary>Initializes a new instance of the <see cref="TitleBarButton"/> class.</summary>
    public TitleBarButton()
    {
        Loaded += (_, _) => TitleBarButton_Loaded();
        Unloaded += (_, _) => TitleBarButton_Unloaded();
    }

    /// <summary>Gets or sets the type of the button.</summary>
    /// <value>
    /// The type of the button.
    /// </value>
    public TitleBarButtonType ButtonType
    {
        get => (TitleBarButtonType)GetValue(ButtonTypeProperty);
        set => SetValue(ButtonTypeProperty, value);
    }

    /// <summary>Gets or sets the buttons foreground.</summary>
    /// <value>
    /// The buttons foreground.
    /// </value>
    public Brush? ButtonsForeground
    {
        get => (Brush?)GetValue(ButtonsForegroundProperty);
        set => SetValue(ButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets foreground of the navigation buttons while mouse over.</summary>
    public Brush? MouseOverButtonsForeground
    {
        get => (Brush?)GetValue(MouseOverButtonsForegroundProperty);
        set => SetValue(MouseOverButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets the render buttons foreground.</summary>
    /// <value>
    /// The render buttons foreground.
    /// </value>
    public Brush? RenderButtonsForeground
    {
        get => (Brush?)GetValue(RenderButtonsForegroundProperty);
        set => SetValue(RenderButtonsForegroundProperty, value);
    }

    /// <summary>Gets a value indicating whether this instance is hovered.</summary>
    /// <value>
    ///   <c>true</c> if this instance is hovered; otherwise, <c>false</c>.
    /// </value>
    public bool IsHovered { get; private set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Forces button background to change.</summary>
    public void Hover()
    {
        if (IsHovered)
        {
            return;
        }

        Background = MouseOverBackground;
        if (MouseOverButtonsForeground is not null)
        {
            RenderButtonsForeground = MouseOverButtonsForeground;
        }

        IsHovered = true;
    }

    /// <summary>Forces button background to change.</summary>
    public void RemoveHover()
    {
        if (!IsHovered)
        {
            return;
        }

        Background = _defaultBackgroundBrush;
        RenderButtonsForeground = ButtonsForeground;

        IsHovered = false;
        _isClickedDown = false;
    }

    /// <summary>Invokes click on the button.</summary>
    public void InvokeClick()
    {
        if (new ButtonAutomationPeer(this).GetPattern(PatternInterface.Invoke) is IInvokeProvider invokeProvider)
        {
            invokeProvider.Invoke();
        }

        _isClickedDown = false;
    }

    /// <summary>Updates hover and press state for native mouse messages and clicks after a release over the button.</summary>
    /// <param name="msg">The native window message.</param>
    /// <param name="messageParameter">The native message parameter containing mouse coordinates for hit tests.</param>
    /// <param name="returnIntPtr">Receives the button's native hit-test code, or zero for other messages.</param>
    /// <returns><see langword="true"/> if the button handles the message; otherwise, <see langword="false"/>.</returns>
    internal bool ReactToHwndHook(User32.WM msg, IntPtr messageParameter, out IntPtr returnIntPtr)
    {
        returnIntPtr = IntPtr.Zero;

        return msg switch
        {
            User32.WM.NCHITTEST when this.IsMouseOverElement(messageParameter) =>
                HoverAndReturnHitTest(out returnIntPtr),
            User32.WM.NCHITTEST or User32.WM.NCMOUSELEAVE => RemoveHoverAndReturnFalse(),
            User32.WM.NCLBUTTONDOWN when this.IsMouseOverElement(messageParameter) => SetClickedDownAndReturnTrue(),
            User32.WM.NCLBUTTONUP when _isClickedDown && this.IsMouseOverElement(messageParameter) => ClickAndReturnTrue(),
            _ => false,
        };
    }

    /// <summary>Updates the native hit-test code when the button role changes.</summary>
    /// <param name="d">The button whose role changed.</param>
    /// <param name="e">The dependency property change that supplies the new role.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ButtonTypePropertyCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((TitleBarButton)d).UpdateReturnValue((TitleBarButtonType)e.NewValue);

    /// <summary>Applies hover state and returns a hit-test result.</summary>
    /// <param name="returnIntPtr">The native hit-test return pointer.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool HoverAndReturnHitTest(out IntPtr returnIntPtr)
    {
        Hover();
        returnIntPtr = (IntPtr)_returnValue;
        return true;
    }

    /// <summary>Removes hover state and reports the message as unhandled.</summary>
    /// <returns><see langword="false"/>.</returns>
    private bool RemoveHoverAndReturnFalse()
    {
        RemoveHover();
        return false;
    }

    /// <summary>Stores the native mouse-down state.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool SetClickedDownAndReturnTrue()
    {
        _isClickedDown = true;
        return true;
    }

    /// <summary>Invokes the click command.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool ClickAndReturnTrue()
    {
        InvokeClick();
        return true;
    }

    /// <summary>Stops listening for foreground brush changes when the button unloads.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void TitleBarButton_Unloaded() =>
        DependencyPropertyDescriptor
            .FromProperty(ButtonsForegroundProperty, typeof(Brush))
            .RemoveValueChanged(this, OnButtonsForegroundChanged);

    /// <summary>Applies the current foreground brush and starts listening for changes when the button loads.</summary>
    private void TitleBarButton_Loaded()
    {
        RenderButtonsForeground = ButtonsForeground;
        DependencyPropertyDescriptor
            .FromProperty(ButtonsForegroundProperty, typeof(Brush))
            .AddValueChanged(this, OnButtonsForegroundChanged);
    }

    /// <summary>Applies the normal or hover foreground brush when the normal brush changes.</summary>
    /// <param name="sender">The source of the foreground change.</param>
    /// <param name="e">The foreground change event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnButtonsForegroundChanged(object? sender, EventArgs e) =>
        SetCurrentValue(RenderButtonsForegroundProperty, IsHovered ? MouseOverButtonsForeground : ButtonsForeground);

    /// <summary>Maps a title bar button role to its native hit-test code.</summary>
    /// <param name="buttonType">The role to map. Restore and maximize use the same native code.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="buttonType"/> is not a defined button role.</exception>
    private void UpdateReturnValue(TitleBarButtonType buttonType) =>
        _returnValue = buttonType switch
        {
            TitleBarButtonType.Unknown => User32.WM_NCHITTEST.HTNOWHERE,
            TitleBarButtonType.Help => User32.WM_NCHITTEST.HTHELP,
            TitleBarButtonType.Minimize => User32.WM_NCHITTEST.HTMINBUTTON,
            TitleBarButtonType.Close => User32.WM_NCHITTEST.HTCLOSE,
            TitleBarButtonType.Restore or TitleBarButtonType.Maximize => User32.WM_NCHITTEST.HTMAXBUTTON,
            _ => throw new ArgumentOutOfRangeException(nameof(buttonType), buttonType, null),
        };
}
