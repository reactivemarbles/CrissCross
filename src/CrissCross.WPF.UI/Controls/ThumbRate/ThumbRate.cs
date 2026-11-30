// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Allows to rate positively or negatively by clicking on one of the thumbs.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(ThumbRate), "ThumbRate.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ThumbRate : System.Windows.Controls.Control
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(ThumbRateState),
        typeof(ThumbRate),
        new(ThumbRateState.None, OnStateChanged));

    /// <summary>Event property for <see cref="StateChanged"/>.</summary>
    public static readonly RoutedEvent StateChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(StateChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(ThumbRate));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(ThumbRate),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ThumbRate"/> class.</summary>
    public ThumbRate() =>
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<ThumbRateState>(OnTemplateButtonClick));

    /// <summary>Occurs when <see cref="State"/> is changed.</summary>
    public event EventHandler<RoutedEventArgs> StateChanged
    {
        add => AddHandler(StateChangedEvent, value);
        remove => RemoveHandler(StateChangedEvent, value);
    }

    /// <summary>Gets or sets the value determining the current state of the control.</summary>
    public ThumbRateState State
    {
        get => (ThumbRateState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets command triggered after clicking the button.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The parameter.</param>
    protected virtual void OnTemplateButtonClick(ThumbRateState parameter)
    {
        if (State == parameter)
        {
            State = ThumbRateState.None;
            return;
        }

        State = parameter;
    }

    /// <summary>Raises the routed event when the rating changes.</summary>
    /// <param name="previousState">The rating before the change.</param>
    /// <param name="currentState">The newly selected rating.</param>
    protected virtual void OnStateChanged(ThumbRateState previousState, ThumbRateState currentState) =>
        RaiseEvent(new(StateChangedEvent, this));

    /// <summary>Passes a rating change to the control's override.</summary>
    /// <param name="d">The object that received the change. The callback acts only on thumb rating controls.</param>
    /// <param name="e">The change data with the old and new ratings.</param>
    private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ThumbRate thumbRate)
        {
            return;
        }

        thumbRate.OnStateChanged((ThumbRateState)e.OldValue, (ThumbRateState)e.NewValue);
    }
}
