// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks paging arithmetic against 64-bit calculations, including the extremes of the integer range.</summary>
public sealed class PaginationStatePropertyTests
{
    /// <summary>The largest small value, which makes partly filled last pages common.</summary>
    private const int SmallMaximum = 40;

    /// <summary>Generates small, extreme and arbitrary integers.</summary>
    private static readonly Gen<int> AnyCount = Gen.Frequency(
        (4, Gen.Int[-2, SmallMaximum]),
        (1, Gen.OneOf(int.MinValue, int.MaxValue, int.MaxValue - 1)),
        (2, Gen.Int));

    /// <summary>Checks every page number, item range and move flag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_MatchesWideArithmetic()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(AnyCount, AnyCount, AnyCount), static input =>
        {
            var (index, size, total) = input;
            var state = new PaginationState(index, size, total);
            var pageSize = Math.Max(1L, size);
            var items = Math.Max(0L, total);
            var pages = Math.Max(1L, (items + pageSize - 1) / pageSize);
            var page = Math.Clamp(index, 0L, pages - 1);
            var first = items == 0 ? 0 : (page * pageSize) + 1;
            var last = items == 0 ? 0 : Math.Min(items, (page + 1) * pageSize);
            return state.PageSize == pageSize
                && state.TotalItemCount == items
                && state.TotalPages == pages
                && state.PageIndex == page
                && state.PageNumber == page + 1
                && state.FirstItemNumber == first
                && state.LastItemNumber == last
                && state.CanGoFirst == page > 0
                && state.CanGoPrevious == page > 0
                && state.CanGoNext == page < pages - 1
                && state.CanGoLast == page < pages - 1
                && state.SummaryText == (items == 0 ? "No items" : string.Create(CultureInfo.InvariantCulture, $"{first}-{last} of {items}"));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a page request always lands on a real page, and its offset is the items before that page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRequest_StaysInsideThePages()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(AnyCount, AnyCount, AnyCount), static input =>
        {
            var (index, size, total) = input;
            var state = new PaginationState(0, size, total);
            var request = state.CreateRequest(index);
            return request.PageIndex == Math.Clamp(index, 0, state.TotalPages - 1)
                && request.PageSize == state.PageSize
                && request.Offset == (long)request.PageIndex * request.PageSize;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
