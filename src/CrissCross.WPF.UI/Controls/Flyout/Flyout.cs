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

/// <summary>Represents the Flyout type.</summary>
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

    /// <summary>Provides the ElementPopup member.</summary>
    private const string ElementPopup = "PART_Popup";

    /// <summary>Stores the _popup value.</summary>
    private Popup? _popup;

    /// <summary>Event triggered when <see cref="Flyout" /> is opened.</summary>
    public event EventHandler<RoutedEventArgs> Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

    /// <summary>Event triggered when <see cref="Flyout" /> is opened.</summary>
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

    /// <summary>
    /// Gets or sets the orientation of the <see cref="Flyout" /> control when the control opens,
    /// and specifies the behavior of the <see cref="T:System.Windows.Controls.Primitives.Popup" />
    /// control when it overlaps screen boundaries.
    /// </summary>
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

    /// <summary>
    /// Invoked whenever application code or an internal process,
    /// such as a rebuilding layout pass, calls the ApplyTemplate method.
    /// </summary>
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

    /// <summary>Shows this instance.</summary>
    public void Show()
    {
        if (IsOpen)
        {
            return;
        }

        SetCurrentValue(IsOpenProperty, true);
    }

    /// <summary>Hides this instance.</summary>
    public void Hide()
    {
        if (!IsOpen)
        {
            return;
        }

        SetCurrentValue(IsOpenProperty, false);
    }

    /// <summary>Called when [popup opened].</summary>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    protected virtual void OnPopupOpened(EventArgs e) => RaiseEvent(new(OpenedEvent, this));

    /// <summary>Called when [popup closed].</summary>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    protected virtual void OnPopupClosed(EventArgs e)
    {
        Hide();
        RaiseEvent(new(ClosedEvent, this));
    }

    /// <summary>Provides the OnPopupOpened member.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupOpened(object? sender, EventArgs e) => OnPopupOpened(e);

    /// <summary>Provides the OnPopupClosed member.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPopupClosed(object? sender, EventArgs e) => OnPopupClosed(e);
}
