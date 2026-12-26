// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks requests and navigation projected by the pager.</summary>
public sealed class DataPagerTests
{
    /// <summary>The expected test value.</summary>
    private const int DefaultPageSize = 20;

    /// <summary>The expected test value.</summary>
    private const int PageSize = 10;

    /// <summary>The expected test value.</summary>
    private const int TotalItems = 35;

    /// <summary>The expected test value.</summary>
    private const int OutOfRangePage = 99;

    /// <summary>The expected test value.</summary>
    private const int CurrentPage = 2;

    /// <summary>The expected test value.</summary>
    private const int NavigationTotalItems = 50;

    /// <summary>The expected test value.</summary>
    private const int NextPage = 3;

    /// <summary>The expected test value.</summary>
    private const int LastPage = 4;

    /// <summary>The expected test value.</summary>
    private const int ExpectedChanges = 2;

    /// <summary>Requests without pagination retain positive indexes and use the default size.</summary>
    /// <param name="index">The requested index.</param>
    /// <param name="expected">The normalized index.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-3, 0)]
    [Arguments(7, 7)]
    public async Task CreateRequest_UsesFallbackPageSize(int index, int expected)
    {
        var observed = false;
        await WinUiThread.Run(async () =>
        {
            var pager = new DataPager();
            var request = pager.CreateRequest(index);
            await Assert.That(request.PageIndex).IsEqualTo(expected);
            await Assert.That(request.PageSize).IsEqualTo(DefaultPageSize);
            await Assert.That(pager.FirstPageCommand.CanExecute(null)).IsFalse();
            observed = pager.NextPageCommand.CanExecute(null);
        });
        await Assert.That(observed).IsFalse();
    }

    /// <summary>A request keeps the query and sorting and publishes even when the consumer rejects it.</summary>
    /// <param name="accepts">Whether the consumer accepts the request.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task MoveToPage_PublishesClampedSnapshot(bool accepts)
    {
        var observed = 0;
        await WinUiThread.Run(async () =>
        {
            var query = new SearchQueryState("needle");
            var command = new TestDataCommand { Accepts = accepts };
            var pager = new DataPager { PaginationState = new(1, PageSize, TotalItems), SortKey = "name", SortDescending = true, QueryState = query, PageRequestCommand = command };
            pager.MoveToPage(OutOfRangePage);
            var request = await Assert.That(pager.CurrentRequest).IsNotNull();
            await Assert.That(request.PageIndex).IsEqualTo(NextPage);
            await Assert.That(request.PageSize).IsEqualTo(PageSize);
            await Assert.That(request.SortKey).IsEqualTo("name");
            await Assert.That(request.SortDescending).IsTrue();
            await Assert.That(request.QueryState).IsSameReferenceAs(query);
            await Assert.That(command.Executions).IsEqualTo(accepts ? 1 : 0);
            await Assert.That(command.Parameter).IsSameReferenceAs(accepts ? request : null);
            pager.PageRequestCommand = null;
            pager.MoveToPage(-1);
            observed = pager.CurrentRequest!.PageIndex;
        });
        await Assert.That(observed).IsEqualTo(0);
    }

    /// <summary>Navigation commands request each neighboring or boundary page and report state replacement.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigation_TracksPaginationState()
    {
        var observed = false;
        await WinUiThread.Run(async () =>
        {
            var pager = new DataPager();
            var notifications = 0;
            pager.NextPageCommand.CanExecuteChanged += (_, _) => notifications++;
            pager.PaginationState = new(CurrentPage, PageSize, NavigationTotalItems);
            pager.FirstPageCommand.Execute(null);
            await Assert.That(pager.CurrentRequest!.PageIndex).IsEqualTo(0);
            pager.PreviousPageCommand.Execute(null);
            await Assert.That(pager.CurrentRequest!.PageIndex).IsEqualTo(1);
            pager.NextPageCommand.Execute(null);
            await Assert.That(pager.CurrentRequest!.PageIndex).IsEqualTo(NextPage);
            pager.LastPageCommand.Execute(null);
            await Assert.That(pager.CurrentRequest!.PageIndex).IsEqualTo(LastPage);
            pager.PaginationState = null;
            await Assert.That(notifications).IsEqualTo(ExpectedChanges);
            await Assert.That(pager.PreviousPageCommand.CanExecute(null)).IsFalse();
            observed = pager.LastPageCommand.CanExecute(null);
        });
        await Assert.That(observed).IsFalse();
    }
}
