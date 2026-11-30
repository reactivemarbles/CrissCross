// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a button with two parts that can be invoked separately. One part behaves like a standard button
/// and the other part invokes a flyout.</summary>
[TemplatePart(Name = TemplateElementToggleButton, Type = typeof(ToggleButton))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class SplitButton : Button, IDisposable
{
    /// <summary>Property for <see cref="Flyout"/>.</summary>
    public static readonly DependencyProperty FlyoutProperty = DependencyProperty.Register(
        nameof(Flyout),
        typeof(object),
        typeof(SplitButton),
        new(null, OnFlyoutChangedCallback));

    /// <summary>Property for <see cref="IsDropDownOpen"/>.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
        nameof(IsDropDownOpen),
        typeof(bool),
        typeof(SplitButton),
        new(false, OnIsDropDownOpenChanged));

    /// <summary>Template element represented by the <c>ToggleButton</c> name.</summary>
    private const string TemplateElementToggleButton = "ToggleButton";

    /// <summary>The context menu opened by the drop-down part.</summary>
    private ContextMenu? _contextMenu;

    /// <summary>Prevents repeated disposal from detaching the same handler twice.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="SplitButton"/> class.</summary>
    public SplitButton() => Unloaded += OnUnloaded;

    /// <summary>Gets or sets the flyout. The drop-down part uses a context menu.</summary>
    [Bindable(true)]
    public object? Flyout
    {
        get => GetValue(FlyoutProperty);
        set => SetValue(FlyoutProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the drop-down is open.</summary>
    /// <value>The state reported by the menu. The initial value is <c>false</c>.</value>
    /// <remarks>The base control does not open or close the menu when this property is assigned.</remarks>
    [Bindable(true)]
    [Browsable(false)]
    [Category("Appearance")]
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>Gets or sets the control responsible for toggling the drop-down button.</summary>
    protected ToggleButton SplitButtonToggleButton { get; set; } = null!;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Attaches the open-menu action to the toggle button in the template.</summary>
    /// <exception cref="InvalidOperationException">The template does not contain the required toggle button.</exception>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (GetTemplateChild(TemplateElementToggleButton) is ToggleButton toggleButton)
        {
            SplitButtonToggleButton = toggleButton;

            SplitButtonToggleButton.Click -= OnSplitButtonToggleButtonOnClick;
            SplitButtonToggleButton.Click += OnSplitButtonToggleButtonOnClick;
        }
        else
        {
            throw new InvalidOperationException(
                $"Element {nameof(TemplateElementToggleButton)} of type {typeof(ToggleButton)} "
                    + $"not found in {typeof(SplitButton)}");
        }
    }

    /// <summary>Detaches the unload handler.</summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Marks the drop-down as closed when the menu closes.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnContextMenuClosed(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, false);

    /// <summary>Marks the drop-down as open when the menu opens.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnContextMenuOpened(object sender, RoutedEventArgs e) =>
        SetCurrentValue(IsDropDownOpenProperty, true);

    /// <summary>Lets subclasses respond to an open-state change. The base method takes no action.</summary>
    /// <param name="currentValue">The new open state.</param>
    protected virtual void OnIsDropDownOpenChanged(bool currentValue) { }

    /// <summary>Detaches the click handler from the template toggle button.</summary>
    protected virtual void ReleaseTemplateResources() =>
        SplitButtonToggleButton.Click -= OnSplitButtonToggleButtonOnClick;

    /// <summary>Marks the button disposed and can detach its unload handler.</summary>
    /// <param name="disposing"><c>true</c> to detach the managed handler; otherwise, <c>false</c>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (disposing)
        {
            Unloaded -= OnUnloaded;
        }

        // TODO: free unmanaged resources (unmanaged objects) and override finalizer
        // TODO: set large fields to null
    }

    /// <summary>Records a context menu and listens for its open and close events.</summary>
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

    /// <summary>Passes the new open state to the control's override.</summary>
    /// <param name="d">The split button whose open state changed.</param>
    /// <param name="e">The property change data containing the new state.</param>
    private static void OnIsDropDownOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not SplitButton dropDownButton)
        {
            return;
        }

        dropDownButton.OnIsDropDownOpenChanged(e.NewValue is bool value && value);
    }

    /// <summary>Passes the new flyout to the control's menu setup method.</summary>
    /// <param name="d">The split button whose flyout changed.</param>
    /// <param name="e">The property change data containing the new flyout.</param>
    private static void OnFlyoutChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not SplitButton dropDownButton)
        {
            return;
        }

        dropDownButton.OnFlyoutChangedCallback(e.NewValue);
    }

    /// <summary>Opens the context menu below the control at no less than the control's width.</summary>
    /// <param name="sender">The template toggle button that opened the menu.</param>
    /// <param name="e">The routed click event data.</param>
    private void OnSplitButtonToggleButtonOnClick(object sender, RoutedEventArgs e)
    {
        if (sender is not ToggleButton || _contextMenu is null)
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

    /// <summary>Releases the template click handler when the control unloads.</summary>
    /// <param name="sender">The split button that unloaded.</param>
    /// <param name="e">The routed unload event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded(object sender, RoutedEventArgs e) => ReleaseTemplateResources();
}
