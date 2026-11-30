// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Opens a context menu below the button when the user clicks it.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class DropDownButton : Button
{
    /// <summary>Property for <see cref="Flyout"/>.</summary>
    public static readonly DependencyProperty FlyoutProperty = DependencyProperty.Register(
        nameof(Flyout),
        typeof(object),
        typeof(DropDownButton),
        new(null, OnFlyoutChangedCallback));

    /// <summary>Property for <see cref="IsDropDownOpen"/>.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
        nameof(IsDropDownOpen),
        typeof(bool),
        typeof(DropDownButton),
        new(false));

    /// <summary>The context menu opened by the button.</summary>
    private ContextMenu? _contextMenu;

    /// <summary>Gets or sets the flyout associated with this button. The button uses context menus as flyouts.</summary>
    [Bindable(true)]
    public object? Flyout
    {
        get => GetValue(FlyoutProperty);
        set => SetValue(FlyoutProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the drop-down is open.</summary>
    /// <value>The open state reported by the menu. The initial value is <c>false</c>.</value>
    /// <remarks>Assigning this property does not open or close the context menu.</remarks>
    [Bindable(true)]
    [Browsable(false)]
    [Category("Appearance")]
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Tracks the open and closed events of a context menu assigned as the flyout.</summary>
    /// <param name="value">The new flyout. Values other than context menus are ignored.</param>
    protected virtual void OnFlyoutChangedCallback(object value)
    {
        if (value is not ContextMenu contextMenu)
        {
            return;
        }

        _contextMenu = contextMenu;
        _contextMenu.Opened += OnContextMenuOpened;
        _contextMenu.Closed += OnContextMenuClosed;
    }

    /// <summary>Marks the drop-down as closed when the context menu closes.</summary>
    /// <param name="sender">The context menu that closed.</param>
    /// <param name="e">The data for the close event.</param>
    protected virtual void OnContextMenuClosed(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, false);

    /// <summary>Marks the drop-down as open when the context menu opens.</summary>
    /// <param name="sender">The context menu that opened.</param>
    /// <param name="e">The data for the open event.</param>
    protected virtual void OnContextMenuOpened(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, true);

    /// <summary>Provides an extension point for handling the drop-down state. The base method takes no action.</summary>
    /// <param name="currentValue">The open state supplied by the caller.</param>
    protected virtual void OnIsDropDownOpenChanged(bool currentValue) { }

    /// <summary>Runs the normal click action, then opens the menu below the button at no less than the button's width.</summary>
    protected override void OnClick()
    {
        base.OnClick();

        if (_contextMenu is null)
        {
            return;
        }

        _contextMenu.SetCurrentValue(MinWidthProperty, ActualWidth);
        _contextMenu.SetCurrentValue(ContextMenu.PlacementTargetProperty, this);
        _contextMenu.SetCurrentValue(
            ContextMenu.PlacementProperty,
            System.Windows.Controls.Primitives.PlacementMode.Bottom);
        _contextMenu.SetCurrentValue(ContextMenu.IsOpenProperty, true);
    }

    /// <summary>Passes a changed flyout value to the button's menu setup method.</summary>
    /// <param name="d">The button whose flyout changed.</param>
    /// <param name="e">The property change data containing the new flyout.</param>
    private static void OnFlyoutChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not DropDownButton dropDownButton)
        {
            return;
        }

        dropDownButton.OnFlyoutChangedCallback(e.NewValue);
    }
}
