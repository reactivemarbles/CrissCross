// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Tracks the current page, available navigation, and displayed item range.</summary>
[System.Diagnostics.DebuggerDisplay("PaginationState: {PageIndex}")]
public sealed class PaginationState
{
    /// <summary>Formats the paged item range text.</summary>
#if NET8_0_OR_GREATER
    private static readonly System.Text.CompositeFormat SummaryFormat = System.Text.CompositeFormat.Parse("{0}-{1} of {2}");
#else
    private const string SummaryFormat = "{0}-{1} of {2}";
#endif

    /// <summary>Initializes a new instance of the <see cref="PaginationState"/> class.</summary>
    /// <param name="pageIndex">The zero-based requested index. Values outside the page range use the nearest valid index.</param>
    /// <param name="pageSize">The number of items requested per page. Values below one become one.</param>
    /// <param name="totalItemCount">The total number of items available. Negative values become zero.</param>
    public PaginationState(int pageIndex, int pageSize, int totalItemCount)
    {
        PageSize = Math.Max(1, pageSize);
        TotalItemCount = Math.Max(0, totalItemCount);
        TotalPages = Math.Max(1, (int)Math.Ceiling(TotalItemCount / (double)PageSize));
        PageIndex = Clamp(pageIndex, 0, TotalPages - 1);
    }

    /// <summary>Gets the zero-based current page index.</summary>
    public int PageIndex { get; }

    /// <summary>Gets the one-based current page number for display.</summary>
    public int PageNumber => PageIndex + 1;

    /// <summary>Gets the maximum number of items per page, at least one.</summary>
    public int PageSize { get; }

    /// <summary>Gets the total number of items available.</summary>
    public int TotalItemCount { get; }

    /// <summary>Gets the number of pages, including one empty page if there are no items.</summary>
    public int TotalPages { get; }

    /// <summary>Gets a value indicating whether the paged source contains one or more items.</summary>
    public bool HasItems => TotalItemCount > 0;

    /// <summary>Gets a value indicating whether navigation to the first page is available.</summary>
    public bool CanGoFirst => PageIndex > 0;

    /// <summary>Gets a value indicating whether navigation to the previous page is available.</summary>
    public bool CanGoPrevious => PageIndex > 0;

    /// <summary>Gets a value indicating whether navigation to the next page is available.</summary>
    public bool CanGoNext => PageIndex < TotalPages - 1;

    /// <summary>Gets a value indicating whether navigation to the last page is available.</summary>
    public bool CanGoLast => PageIndex < TotalPages - 1;

    /// <summary>Gets the one-based number of the first item on this page, or zero if there are no items.</summary>
    public int FirstItemNumber => HasItems ? (PageIndex * PageSize) + 1 : 0;

    /// <summary>Gets the one-based number of the last item on this page, or zero if there are no items.</summary>
    public int LastItemNumber => HasItems ? (int)Math.Min(TotalItemCount, ((long)PageIndex + 1) * PageSize) : 0;

    /// <summary>Gets the displayed range, such as "11-20 of 24", or "No items" for an empty source.</summary>
    public string SummaryText => HasItems
        ? string.Format(CultureInfo.InvariantCulture, SummaryFormat, FirstItemNumber, LastItemNumber, TotalItemCount)
        : "No items";

    /// <summary>Creates a request for the specified page using the current page size.</summary>
    /// <param name="pageIndex">The zero-based requested page index.</param>
    /// <returns>A page request clamped to the current valid page range.</returns>
    public PageRequest CreateRequest(int pageIndex) => new(Clamp(pageIndex, 0, TotalPages - 1), PageSize);

    /// <summary>Clamps a value to the requested inclusive range.</summary>
    /// <param name="value">The value to keep within the bounds.</param>
    /// <param name="minimum">The inclusive lower bound.</param>
    /// <param name="maximum">The inclusive upper bound.</param>
    /// <returns>The input if it lies within the range, or the nearest bound otherwise.</returns>
    private static int Clamp(int value, int minimum, int maximum)
    {
        if (value < minimum)
        {
            return minimum;
        }

        return value > maximum ? maximum : value;
    }
}
