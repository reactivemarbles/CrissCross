// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using FlyoutBase = Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button that opens a flyout below itself.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DropDownButton : Button
{
    /// <summary>Property for <see cref="Flyout"/>.</summary>
    public static new readonly DependencyProperty FlyoutProperty = DependencyProperty.Register(
        nameof(Flyout),
        typeof(FlyoutBase),
        typeof(DropDownButton),
        new(null, static (d, e) => ((DropDownButton)d).OnFlyoutChangedCallback(e.NewValue)));

    /// <summary>Property for <see cref="IsDropDownOpen"/>.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
        nameof(IsDropDownOpen),
        typeof(bool),
        typeof(DropDownButton),
        new(false, static (d, e) => ((DropDownButton)d).HandleIsDropDownOpenChanged((bool)e.NewValue)));

    /// <summary>Opens the flyout.</summary>
    private DropDownFlyout? _dropDown;

    /// <summary>Initializes a new instance of the <see cref="DropDownButton"/> class.</summary>
    public DropDownButton()
    {
        DefaultStyleKey = typeof(DropDownButton);
        Click += (_, _) => OnClick();
    }

    /// <summary>Gets or sets the flyout of this button, such as a <see cref="Microsoft.UI.Xaml.Controls.MenuFlyout"/>.</summary>
    /// <remarks>It hides the flyout of the base class, which would open at its own position.</remarks>
    [Bindable(true)]
    public new FlyoutBase? Flyout
    {
        get => (FlyoutBase?)GetValue(FlyoutProperty);
        set => SetValue(FlyoutProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the drop-down is open.</summary>
    /// <value>The open state of the flyout. Assigning it opens or closes the flyout.</value>
    [Bindable(true)]
    [Browsable(false)]
    [Category("Appearance")]
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>Gets the helper that opens the flyout.</summary>
    private DropDownFlyout DropDown => _dropDown ??= new(this, OnContextMenuOpened, OnContextMenuClosed);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Tracks the open and close events of a new flyout.</summary>
    /// <param name="value">The new flyout. It can be null.</param>
    protected virtual void OnFlyoutChangedCallback(object? value) => DropDown.Attach(value);

    /// <summary>Marks the drop-down as closed when the flyout closes.</summary>
    /// <param name="sender">The flyout that closed.</param>
    /// <param name="e">Not used.</param>
    protected virtual void OnContextMenuClosed(object? sender, object e) => IsDropDownOpen = false;

    /// <summary>Marks the drop-down as open when the flyout opens.</summary>
    /// <param name="sender">The flyout that opened.</param>
    /// <param name="e">Not used.</param>
    protected virtual void OnContextMenuOpened(object? sender, object e) => IsDropDownOpen = true;

    /// <summary>Lets subclasses respond to an open-state change. The base method takes no action.</summary>
    /// <param name="currentValue">The new open state.</param>
    protected virtual void OnIsDropDownOpenChanged(bool currentValue) { }

    /// <summary>Opens the flyout below the button after the normal click action.</summary>
    protected virtual void OnClick() => DropDown.SetIsOpen(true);

    /// <summary>Opens or closes the flyout to match the new state.</summary>
    /// <param name="isOpen">The new open state.</param>
    private void HandleIsDropDownOpenChanged(bool isOpen)
    {
        DropDown.SetIsOpen(isOpen);
        OnIsDropDownOpenChanged(isOpen);
    }
}
