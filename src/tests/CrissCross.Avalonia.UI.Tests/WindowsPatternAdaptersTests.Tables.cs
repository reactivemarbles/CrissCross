// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks how a screen reader on Windows reads the cells and headers of a table.</summary>
public sealed partial class WindowsPatternAdaptersTests
{
    /// <summary>The number Windows gives a cell of a grid.</summary>
    private const int GridItemPatternId = 10_007;

    /// <summary>The number Windows gives a cell of a table.</summary>
    private const int TableItemPatternId = 10_013;

    /// <summary>The number Windows gives an item that can be scrolled to.</summary>
    private const int ScrollItemPatternId = 10_017;

    /// <summary>The last column of the table.</summary>
    private const int LastColumn = 2;

    /// <summary>A table with a header above each column and beside each row. The last cell spans two columns.</summary>
    private const string TableHtml =
        "<table><tr><th>x</th><th>A</th><th>B</th></tr><tr><th>1</th><td>a</td><td>b</td></tr><tr><th>2</th><td colspan='2'>wide</td></tr></table>";

    /// <summary>Checks each cell knows its place, its size and its headers.</summary>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    /// <param name="span">The number of columns it spans.</param>
    /// <param name="columnHeaders">The columns of the headers above it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1, 1, 1, "1")]
    [Arguments(1, LastColumn, 1, "2")]
    [Arguments(2, 1, 2, "1,2")]
    public async Task Cell_KnowsItsPlaceAndHeaders(int row, int column, int span, string columnHeaders)
    {
        using var context = new WindowsAutomationContext(new());
        var (table, grid) = GetTable(context);
        var cell = (WindowsAutomationNode)grid.GetItem(row, column);
        var place = (IWindowsGridItemProvider)WindowsPatternAdapters.GetProvider(cell, GridItemPatternId)!;
        await Assert.That(place.GetRow()).IsEqualTo(row);
        await Assert.That(place.GetColumn()).IsEqualTo(column);
        await Assert.That(place.GetRowSpan()).IsEqualTo(1);
        await Assert.That(place.GetColumnSpan()).IsEqualTo(span);
        await Assert.That(place.GetContainingGrid()).IsSameReferenceAs(table);
        var headers = (IWindowsTableItemProvider)WindowsPatternAdapters.GetProvider(cell, TableItemPatternId)!;
        await Assert.That(Describe(headers.GetColumnHeaderItems(), static item => item.GetColumn())).IsEqualTo(columnHeaders);
        await Assert.That(Describe(headers.GetRowHeaderItems(), static item => item.GetRow())).IsEqualTo($"{row}");
    }

    /// <summary>Checks the table counts its rows, reads row by row, and finds the headers beside them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Table_FindsTheHeadersBesideItsRows()
    {
        using var context = new WindowsAutomationContext(new());
        var (node, grid) = GetTable(context);
        var table = (IWindowsTableProvider)WindowsPatternAdapters.GetProvider(node, TablePatternId)!;
        await Assert.That(grid.GetRowCount()).IsEqualTo(LastColumn + 1);
        await Assert.That(table.GetRowOrColumnMajor()).IsEqualTo(0);
        await Assert.That(Describe(table.GetRowHeaders(), static item => item.GetRow())).IsEqualTo("0,1,2");
        await Assert.That(WindowsPatternAdapters.GetProvider(node, GridItemPatternId)).IsNull();
        await Assert.That(WindowsPatternAdapters.GetProvider(node, ScrollItemPatternId) is IWindowsScrollItemProvider).IsTrue();
    }

    /// <summary>Checks a place outside the table is refused.</summary>
    /// <param name="row">The row.</param>
    /// <param name="column">The column.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1, 0)]
    [Arguments(0, -1)]
    [Arguments(LastColumn + 1, 0)]
    [Arguments(0, LastColumn + 1)]
    public async Task PlaceOutsideTheTable_IsRefused(int row, int column)
    {
        using var context = new WindowsAutomationContext(new());
        var (_, grid) = GetTable(context);
        await Assert.That(() => grid.GetItem(row, column)).Throws<WindowsAutomationException>();
    }

    /// <summary>Creates the table and finds its grid.</summary>
    /// <param name="context">The window's automation.</param>
    /// <returns>The table and its grid.</returns>
    private static (WindowsAutomationNode Table, IWindowsGridProvider Grid) GetTable(WindowsAutomationContext context)
    {
        var editor = new Editor { Text = TableHtml, IsDocumentEnabled = true };
        var table = context.Node(GetSingleChild(ControlAutomationPeer.CreatePeerForElement(editor)));
        return (table, (IWindowsGridProvider)WindowsPatternAdapters.GetProvider(table, GridPatternId)!);
    }

    /// <summary>Writes the places of cells as a list.</summary>
    /// <param name="cells">The cells.</param>
    /// <param name="place">Gets the row or the column of a cell.</param>
    /// <returns>The places, with commas between them.</returns>
    private static string Describe(IWindowsRawElementProviderSimple[] cells, Func<IWindowsGridItemProvider, int> place)
    {
        var places = new int[cells.Length];
        for (var i = 0; i < cells.Length; i++)
        {
            places[i] = place((IWindowsGridItemProvider)WindowsPatternAdapters.GetProvider((WindowsAutomationNode)cells[i], GridItemPatternId)!);
        }

        return string.Join(',', places);
    }
}
