// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a descriptor-driven property inspector surface.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class PropertyGridLite : Control
{
    /// <summary>Property for <see cref="InspectorState"/>.</summary>
    public static readonly DependencyProperty InspectorStateProperty = DependencyProperty.Register(
        nameof(InspectorState),
        typeof(PropertyGridState),
        typeof(PropertyGridLite),
        new(null));

    /// <summary>Property for <see cref="SearchText"/>.</summary>
    public static readonly DependencyProperty SearchTextProperty = DependencyProperty.Register(
        nameof(SearchText),
        typeof(string),
        typeof(PropertyGridLite),
        new(null));

    /// <summary>Property for <see cref="CommitChangesCommand"/>.</summary>
    public static readonly DependencyProperty CommitChangesCommandProperty = DependencyProperty.Register(
        nameof(CommitChangesCommand),
        typeof(ICommand),
        typeof(PropertyGridLite),
        new(null));

    /// <summary>Property for <see cref="ResetChangesCommand"/>.</summary>
    public static readonly DependencyProperty ResetChangesCommandProperty = DependencyProperty.Register(
        nameof(ResetChangesCommand),
        typeof(ICommand),
        typeof(PropertyGridLite),
        new(null));

    /// <summary>The command behind <see cref="CommitCommand"/>.</summary>
    private readonly StateCommand _commitCommand;

    /// <summary>The command behind <see cref="ResetCommand"/>.</summary>
    private readonly StateCommand _resetCommand;

    /// <summary>Initializes a new instance of the <see cref="PropertyGridLite"/> class.</summary>
    public PropertyGridLite()
    {
        _commitCommand = new(CommitChanges, () => InspectorState is { CanCommit: true });
        _resetCommand = new(ResetChanges, () => InspectorState is { CanReset: true });
    }

    /// <summary>Gets or sets the shared inspector state projected by the control.</summary>
    public PropertyGridState? InspectorState
    {
        get => (PropertyGridState?)GetValue(InspectorStateProperty);
        set => SetValue(InspectorStateProperty, value);
    }

    /// <summary>Gets or sets the search text used to filter property descriptors.</summary>
    public string? SearchText
    {
        get => (string?)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets or sets the command invoked when modified properties are committed.</summary>
    public ICommand? CommitChangesCommand
    {
        get => (ICommand?)GetValue(CommitChangesCommandProperty);
        set => SetValue(CommitChangesCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked when modified properties are reset.</summary>
    public ICommand? ResetChangesCommand
    {
        get => (ICommand?)GetValue(ResetChangesCommandProperty);
        set => SetValue(ResetChangesCommandProperty, value);
    }

    /// <summary>Gets the command that commits modified properties.</summary>
    public ICommand CommitCommand => _commitCommand;

    /// <summary>Gets the command that resets modified properties.</summary>
    public ICommand ResetCommand => _resetCommand;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates a filtered state snapshot using the current search text.</summary>
    /// <returns>The filtered state snapshot.</returns>
    public PropertyGridState CreateVisibleState() =>
        InspectorState is null
            ? new PropertyGridState(null, SearchText)
            : new PropertyGridState(InspectorState.Descriptors, SearchText, InspectorState.IsCommitting);

    /// <summary>Commits the current inspector state through the configured command hook.</summary>
    public void CommitChanges()
    {
        var state = CreateVisibleState();
        if (CommitChangesCommand?.CanExecute(state) != true)
        {
            return;
        }

        CommitChangesCommand.Execute(state);
    }

    /// <summary>Resets the current inspector state through the configured command hook.</summary>
    public void ResetChanges()
    {
        var state = InspectorState;
        if (ResetChangesCommand?.CanExecute(state) != true)
        {
            return;
        }

        ResetChangesCommand.Execute(state);
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property != InspectorStateProperty)
        {
            return;
        }

        _commitCommand.RaiseCanExecuteChanged();
        _resetCommand.RaiseCanExecuteChanged();
    }
}
