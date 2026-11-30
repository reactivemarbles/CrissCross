// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Requests pages of data from a local or remote source.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class DataPager : Control
{
    /// <summary>Property for <see cref="PaginationState"/>.</summary>
    public static readonly DependencyProperty PaginationStateProperty = DependencyProperty.Register(
        nameof(PaginationState),
        typeof(PaginationState),
        typeof(DataPager),
        new(null));

    /// <summary>Property for <see cref="CurrentRequest"/>.</summary>
    public static readonly DependencyProperty CurrentRequestProperty = DependencyProperty.Register(
        nameof(CurrentRequest),
        typeof(PageRequest),
        typeof(DataPager),
        new(null));

    /// <summary>Property for <see cref="PageRequestCommand"/>.</summary>
    public static readonly DependencyProperty PageRequestCommandProperty = DependencyProperty.Register(
        nameof(PageRequestCommand),
        typeof(ICommand),
        typeof(DataPager),
        new(null));

    /// <summary>Property for <see cref="SortKey"/>.</summary>
    public static readonly DependencyProperty SortKeyProperty = DependencyProperty.Register(
        nameof(SortKey),
        typeof(string),
        typeof(DataPager),
        new(null));

    /// <summary>Property for <see cref="SortDescending"/>.</summary>
    public static readonly DependencyProperty SortDescendingProperty = DependencyProperty.Register(
        nameof(SortDescending),
        typeof(bool),
        typeof(DataPager),
        new(false));

    /// <summary>Property for <see cref="QueryState"/>.</summary>
    public static readonly DependencyProperty QueryStateProperty = DependencyProperty.Register(
        nameof(QueryState),
        typeof(SearchQueryState),
        typeof(DataPager),
        new(null));

    /// <summary>The fallback page size used when no pagination state is available.</summary>
    private const int DefaultPageSize = 20;

    /// <summary>Initializes a new instance of the <see cref="DataPager"/> class.</summary>
    public DataPager()
    {
        FirstPageCommand = new PageNavigationCommand(() => MoveToPage(0), () => PaginationState?.CanGoFirst == true);
        PreviousPageCommand = new PageNavigationCommand(
            () => MoveToPage((PaginationState?.PageIndex ?? 0) - 1),
            () => PaginationState?.CanGoPrevious == true);
        NextPageCommand = new PageNavigationCommand(
            () => MoveToPage((PaginationState?.PageIndex ?? 0) + 1),
            () => PaginationState?.CanGoNext == true);
        LastPageCommand = new PageNavigationCommand(
            () => MoveToPage((PaginationState?.TotalPages ?? 1) - 1),
            () => PaginationState?.CanGoLast == true);
    }

    /// <summary>Gets or sets the shared pagination state projected by the control.</summary>
    public PaginationState? PaginationState
    {
        get => (PaginationState?)GetValue(PaginationStateProperty);
        set => SetValue(PaginationStateProperty, value);
    }

    /// <summary>Gets or sets the latest page request emitted by the control.</summary>
    public PageRequest? CurrentRequest
    {
        get => (PageRequest?)GetValue(CurrentRequestProperty);
        set => SetValue(CurrentRequestProperty, value);
    }

    /// <summary>Gets or sets the command invoked when a page request is emitted.</summary>
    public ICommand? PageRequestCommand
    {
        get => (ICommand?)GetValue(PageRequestCommandProperty);
        set => SetValue(PageRequestCommandProperty, value);
    }

    /// <summary>Gets or sets the sort key included with emitted page requests.</summary>
    public string? SortKey
    {
        get => (string?)GetValue(SortKeyProperty);
        set => SetValue(SortKeyProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether emitted page requests sort descending.</summary>
    public bool SortDescending
    {
        get => (bool)GetValue(SortDescendingProperty);
        set => SetValue(SortDescendingProperty, value);
    }

    /// <summary>Gets or sets the search/filter state snapshot included with emitted page requests.</summary>
    public SearchQueryState? QueryState
    {
        get => (SearchQueryState?)GetValue(QueryStateProperty);
        set => SetValue(QueryStateProperty, value);
    }

    /// <summary>Gets the command that requests the first page.</summary>
    public ICommand FirstPageCommand { get; }

    /// <summary>Gets the command that requests the previous page.</summary>
    public ICommand PreviousPageCommand { get; }

    /// <summary>Gets the command that requests the next page.</summary>
    public ICommand NextPageCommand { get; }

    /// <summary>Gets the command that requests the last page.</summary>
    public ICommand LastPageCommand { get; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates a request using the current page size, sort and filter settings.</summary>
    /// <param name="pageIndex">The zero-based page index. The method limits it to the known page range.</param>
    /// <returns>The request snapshot. Without pagination state, the page size is 20 and only negative indexes are clamped.</returns>
    public PageRequest CreateRequest(int pageIndex)
    {
        var state = PaginationState;
        var clampedPageIndex = state is null ? Math.Max(0, pageIndex) : Math.Clamp(pageIndex, 0, state.TotalPages - 1);
        var pageSize = state?.PageSize ?? DefaultPageSize;
        return new(clampedPageIndex, pageSize, SortKey, SortDescending, QueryState);
    }

    /// <summary>Updates the current request and runs the request command if the command accepts it.</summary>
    /// <param name="pageIndex">The requested zero-based page index.</param>
    public void MoveToPage(int pageIndex)
    {
        var request = CreateRequest(pageIndex);
        CurrentRequest = request;

        if (PageRequestCommand?.CanExecute(request) != true)
        {
            return;
        }

        PageRequestCommand.Execute(request);
    }

    /// <summary>Wraps a page navigation action and a check for whether it can run.</summary>
    /// <param name="execute">The action to execute when the command runs.</param>
    /// <param name="canExecute">The predicate used to determine whether the command can run.</param>
    private sealed class PageNavigationCommand(Action execute, Func<bool> canExecute) : ICommand
    {
        /// <summary>The action that submits the page request.</summary>
        private readonly Action _execute = execute;

        /// <summary>The check for whether the requested move is available.</summary>
        private readonly Func<bool> _canExecute = canExecute;

        /// <summary>Occurs after the navigation action runs.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Checks whether the navigation action is available.</summary>
        /// <param name="parameter">The command argument. The check ignores it.</param>
        /// <returns><c>true</c> when the availability check passes; otherwise, <c>false</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => _canExecute();

        /// <summary>Requests the page and raises the command availability event.</summary>
        /// <param name="parameter">The command argument. The action ignores it.</param>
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
