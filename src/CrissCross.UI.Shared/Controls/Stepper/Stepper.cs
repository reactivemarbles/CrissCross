// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !CRISSCROSS_WINUI
using System.Windows.Controls;
#endif
using System.Windows.Input;
#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a workflow stepper or wizard-progress surface.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#if CRISSCROSS_WINUI
public partial class Stepper : ItemsControl, IItemCommandSource
#else
public class Stepper : ItemsControl
#endif
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(StepperState),
        typeof(Stepper),
        new(null, OnStateChanged));

    /// <summary>Property for <see cref="CurrentKey"/>.</summary>
    public static readonly DependencyProperty CurrentKeyProperty = DependencyProperty.Register(
        nameof(CurrentKey),
        typeof(string),
        typeof(Stepper),
        CreateCurrentKeyMetadata());

    /// <summary>Property for <see cref="StepRequestedCommand"/>.</summary>
    public static readonly DependencyProperty StepRequestedCommandProperty = DependencyProperty.Register(
        nameof(StepRequestedCommand),
        typeof(ICommand),
        typeof(Stepper),
        new(null));

    /// <summary>Property for <see cref="FinishCommand"/>.</summary>
    public static readonly DependencyProperty FinishCommandProperty = DependencyProperty.Register(
        nameof(FinishCommand),
        typeof(ICommand),
        typeof(Stepper),
        new(null));

    /// <summary>Property for <see cref="CancelCommand"/>.</summary>
    public static readonly DependencyProperty CancelCommandProperty = DependencyProperty.Register(
        nameof(CancelCommand),
        typeof(ICommand),
        typeof(Stepper),
        new(null));

    /// <summary>The command behind <see cref="PreviousStepCommand"/>.</summary>
    private readonly StateCommand _previousStepCommand;

    /// <summary>The command behind <see cref="NextStepCommand"/>.</summary>
    private readonly StateCommand _nextStepCommand;

    /// <summary>Initializes a new instance of the <see cref="Stepper"/> class.</summary>
    public Stepper()
    {
#if CRISSCROSS_WINUI
        DefaultStyleKey = typeof(Stepper);
#endif
        _previousStepCommand = new(() => RequestNeighbor(-1), () => State is { CanGoPrevious: true });
        _nextStepCommand = new(() => RequestNeighbor(1), () => State is { CanGoNext: true });
        JumpToStepCommand = new StepParameterCommand(RequestStep);
    }

    /// <summary>Gets or sets the shared stepper state projected by the control.</summary>
    public StepperState? State
    {
        get => (StepperState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the currently requested step key.</summary>
    public string? CurrentKey
    {
        get => (string?)GetValue(CurrentKeyProperty);
        set => SetValue(CurrentKeyProperty, value);
    }

    /// <summary>Gets or sets the command invoked when the control requests a step transition.</summary>
    public ICommand? StepRequestedCommand
    {
        get => (ICommand?)GetValue(StepRequestedCommandProperty);
        set => SetValue(StepRequestedCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to finish the workflow.</summary>
    public ICommand? FinishCommand
    {
        get => (ICommand?)GetValue(FinishCommandProperty);
        set => SetValue(FinishCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to cancel the workflow.</summary>
    public ICommand? CancelCommand
    {
        get => (ICommand?)GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    /// <summary>Gets the command that requests the previous step.</summary>
    public ICommand PreviousStepCommand => _previousStepCommand;

    /// <summary>Gets the command that requests the next step.</summary>
    public ICommand NextStepCommand => _nextStepCommand;

    /// <summary>Gets the command that requests a specific step key or descriptor.</summary>
    public ICommand JumpToStepCommand { get; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

#if CRISSCROSS_WINUI
    /// <inheritdoc />
    bool IItemCommandSource.HasItemCommand(string name) => name == nameof(JumpToStepCommand);

#endif
    /// <summary>Requests navigation to the specified step key.</summary>
    /// <param name="stepKey">The stable step key.</param>
    public void RequestStep(string? stepKey)
    {
        var normalizedKey = (stepKey ?? string.Empty).Trim();
        if (normalizedKey.Length == 0)
        {
            return;
        }

        var step = State?.GetStep(normalizedKey);
        if (step?.IsAvailable != true)
        {
            return;
        }

        var key = step.Key;
#if CRISSCROSS_WINUI
        SetValue(CurrentKeyProperty, key);
#else
        SetCurrentValue(CurrentKeyProperty, key);
#endif

        if (step.EnterCommand?.CanExecute(step) == true)
        {
            step.EnterCommand.Execute(step);
        }

        if (StepRequestedCommand?.CanExecute(key) != true)
        {
            return;
        }

        StepRequestedCommand.Execute(key);
    }

    /// <summary>Creates the platform-specific current key metadata.</summary>
    /// <returns>The current key property metadata.</returns>
#if CRISSCROSS_WINUI
    private static PropertyMetadata CreateCurrentKeyMetadata()
#else
    private static FrameworkPropertyMetadata CreateCurrentKeyMetadata()
#endif
    {
#if CRISSCROSS_WINUI
        return new(null);
#else
        return new(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);
#endif
    }

    /// <summary>Copies the current key and step list from the new state into the control, or clears them when there is no state.</summary>
    /// <param name="dependencyObject">The stepper whose state changed.</param>
    /// <param name="args">The change data that supplies the new state, if any.</param>
    private static void OnStateChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var stepper = (Stepper)dependencyObject;
        var state = (StepperState?)args.NewValue;
#if CRISSCROSS_WINUI
        stepper.SetValue(CurrentKeyProperty, state?.CurrentKey);
        stepper.SetValue(ItemsSourceProperty, state?.Steps);
#else
        stepper.SetCurrentValue(CurrentKeyProperty, state?.CurrentKey);
        stepper.SetCurrentValue(ItemsSourceProperty, state?.Steps);
#endif
        stepper._previousStepCommand.RaiseCanExecuteChanged();
        stepper._nextStepCommand.RaiseCanExecuteChanged();
    }

    /// <summary>Requests a step next to the current one. The state must allow the move.</summary>
    /// <param name="offset">How many steps to move. Negative values move back.</param>
    private void RequestNeighbor(int offset)
    {
        var state = State!;
        RequestStep(state.Steps[state.CurrentIndex + offset].Key);
    }

    /// <summary>Accepts a step definition or key and passes its key to the step request.</summary>
    private sealed class StepParameterCommand : ICommand
    {
        /// <summary>The action that receives the requested step key.</summary>
        private readonly Action<string?> _execute;

        /// <summary>Initializes a new instance of the <see cref="StepParameterCommand"/> class.</summary>
        /// <param name="execute">The action to call with the extracted step key.</param>
        public StepParameterCommand(Action<string?> execute) => _execute = execute;

        /// <summary>Occurs after dispatching a step request.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Checks whether the argument can identify an available step.</summary>
        /// <param name="parameter">A step definition or its string key.</param>
        /// <returns>True for an available step definition or for any string. Otherwise, false.</returns>
        public bool CanExecute(object? parameter) => parameter is StepDescriptor { IsAvailable: true } or string;

        /// <summary>Passes the step key to the request action, then raises the availability event.</summary>
        /// <param name="parameter">A step definition or string key. Other values pass null to the action.</param>
        public void Execute(object? parameter)
        {
            var key = parameter switch
            {
                StepDescriptor step => step.Key,
                string value => value,
                _ => null,
            };

            _execute(key);
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
