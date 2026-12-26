// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Allows to rate positively or negatively by clicking on one of the thumbs.</summary>
[TemplatePart(Name = LikeButtonPart, Type = typeof(Button))]
[TemplatePart(Name = DislikeButtonPart, Type = typeof(Button))]
[TemplateVisualState(Name = nameof(ThumbRateState.None), GroupName = "RateStates")]
[TemplateVisualState(Name = nameof(ThumbRateState.Liked), GroupName = "RateStates")]
[TemplateVisualState(Name = nameof(ThumbRateState.Disliked), GroupName = "RateStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ThumbRate : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(ThumbRateState),
        typeof(ThumbRate),
        new(ThumbRateState.None, OnStateChanged));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(ThumbRate),
        new(null));

    /// <summary>The name of the button with the thumb up.</summary>
    private const string LikeButtonPart = "PART_LikeButton";

    /// <summary>The name of the button with the thumb down.</summary>
    private const string DislikeButtonPart = "PART_DislikeButton";

    /// <summary>Initializes a new instance of the <see cref="ThumbRate"/> class.</summary>
    public ThumbRate()
    {
        DefaultStyleKey = typeof(ThumbRate);
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<ThumbRateState>(OnTemplateButtonClick));
    }

    /// <summary>Occurs when <see cref="State"/> is changed.</summary>
    public event EventHandler<RoutedEventArgs>? StateChanged;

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

    /// <summary>Selects the state after a click on a thumb.</summary>
    /// <param name="current">The current state.</param>
    /// <param name="clicked">The state of the clicked thumb.</param>
    /// <returns>The state of the thumb, or no rating when the thumb was already selected.</returns>
    internal static ThumbRateState Toggle(ThumbRateState current, ThumbRateState clicked) =>
        current == clicked ? ThumbRateState.None : clicked;

    /// <summary>Connects the buttons of the template to the command.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        Connect(LikeButtonPart, ThumbRateState.Liked);
        Connect(DislikeButtonPart, ThumbRateState.Disliked);
        UpdateState();
    }

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The parameter.</param>
    protected virtual void OnTemplateButtonClick(ThumbRateState parameter) => State = Toggle(State, parameter);

    /// <summary>Raises the event when the rating changes.</summary>
    /// <param name="previousState">The rating before the change.</param>
    /// <param name="currentState">The newly selected rating.</param>
    protected virtual void OnStateChanged(ThumbRateState previousState, ThumbRateState currentState) =>
        StateChanged?.Invoke(this, new());

    /// <summary>Passes a rating change to the control's override.</summary>
    /// <param name="d">The control whose rating changed.</param>
    /// <param name="e">The change data with the old and new ratings.</param>
    private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var thumbRate = (ThumbRate)d;
        thumbRate.UpdateState();
        thumbRate.OnStateChanged((ThumbRateState)e.OldValue, (ThumbRateState)e.NewValue);
    }

    /// <summary>Gives a button the command and its state.</summary>
    /// <param name="partName">The name of the button.</param>
    /// <param name="state">The state that the button selects.</param>
    private void Connect(string partName, ThumbRateState state)
    {
        if (GetTemplateChild(partName) is not Button button)
        {
            return;
        }

        // The parameter comes first, because the command tests it as soon as it is attached.
        button.CommandParameter = state;
        button.Command = TemplateButtonCommand as ICommand;
    }

    /// <summary>Shows the current rating.</summary>
    private void UpdateState() => _ = VisualStateManager.GoToState(this, State.ToString(), false);
}
