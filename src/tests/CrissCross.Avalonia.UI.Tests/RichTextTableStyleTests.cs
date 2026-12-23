// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using AngleSharp.Html.Parser;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Verifies that imported cell styling reaches the rendered table.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextTableStyleTests
{
    /// <summary>The table width used for measurement.</summary>
    private const double TableWidth = 240;

    /// <summary>The authored border width.</summary>
    private const double BorderWidth = 3;

    /// <summary>The authored content padding.</summary>
    private const double ContentPadding = 8;

    /// <summary>The independent border widths in CSS side order.</summary>
    private static readonly Thickness EdgeWidths = new(1, 2, 3, 4);

    /// <summary>Independent edge widths emitted by Word RTF remain visible.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task IndependentBorderEdges_PreserveWidthsAndHeaderSemantics()
    {
        var document = new FlowDocument();
        document.SetText("<table><tr><th style='border-left:1px solid red;border-top:2px solid red;border-right:3px solid red;border-bottom:4px solid red'>Heading</th></tr></table>");
        var cell = document.Segments[0].Table?.Cells[0];
        await Assert.That(cell?.BorderThickness).IsEqualTo(EdgeWidths);
        await Assert.That(cell?.IsHeader).IsTrue();
    }

    /// <summary>Checks the border width that a style gives a cell. A hidden border has none, whatever its width says.</summary>
    /// <param name="style">The style of the cell.</param>
    /// <param name="expected">The left, top, right and bottom widths, or an empty string when the style sets none.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("border:none", "0,0,0,0")]
    [Arguments("border:1px none red", "0,0,0,0")]
    [Arguments("border:hidden 2px", "0,0,0,0")]
    [Arguments("border:0 solid red", "0,0,0,0")]
    [Arguments("border:0px solid red", "0,0,0,0")]
    [Arguments("border:2px solid red;border-left:none", "0,2,2,2")]
    [Arguments("border:2px solid red;border-top:0 solid", "2,0,2,2")]
    [Arguments("border:2px solid red;border-right:3px none", "2,2,0,2")]
    [Arguments("border:2px solid red;border-bottom:red", "2,2,2,2")]
    [Arguments("border:2px solid red;border-style:none", "0,0,0,0")]
    [Arguments("border:2px solid red;border-style:dotted", "2,2,2,2")]
    [Arguments("border-width:1px", "1,1,1,1")]
    [Arguments("border-width:1px 2px", "2,1,2,1")]
    [Arguments("border-width:1px 2px 3px", "2,1,2,3")]
    [Arguments("border-width:1px 2px 3px 4px", "4,1,2,3")]
    [Arguments("border-width:1px 2px 3px 4px 5px", "")]
    [Arguments("border-color:red", "")]
    [Arguments(":2px;border", "")]
    public async Task BorderWidth_FollowsTheStyle(string style, string expected)
    {
        var cell = ReadCell(style);
        await Assert.That(cell.BorderThickness?.ToString() ?? string.Empty).IsEqualTo(expected);
    }

    /// <summary>Checks the color, padding and alignment that a style gives a cell.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CellStyle_KeepsWhatItCanRead()
    {
        var cell = ReadCell("border-color:red;border-color:nonsense;padding:1px 2px;vertical-align:bottom");
        await Assert.That((cell.BorderBrush as ISolidColorBrush)?.Color).IsEqualTo(Colors.Red);
        await Assert.That(cell.Padding).IsEqualTo(new Thickness(EdgeWidths.Top, EdgeWidths.Left));
        await Assert.That(cell.Alignment).IsEqualTo(VerticalAlignment.Bottom);
        await Assert.That(ReadCell("vertical-align:super").Alignment).IsEqualTo(VerticalAlignment.Top);
    }

    /// <summary>Borders, padding and alignment are retained in the actual cell controls.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CellStyles_ReachRenderedBorderAndContent()
    {
        var document = new FlowDocument();
        document.SetText("<table><tr><td style='border:3px solid red;padding:8px;vertical-align:middle'>Cell</td></tr></table>");
        var presenter = new FormattedTextPresenter { Document = document, TextWrapping = TextWrapping.Wrap };
        _ = presenter.MeasureDocument(TableWidth);
        presenter.Arrange(new(presenter.DesiredSize));
        var cellBorder = FindCellBorder(presenter);
        await Assert.That(cellBorder.BorderThickness).IsEqualTo(new(BorderWidth));
        await Assert.That((cellBorder.BorderBrush as ISolidColorBrush)?.Color).IsEqualTo(Colors.Red);
        await Assert.That(cellBorder.Padding).IsEqualTo(new(ContentPadding));
        await Assert.That(cellBorder.Child?.VerticalAlignment).IsEqualTo(VerticalAlignment.Center);
    }

    /// <summary>Reads the style of a table cell.</summary>
    /// <param name="style">The style.</param>
    /// <returns>The settings that could be read.</returns>
    private static RichTableCellStyle ReadCell(string style)
    {
        var cell = new HtmlParser().ParseDocument(string.Empty).CreateElement("td");
        cell.SetAttribute(nameof(style), style);
        return RichTableCellStyle.Read(cell);
    }

    /// <summary>Finds the actual cell border created by the table renderer.</summary>
    /// <param name="presenter">The measured document presenter.</param>
    /// <returns>The rendered table cell border.</returns>
    /// <exception cref="InvalidOperationException">The table renderer did not create a cell border.</exception>
    private static Border FindCellBorder(FormattedTextPresenter presenter)
    {
        foreach (var visual in presenter.GetVisualDescendants())
        {
            if (visual is Border { Child: FormattedTextPresenter } border)
            {
                return border;
            }
        }

        throw new InvalidOperationException("The table renderer did not create a cell border.");
    }
}
