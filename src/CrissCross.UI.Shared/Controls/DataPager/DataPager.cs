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

/// <summary>Requests pages of data from a local or remote source.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#if CRISSCROSS_WINUI
public partial class DataPager : Control
#else
public class DataPager : Control
#endif
{
    /// <summary>Property for <see cref="PaginationState"/>.</summary>
    public static readonly DependencyProperty PaginationStateProperty = DependencyProperty.Register(
        nameof(PaginationState),
        typeof(PaginationState),
        typeof(DataPager),
        CreatePaginationStateMetadata());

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

    /// <summary>The command behind <see cref="FirstPageCommand"/>.</summary>
    private readonly StateCommand _firstPageCommand;

    /// <summary>The command behind <see cref="PreviousPageCommand"/>.</summary>
    private readonly StateCommand _previousPageCommand;

    /// <summary>The command behind <see cref="NextPageCommand"/>.</summary>
    private readonly StateCommand _nextPageCommand;

    /// <summary>The command behind <see cref="LastPageCommand"/>.</summary>
    private readonly StateCommand _lastPageCommand;

    /// <summary>Initializes a new instance of the <see cref="DataPager"/> class.</summary>
    public DataPager()
    {
#if CRISSCROSS_WINUI
        DefaultStyleKey = typeof(DataPager);
#endif
        _firstPageCommand = new(() => MoveToPage(0), () => PaginationState is { CanGoFirst: true });
        _previousPageCommand = new(() => MoveToPage(PaginationState!.PageIndex - 1), () => PaginationState is { CanGoPrevious: true });
        _nextPageCommand = new(() => MoveToPage(PaginationState!.PageIndex + 1), () => PaginationState is { CanGoNext: true });
        _lastPageCommand = new(() => MoveToPage(PaginationState!.TotalPages - 1), () => PaginationState is { CanGoLast: true });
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
    public ICommand FirstPageCommand => _firstPageCommand;

    /// <summary>Gets the command that requests the previous page.</summary>
    public ICommand PreviousPageCommand => _previousPageCommand;

    /// <summary>Gets the command that requests the next page.</summary>
    public ICommand NextPageCommand => _nextPageCommand;

    /// <summary>Gets the command that requests the last page.</summary>
    public ICommand LastPageCommand => _lastPageCommand;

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

#if !CRISSCROSS_WINUI
    /// <inheritdoc/>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property != PaginationStateProperty)
        {
            return;
        }

        OnPaginationStateChanged();
    }
#endif

    /// <summary>Creates the platform-specific pagination state metadata.</summary>
    /// <returns>The pagination state property metadata.</returns>
    private static PropertyMetadata CreatePaginationStateMetadata()
    {
#if CRISSCROSS_WINUI
        return new(null, static (d, _) => ((DataPager)d).OnPaginationStateChanged());
#else
        return new(null);
#endif
    }

    /// <summary>Checks the commands again for the new state.</summary>
    private void OnPaginationStateChanged()
    {
        _firstPageCommand.RaiseCanExecuteChanged();
        _previousPageCommand.RaiseCanExecuteChanged();
        _nextPageCommand.RaiseCanExecuteChanged();
        _lastPageCommand.RaiseCanExecuteChanged();
    }
}
