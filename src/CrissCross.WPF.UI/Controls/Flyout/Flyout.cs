// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays its content in a popup and raises routed events when the popup opens or closes.</summary>
[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class Flyout : System.Windows.Controls.ContentControl
{
    /// <summary>Property for <see cref="IsOpen"/>.</summary>
    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen),
        typeof(bool),
        typeof(Flyout),
        new(false));

    /// <summary>Property for <see cref="Placement"/>.</summary>
    public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
        nameof(Placement),
        typeof(PlacementMode),
        typeof(Flyout),
        new(PlacementMode.Top));

    /// <summary>Routed event for <see cref="Opened"/>.</summary>
    public static readonly RoutedEvent OpenedEvent = EventManager.RegisterRoutedEvent(
        nameof(Opened),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(Flyout));

    /// <summary>Routed event for <see cref="Closed"/>.</summary>
    public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
        nameof(Closed),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(Flyout));

    /// <summary>The template part name for the popup.</summary>
    private const string ElementPopup = "PART_Popup";

    /// <summary>The popup found in the active template, if any.</summary>
    private Popup? _popup;

    /// <summary>Occurs when the template popup opens.</summary>
    public event EventHandler<RoutedEventArgs> Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

    /// <summary>Occurs after the template popup closes and the flyout resets its open state.</summary>
    public event EventHandler<RoutedEventArgs> Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>Gets or sets a value indicating whether a <see cref="Flyout" /> is visible.</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Gets or sets where the popup opens. The default is above its placement target.</summary>
    /// <remarks>The placement mode also controls how WPF positions the popup at screen boundaries.</remarks>
    [Bindable(true)]
    [Category("Layout")]
    public PlacementMode Placement
    {
        get => (PlacementMode)GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Replaces the open and close subscriptions when WPF applies a new template.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_popup is not null)
        {
            _popup.Opened -= OnPopupOpened;
            _popup.Closed -= OnPopupClosed;
        }

        _popup = GetTemplateChild(ElementPopup) as Popup;

        if (_popup is null)
        {
            return;
        }

        _popup.Opened += OnPopupOpened;
        _popup.Closed += OnPopupClosed;
    }

    /// <summary>Opens the flyout without replacing a binding on its open state.</summary>
    public void Show()
    {
        if (IsOpen)
        {
            return;
        }

        SetCurrentValue(IsOpenProperty, true);
    }

    /// <summary>Closes the flyout without replacing a binding on its open state.</summary>
    public void Hide()
    {
        if (!IsOpen)
        {
            return;
        }

        SetCurrentValue(IsOpenProperty, false);
    }

    /// <summary>Raises the flyout's routed open event.</summary>
    /// <param name="e">The template popup's open event data.</param>
    protected virtual void OnPopupOpened(EventArgs e) => RaiseEvent(new(OpenedEvent, this));

    /// <summary>Resets the open state and raises the flyout's routed close event.</summary>
    /// <param name="e">The template popup's close event data.</param>
    protected virtual void OnPopupClosed(EventArgs e)
    {
        Hide();
        RaiseEvent(new(ClosedEvent, this));
    }

    /// <summary>Forwards the template popup's open event to the flyout.</summary>
    /// <param name="sender">The popup that opened.</param>
    /// <param name="e">The original open event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupOpened(object? sender, EventArgs e) => OnPopupOpened(e);

    /// <summary>Forwards the template popup's close event to the flyout.</summary>
    /// <param name="sender">The popup that closed.</param>
    /// <param name="e">The original close event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupClosed(object? sender, EventArgs e) => OnPopupClosed(e);
}
