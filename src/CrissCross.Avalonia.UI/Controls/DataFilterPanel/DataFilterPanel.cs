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

/// <summary>
/// A filter editor panel for grids and lists. The panel is driven by descriptors, which are objects that describe the available filters.
/// </summary>
[System.Diagnostics.DebuggerDisplay("DataFilterPanel: {FilterState}")]
public class DataFilterPanel : TemplatedControl
{
    /// <summary>Identifies the <see cref="FilterState"/> styled property.</summary>
    public static readonly StyledProperty<DataFilterPanelState?> FilterStateProperty = AvaloniaProperty.Register<
        DataFilterPanel,
        DataFilterPanelState?
    >(nameof(FilterState));

    /// <summary>Identifies the <see cref="SearchText"/> styled property.</summary>
    public static readonly StyledProperty<string?> SearchTextProperty = AvaloniaProperty.Register<
        DataFilterPanel,
        string?
    >(nameof(SearchText));

    /// <summary>Identifies the <see cref="ResultCount"/> styled property.</summary>
    public static readonly StyledProperty<int?> ResultCountProperty = AvaloniaProperty.Register<DataFilterPanel, int?>(
        nameof(ResultCount));

    /// <summary>Identifies the <see cref="SubmittedQueryState"/> styled property.</summary>
    public static readonly StyledProperty<SearchQueryState?> SubmittedQueryStateProperty = AvaloniaProperty.Register<
        DataFilterPanel,
        SearchQueryState?
    >(nameof(SubmittedQueryState));

    /// <summary>Identifies the <see cref="ApplyFiltersCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> ApplyFiltersCommandProperty = AvaloniaProperty.Register<
        DataFilterPanel,
        ICommand?
    >(nameof(ApplyFiltersCommand));

    /// <summary>Identifies the <see cref="ClearFiltersCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> ClearFiltersCommandProperty = AvaloniaProperty.Register<
        DataFilterPanel,
        ICommand?
    >(nameof(ClearFiltersCommand));

    /// <summary>Identifies the <see cref="AddFilterCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> AddFilterCommandProperty = AvaloniaProperty.Register<
        DataFilterPanel,
        ICommand?
    >(nameof(AddFilterCommand));

    /// <summary>Identifies the <see cref="RemoveFilterCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> RemoveFilterCommandProperty = AvaloniaProperty.Register<
        DataFilterPanel,
        ICommand?
    >(nameof(RemoveFilterCommand));

    /// <summary>Initializes a new instance of the <see cref="DataFilterPanel"/> class.</summary>
    public DataFilterPanel()
    {
        ApplyCommand = new PanelCommand(ApplyFilters, () => FilterState?.CanApply == true);
        ClearCommand = new PanelCommand(ClearFilters, () => FilterState?.CanClear == true);
    }

    /// <summary>
    /// Gets or sets the shared filter panel state that the control displays.
    /// If it is null, <see cref="ApplyCommand"/> and <see cref="ClearCommand"/> cannot run.
    /// </summary>
    public DataFilterPanelState? FilterState
    {
        get => GetValue(FilterStateProperty);
        set => SetValue(FilterStateProperty, value);
    }

    /// <summary>Gets or sets the search text included in the query state when filters are applied. It may be null.</summary>
    public string? SearchText
    {
        get => GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets or sets the number of results to include in the query state. Null means no count is supplied.</summary>
    public int? ResultCount
    {
        get => GetValue(ResultCountProperty);
        set => SetValue(ResultCountProperty, value);
    }

    /// <summary>Gets or sets the latest query state the panel produced. <see cref="ApplyFilters"/> updates it. It is null until then.</summary>
    public SearchQueryState? SubmittedQueryState
    {
        get => GetValue(SubmittedQueryStateProperty);
        set => SetValue(SubmittedQueryStateProperty, value);
    }

    /// <summary>Gets or sets the command run when filters are applied. The command parameter is the new <see cref="SearchQueryState"/>.</summary>
    public ICommand? ApplyFiltersCommand
    {
        get => GetValue(ApplyFiltersCommandProperty);
        set => SetValue(ApplyFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command run when filters are cleared. The command parameter is the current <see cref="FilterState"/>, which may be null.</summary>
    public ICommand? ClearFiltersCommand
    {
        get => GetValue(ClearFiltersCommandProperty);
        set => SetValue(ClearFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command to run when a descriptor should add or edit a filter. The code in this class does not run it.</summary>
    public ICommand? AddFilterCommand
    {
        get => GetValue(AddFilterCommandProperty);
        set => SetValue(AddFilterCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to run when an active filter token should be removed. A filter token is the item that shows one active filter.
    /// The code in this class does not run the command.
    /// </summary>
    public ICommand? RemoveFilterCommand
    {
        get => GetValue(RemoveFilterCommandProperty);
        set => SetValue(RemoveFilterCommandProperty, value);
    }

    /// <summary>Gets the command that calls <see cref="ApplyFilters"/>. It can run only when the filter state allows filters to be applied.</summary>
    public ICommand ApplyCommand { get; }

    /// <summary>Gets the command that calls <see cref="ClearFilters"/>. It can run only when the filter state allows filters to be cleared.</summary>
    public ICommand ClearCommand { get; }

    /// <summary>Creates a search query snapshot from the filter state, <see cref="SearchText"/> and <see cref="ResultCount"/>.</summary>
    /// <returns>The query state. If <see cref="FilterState"/> is null, it holds only the search text and result count.</returns>
    public SearchQueryState CreateQueryState() =>
        FilterState?.ToSearchQueryState(SearchText, ResultCount)
        ?? new SearchQueryState(SearchText, submittedText: SearchText, resultCount: ResultCount);

    /// <summary>
    /// Creates a query state, stores it in <see cref="SubmittedQueryState"/> and passes it to <see cref="ApplyFiltersCommand"/>.
    /// The command runs only if it is set and says it can run.
    /// </summary>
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

    /// <summary>
    /// Asks <see cref="ClearFiltersCommand"/> to clear the current filters.
    /// Nothing happens if the command is not set or says it cannot run.
    /// </summary>
    public void ClearFilters()
    {
        var state = FilterState;
        if (ClearFiltersCommand?.CanExecute(state) != true)
        {
            return;
        }

        ClearFiltersCommand.Execute(state);
    }

    /// <summary>A command that runs one panel action when a condition allows it.</summary>
    /// <param name="execute">The action to run.</param>
    /// <param name="canExecute">Returns true when the action may run.</param>
    private sealed class PanelCommand(Action execute, Func<bool> canExecute) : ICommand
    {
        /// <summary>The action that the command runs.</summary>
        private readonly Action _execute = execute;

        /// <summary>The check that decides whether the action may run.</summary>
        private readonly Func<bool> _canExecute = canExecute;

        /// <summary>Occurs after the command has run its action.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Checks whether the command can run.</summary>
        /// <param name="parameter">Not used.</param>
        /// <returns>True if the action may run; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _canExecute();

        /// <summary>Runs the action if the command can run, then raises <see cref="CanExecuteChanged"/>.</summary>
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
}
