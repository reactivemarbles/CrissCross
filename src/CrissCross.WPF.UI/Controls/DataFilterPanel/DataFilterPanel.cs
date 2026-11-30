// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Edits filters for a grid or list. The panel uses filter definitions to show the available actions.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class DataFilterPanel : Control
{
    /// <summary>Property for <see cref="FilterState"/>.</summary>
    public static readonly DependencyProperty FilterStateProperty = DependencyProperty.Register(
        nameof(FilterState),
        typeof(DataFilterPanelState),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Property for <see cref="SearchText"/>.</summary>
    public static readonly DependencyProperty SearchTextProperty = DependencyProperty.Register(
        nameof(SearchText),
        typeof(string),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Property for <see cref="ResultCount"/>.</summary>
    public static readonly DependencyProperty ResultCountProperty = DependencyProperty.Register(
        nameof(ResultCount),
        typeof(int?),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Property for <see cref="SubmittedQueryState"/>.</summary>
    public static readonly DependencyProperty SubmittedQueryStateProperty = DependencyProperty.Register(
        nameof(SubmittedQueryState),
        typeof(SearchQueryState),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Property for <see cref="ApplyFiltersCommand"/>.</summary>
    public static readonly DependencyProperty ApplyFiltersCommandProperty = DependencyProperty.Register(
        nameof(ApplyFiltersCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Property for <see cref="ClearFiltersCommand"/>.</summary>
    public static readonly DependencyProperty ClearFiltersCommandProperty = DependencyProperty.Register(
        nameof(ClearFiltersCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Property for <see cref="AddFilterCommand"/>.</summary>
    public static readonly DependencyProperty AddFilterCommandProperty = DependencyProperty.Register(
        nameof(AddFilterCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Property for <see cref="RemoveFilterCommand"/>.</summary>
    public static readonly DependencyProperty RemoveFilterCommandProperty = DependencyProperty.Register(
        nameof(RemoveFilterCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="DataFilterPanel"/> class.</summary>
    public DataFilterPanel()
    {
        ApplyCommand = new PanelCommand(ApplyFilters, () => FilterState?.CanApply == true);
        ClearCommand = new PanelCommand(ClearFilters, () => FilterState?.CanClear == true);
    }

    /// <summary>Gets or sets the state that holds the available filters and currently selected filters.</summary>
    /// <value>The shared state for the filter panel, or null when no state is assigned.</value>
    public DataFilterPanelState? FilterState
    {
        get => (DataFilterPanelState?)GetValue(FilterStateProperty);
        set => SetValue(FilterStateProperty, value);
    }

    /// <summary>Gets or sets the query text included when applying filters.</summary>
    /// <value>The search text, or null when the query has no search text.</value>
    public string? SearchText
    {
        get => (string?)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets or sets the result count to copy into the next query snapshot.</summary>
    /// <value>The result count supplied by the caller, or null when no count is available.</value>
    public int? ResultCount
    {
        get => (int?)GetValue(ResultCountProperty);
        set => SetValue(ResultCountProperty, value);
    }

    /// <summary>Gets or sets the most recent query snapshot. Applying filters replaces it even if no apply command runs.</summary>
    /// <value>The query snapshot, or null before the panel submits any query.</value>
    public SearchQueryState? SubmittedQueryState
    {
        get => (SearchQueryState?)GetValue(SubmittedQueryStateProperty);
        set => SetValue(SubmittedQueryStateProperty, value);
    }

    /// <summary>Gets or sets the command invoked when filters are applied.</summary>
    /// <value>A command that receives the query snapshot, or null to submit the snapshot without invoking a command.</value>
    public ICommand? ApplyFiltersCommand
    {
        get => (ICommand?)GetValue(ApplyFiltersCommandProperty);
        set => SetValue(ApplyFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command that handles a request to clear the filters.</summary>
    /// <value>A command that receives the current filter state, or null if nothing handles the request.</value>
    public ICommand? ClearFiltersCommand
    {
        get => (ICommand?)GetValue(ClearFiltersCommandProperty);
        set => SetValue(ClearFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command for adding or editing a filter. It receives the selected filter definition.</summary>
    public ICommand? AddFilterCommand
    {
        get => (ICommand?)GetValue(AddFilterCommandProperty);
        set => SetValue(AddFilterCommandProperty, value);
    }

    /// <summary>Gets or sets the command for removing a filter. It receives the selected active filter token.</summary>
    public ICommand? RemoveFilterCommand
    {
        get => (ICommand?)GetValue(RemoveFilterCommandProperty);
        set => SetValue(RemoveFilterCommandProperty, value);
    }

    /// <summary>Gets the command that applies filters when the shared state has pending edits and is not busy.</summary>
    public ICommand ApplyCommand { get; }

    /// <summary>Gets the command that requests to clear filters when at least one is active and the state is not busy.</summary>
    public ICommand ClearCommand { get; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Builds a query snapshot without submitting it.</summary>
    /// <returns>The search text, result count, and filters. With no filter state, the snapshot contains only the text and count.</returns>
    public SearchQueryState CreateQueryState() =>
        FilterState?.ToSearchQueryState(SearchText, ResultCount)
        ?? new SearchQueryState(SearchText, submittedText: SearchText, resultCount: ResultCount);

    /// <summary>Publishes a query snapshot. It then passes the snapshot to the apply command if that command can run.</summary>
    public void ApplyFilters()
    {
        var queryState = CreateQueryState();
        SubmittedQueryState = queryState;

        if (ApplyFiltersCommand?.CanExecute(queryState) != true)
        {
            return;
        }

        ApplyFiltersCommand.Execute(queryState);
    }

    /// <summary>Passes the current filter state to the clear command if that command can run.</summary>
    public void ClearFilters()
    {
        var state = FilterState;
        if (ClearFiltersCommand?.CanExecute(state) != true)
        {
            return;
        }

        ClearFiltersCommand.Execute(state);
    }

    /// <summary>Wraps a parameterless panel action as a WPF command.</summary>
    /// <param name="execute">The action to invoke when the command can run.</param>
    /// <param name="canExecute">The function that checks whether the action is available.</param>
    private sealed class PanelCommand(Action execute, Func<bool> canExecute) : ICommand
    {
        /// <summary>The panel action to invoke.</summary>
        private readonly Action _execute = execute;

        /// <summary>The availability check for the action.</summary>
        private readonly Func<bool> _canExecute = canExecute;

        /// <summary>Occurs after the action completes so WPF can check availability again.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Checks whether the panel action can run.</summary>
        /// <param name="parameter">The WPF command argument. The availability check does not use it.</param>
        /// <returns>True if the availability check allows the action. Otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _canExecute();

        /// <summary>Runs the action if available. It then asks WPF to check availability again.</summary>
        /// <param name="parameter">The WPF command argument. The action does not use it.</param>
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
