// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Data;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a workflow stepper or wizard-progress surface. A stepper shows the steps of a task and lets the user move between them.</summary>
[System.Diagnostics.DebuggerDisplay("Stepper: {State}")]
public class Stepper : ItemsControl
{
    /// <summary>Identifies the <see cref="State"/> styled property.</summary>
    public static readonly StyledProperty<StepperState?> StateProperty = AvaloniaProperty.Register<
        Stepper,
        StepperState?
    >(nameof(State));

    /// <summary>Identifies the <see cref="CurrentKey"/> styled property. It binds two ways by default.</summary>
    public static readonly StyledProperty<string?> CurrentKeyProperty = AvaloniaProperty.Register<Stepper, string?>(
        nameof(CurrentKey),
        defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="StepRequestedCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> StepRequestedCommandProperty = AvaloniaProperty.Register<
        Stepper,
        ICommand?
    >(nameof(StepRequestedCommand));

    /// <summary>Identifies the <see cref="FinishCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> FinishCommandProperty = AvaloniaProperty.Register<
        Stepper,
        ICommand?
    >(nameof(FinishCommand));

    /// <summary>Identifies the <see cref="CancelCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> CancelCommandProperty = AvaloniaProperty.Register<
        Stepper,
        ICommand?
    >(nameof(CancelCommand));

    /// <summary>Initializes a new instance of the <see cref="Stepper"/> class.</summary>
    public Stepper()
    {
        PreviousStepCommand = new StepNavigationCommand(RequestPreviousStep, () => State?.CanGoPrevious == true);
        NextStepCommand = new StepNavigationCommand(RequestNextStep, () => State?.CanGoNext == true);
        JumpToStepCommand = new StepParameterCommand(RequestStep);
    }

    /// <summary>Gets or sets the shared stepper state that the control displays.</summary>
    /// <remarks>Setting this property also sets <see cref="CurrentKey"/> and the items source from the new state.</remarks>
    public StepperState? State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the currently requested step key. A step key is the text that identifies a step.</summary>
    public string? CurrentKey
    {
        get => GetValue(CurrentKeyProperty);
        set => SetValue(CurrentKeyProperty, value);
    }

    /// <summary>Gets or sets the command invoked when the control requests a step transition. The command parameter is the step key.</summary>
    public ICommand? StepRequestedCommand
    {
        get => GetValue(StepRequestedCommandProperty);
        set => SetValue(StepRequestedCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to finish the workflow.</summary>
    public ICommand? FinishCommand
    {
        get => GetValue(FinishCommandProperty);
        set => SetValue(FinishCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to cancel the workflow.</summary>
    public ICommand? CancelCommand
    {
        get => GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    /// <summary>Gets the command that requests the previous step. It can run only when the state allows a move back.</summary>
    public ICommand PreviousStepCommand { get; }

    /// <summary>Gets the command that requests the next step. It can run only when the state allows a move forward.</summary>
    public ICommand NextStepCommand { get; }

    /// <summary>Gets the command that requests a specific step key or descriptor. The parameter is a step key or a <see cref="StepDescriptor"/>.</summary>
    public ICommand JumpToStepCommand { get; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Stepper);

    /// <summary>Requests navigation to the specified step key.</summary>
    /// <remarks>
    /// If the step is available, this method sets <see cref="CurrentKey"/>. It then runs the step's enter command and <see cref="StepRequestedCommand"/> when each can run.
    /// </remarks>
    /// <param name="stepKey">
    /// The stable step key. Spaces at each end are ignored. Nothing happens when it is <see langword="null"/> or blank,
    /// when <see cref="State"/> has no such step, or when the step is not available.
    /// </param>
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
        CurrentKey = key;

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

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentNullException.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property != StateProperty)
        {
            return;
        }

        var state = change.GetNewValue<StepperState?>();
        CurrentKey = state?.CurrentKey;
        ItemsSource = state?.Steps;
    }

    /// <summary>Requests the step before the current one, if the state allows a move back.</summary>
    private void RequestPreviousStep()
    {
        if (State is not { CanGoPrevious: true } state)
        {
            return;
        }

        RequestStep(state.Steps[state.CurrentIndex - 1].Key);
    }

    /// <summary>Requests the step after the current one, if the state allows a move forward.</summary>
    private void RequestNextStep()
    {
        if (State is not { CanGoNext: true } state)
        {
            return;
        }

        RequestStep(state.Steps[state.CurrentIndex + 1].Key);
    }

    /// <summary>A command that moves to an adjacent step.</summary>
    /// <param name="execute">The action that performs the move.</param>
    /// <param name="canExecute">The check that reports whether the move is allowed.</param>
    private sealed class StepNavigationCommand(Action execute, Func<bool> canExecute) : ICommand
    {
        /// <summary>The action that performs the move.</summary>
        private readonly Action _execute = execute;

        /// <summary>The check that reports whether the move is allowed.</summary>
        private readonly Func<bool> _canExecute = canExecute;

        /// <summary>Occurs after the command runs, so that callers check <see cref="CanExecute"/> again.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports whether the move is allowed.</summary>
        /// <param name="parameter">Not used.</param>
        /// <returns><c>true</c> if the move is allowed; otherwise, <c>false</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _canExecute();

        /// <summary>Performs the move if it is allowed, then raises <see cref="CanExecuteChanged"/>.</summary>
        /// <param name="parameter">Not used.</param>
        public void Execute(object? parameter)
        {
            if (!CanExecute(parameter))
            {
                return;
            }

            _execute();
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>A command that requests the step named by its parameter.</summary>
    private sealed class StepParameterCommand : ICommand
    {
        /// <summary>The action that requests a step by key.</summary>
        private readonly Action<string?> _execute;

        /// <summary>Initializes a new instance of the <see cref="StepParameterCommand"/> class.</summary>
        /// <param name="execute">The action that requests a step by key.</param>
        public StepParameterCommand(Action<string?> execute) => _execute = execute;

        /// <summary>Occurs after the command runs, so that callers check <see cref="CanExecute"/> again.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports whether the parameter can name a step.</summary>
        /// <param name="parameter">A step key or a <see cref="StepDescriptor"/>.</param>
        /// <returns><c>true</c> for any string or an available <see cref="StepDescriptor"/>; otherwise, <c>false</c>.</returns>
        public bool CanExecute(object? parameter) => parameter is StepDescriptor { IsAvailable: true } or string;

        /// <summary>Requests the step named by the parameter, then raises <see cref="CanExecuteChanged"/>.</summary>
        /// <param name="parameter">A step key or a <see cref="StepDescriptor"/>. Any other value requests no step.</param>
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
