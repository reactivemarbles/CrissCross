// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A property inspector control that shows and edits the properties described by a <see cref="PropertyGridState"/>.</summary>
[System.Diagnostics.DebuggerDisplay("PropertyGridLite: {InspectorState}")]
public class PropertyGridLite : TemplatedControl
{
    /// <summary>Property for <see cref="InspectorState"/>.</summary>
    public static readonly StyledProperty<PropertyGridState?> InspectorStateProperty = AvaloniaProperty.Register<
        PropertyGridLite,
        PropertyGridState?
    >(nameof(InspectorState));

    /// <summary>Property for <see cref="SearchText"/>.</summary>
    public static readonly StyledProperty<string?> SearchTextProperty = AvaloniaProperty.Register<
        PropertyGridLite,
        string?
    >(nameof(SearchText));

    /// <summary>Property for <see cref="CommitChangesCommand"/>.</summary>
    public static readonly StyledProperty<ICommand?> CommitChangesCommandProperty = AvaloniaProperty.Register<
        PropertyGridLite,
        ICommand?
    >(nameof(CommitChangesCommand));

    /// <summary>Property for <see cref="ResetChangesCommand"/>.</summary>
    public static readonly StyledProperty<ICommand?> ResetChangesCommandProperty = AvaloniaProperty.Register<
        PropertyGridLite,
        ICommand?
    >(nameof(ResetChangesCommand));

    /// <summary>Initializes a new instance of the <see cref="PropertyGridLite"/> class.</summary>
    public PropertyGridLite()
    {
        CommitCommand = new InspectorCommand(CommitChanges, () => InspectorState?.CanCommit == true);
        ResetCommand = new InspectorCommand(ResetChanges, () => InspectorState?.CanReset == true);
    }

    /// <summary>Gets or sets the inspector state that the control shows. The value may be <see langword="null"/>.</summary>
    public PropertyGridState? InspectorState
    {
        get => GetValue(InspectorStateProperty);
        set => SetValue(InspectorStateProperty, value);
    }

    /// <summary>Gets or sets the search text used to filter property descriptors (the entries that describe each property).</summary>
    public string? SearchText
    {
        get => GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets or sets your command that saves modified properties. Its parameter is the filtered <see cref="PropertyGridState"/>.</summary>
    public ICommand? CommitChangesCommand
    {
        get => GetValue(CommitChangesCommandProperty);
        set => SetValue(CommitChangesCommandProperty, value);
    }

    /// <summary>Gets or sets your command that resets modified properties. Its parameter is <see cref="InspectorState"/>, which may be <see langword="null"/>.</summary>
    public ICommand? ResetChangesCommand
    {
        get => GetValue(ResetChangesCommandProperty);
        set => SetValue(ResetChangesCommandProperty, value);
    }

    /// <summary>Gets the command that calls <see cref="CommitChanges"/>. It can run only when the inspector state allows a commit.</summary>
    public ICommand CommitCommand { get; }

    /// <summary>Gets the command that calls <see cref="ResetChanges"/>. It can run only when the inspector state allows a reset.</summary>
    public ICommand ResetCommand { get; }

    /// <summary>Creates a filtered state snapshot using the current search text.</summary>
    /// <returns>A new state filtered by <see cref="SearchText"/>. It has no descriptors if <see cref="InspectorState"/> is <see langword="null"/>.</returns>
    public PropertyGridState CreateVisibleState() =>
        InspectorState is null
            ? new PropertyGridState(null, SearchText)
            : new PropertyGridState(InspectorState.Descriptors, SearchText, InspectorState.IsCommitting);

    /// <summary>Executes <see cref="CommitChangesCommand"/> with the filtered state, if the command is set and can execute.</summary>
    public void CommitChanges()
    {
        var state = CreateVisibleState();
        if (CommitChangesCommand?.CanExecute(state) != true)
        {
            return;
        }

        CommitChangesCommand.Execute(state);
    }

    /// <summary>Executes <see cref="ResetChangesCommand"/> with <see cref="InspectorState"/>, if the command is set and can execute.</summary>
    public void ResetChanges()
    {
        var state = InspectorState;
        if (ResetChangesCommand?.CanExecute(state) != true)
        {
            return;
        }

        ResetChangesCommand.Execute(state);
    }

    /// <summary>A command that runs an action only when a condition allows it.</summary>
    /// <param name="execute">The action to run.</param>
    /// <param name="canExecute">The function that states whether the action may run.</param>
    private sealed class InspectorCommand(Action execute, Func<bool> canExecute) : ICommand
    {
        /// <summary>The action to run.</summary>
        private readonly Action _execute = execute;

        /// <summary>The function that states whether the action may run.</summary>
        private readonly Func<bool> _canExecute = canExecute;

        /// <summary>Occurs after the command runs its action.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Checks whether the command may run.</summary>
        /// <param name="parameter">The command parameter. The command ignores it.</param>
        /// <returns><see langword="true"/> if the command may run; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _canExecute();

        /// <summary>Runs the action and raises <see cref="CanExecuteChanged"/>, if the command may run.</summary>
        /// <param name="parameter">The command parameter. The command ignores it.</param>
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
}
