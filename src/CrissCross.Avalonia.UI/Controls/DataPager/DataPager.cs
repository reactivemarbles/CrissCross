// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control for moving between pages of data from local or remote sources. It produces page requests; it does not load data.</summary>
[System.Diagnostics.DebuggerDisplay("DataPager: {PaginationState}")]
public class DataPager : TemplatedControl
{
    /// <summary>Identifies the <see cref="PaginationState"/> styled property.</summary>
    public static readonly StyledProperty<PaginationState?> PaginationStateProperty = AvaloniaProperty.Register<
        DataPager,
        PaginationState?
    >(nameof(PaginationState));

    /// <summary>Identifies the <see cref="CurrentRequest"/> styled property.</summary>
    public static readonly StyledProperty<PageRequest?> CurrentRequestProperty = AvaloniaProperty.Register<
        DataPager,
        PageRequest?
    >(nameof(CurrentRequest));

    /// <summary>Identifies the <see cref="PageRequestCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> PageRequestCommandProperty = AvaloniaProperty.Register<
        DataPager,
        ICommand?
    >(nameof(PageRequestCommand));

    /// <summary>Identifies the <see cref="SortKey"/> styled property.</summary>
    public static readonly StyledProperty<string?> SortKeyProperty = AvaloniaProperty.Register<DataPager, string?>(
        nameof(SortKey));

    /// <summary>Identifies the <see cref="SortDescending"/> styled property.</summary>
    public static readonly StyledProperty<bool> SortDescendingProperty = AvaloniaProperty.Register<DataPager, bool>(
        nameof(SortDescending));

    /// <summary>Identifies the <see cref="QueryState"/> styled property.</summary>
    public static readonly StyledProperty<SearchQueryState?> QueryStateProperty = AvaloniaProperty.Register<
        DataPager,
        SearchQueryState?
    >(nameof(QueryState));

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
        _firstPageCommand = new(() => MoveToPage(0), () => PaginationState is { CanGoFirst: true });
        _previousPageCommand = new(() => MoveToPage(PaginationState!.PageIndex - 1), () => PaginationState is { CanGoPrevious: true });
        _nextPageCommand = new(() => MoveToPage(PaginationState!.PageIndex + 1), () => PaginationState is { CanGoNext: true });
        _lastPageCommand = new(() => MoveToPage(PaginationState!.TotalPages - 1), () => PaginationState is { CanGoLast: true });
    }

    /// <summary>Gets or sets the shared pagination state that the control displays. If it is null, the four page commands cannot run.</summary>
    public PaginationState? PaginationState
    {
        get => GetValue(PaginationStateProperty);
        set => SetValue(PaginationStateProperty, value);
    }

    /// <summary>Gets or sets the latest page request the control produced. <see cref="MoveToPage"/> updates it. It is null until then.</summary>
    public PageRequest? CurrentRequest
    {
        get => GetValue(CurrentRequestProperty);
        set => SetValue(CurrentRequestProperty, value);
    }

    /// <summary>Gets or sets the command run for each new page request. The command parameter is the <see cref="PageRequest"/>.</summary>
    public ICommand? PageRequestCommand
    {
        get => GetValue(PageRequestCommandProperty);
        set => SetValue(PageRequestCommandProperty, value);
    }

    /// <summary>Gets or sets the sort key included in each page request. A sort key names the value to sort by. It may be null.</summary>
    public string? SortKey
    {
        get => GetValue(SortKeyProperty);
        set => SetValue(SortKeyProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether page requests ask for descending order. The default is false.</summary>
    public bool SortDescending
    {
        get => GetValue(SortDescendingProperty);
        set => SetValue(SortDescendingProperty, value);
    }

    /// <summary>Gets or sets the search and filter state snapshot included in each page request. It may be null.</summary>
    public SearchQueryState? QueryState
    {
        get => GetValue(QueryStateProperty);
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

    /// <summary>Creates a page request for a page, using the current sort and query settings. It does not send the request.</summary>
    /// <param name="pageIndex">
    /// The page to request, counting from zero. The method limits it to the pages in <see cref="PaginationState"/>.
    /// If that state is null, only negative values change, to zero.
    /// </param>
    /// <returns>The page request. The page size comes from <see cref="PaginationState"/>, or is 20 if that is null.</returns>
    /// <exception cref="ArgumentException"><see cref="PaginationState"/> reports fewer than one total page.</exception>
    public PageRequest CreateRequest(int pageIndex)
    {
        const int defaultPageSize = 20;

        var state = PaginationState;
        var clampedPageIndex = state is null ? Math.Max(0, pageIndex) : Math.Clamp(pageIndex, 0, state.TotalPages - 1);
        var pageSize = state?.PageSize ?? defaultPageSize;
        return new(clampedPageIndex, pageSize, SortKey, SortDescending, QueryState);
    }

    /// <summary>Creates a page request, stores it in <see cref="CurrentRequest"/> and passes it to <see cref="PageRequestCommand"/>. The command runs only if it is set and says it can run.</summary>
    /// <param name="pageIndex">The page to move to, counting from zero. <see cref="CreateRequest"/> limits the value.</param>
    /// <exception cref="ArgumentException"><see cref="PaginationState"/> reports fewer than one total page.</exception>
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

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property != PaginationStateProperty)
        {
            return;
        }

        _firstPageCommand.RaiseCanExecuteChanged();
        _previousPageCommand.RaiseCanExecuteChanged();
        _nextPageCommand.RaiseCanExecuteChanged();
        _lastPageCommand.RaiseCanExecuteChanged();
    }
}
