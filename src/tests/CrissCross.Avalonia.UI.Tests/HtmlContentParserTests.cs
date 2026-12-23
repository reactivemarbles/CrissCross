// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia.Layout;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks how HTML is read into the pieces the editor shows.</summary>
public sealed class HtmlContentParserTests
{
    /// <summary>The number of documents to read.</summary>
    private const int Iterations = 2_000;

    /// <summary>Checks any document is read into pieces that follow each other, with values the editor can show.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyDocument_IsReadIntoPiecesInOrder()
    {
        await Assert.That(HtmlContentParser.Parse(null)).IsEmpty();
        HtmlDocuments.Any.Sample(static html => IsInOrder(HtmlContentParser.Parse(html)), iter: Iterations);
    }

    /// <summary>Checks an alignment is used when it is a name.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">The alignment of the paragraph.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p align='center'>a</p>", TextAlignment.Center)]
    [Arguments("<p style='text-align: Right'>a</p>", TextAlignment.Right)]
    [Arguments("<p align='justify' style='color:red'>a</p>", TextAlignment.Justify)]
    [Arguments("<p align='99'>a</p>", null)]
    [Arguments("<p style='text-align:99'>a</p>", null)]
    [Arguments("<p align='top'>a</p>", null)]
    [Arguments("<div align='right'><p align='1'>a</p></div>", TextAlignment.Right)]
    public async Task ParagraphAlignment_IsAName(string html, TextAlignment? expected) =>
        await Assert.That(HtmlContentParser.Parse(html)[0].ParagraphAlignment).IsEqualTo(expected);

    /// <summary>Checks a picture is placed by its attribute, then by its style.</summary>
    /// <param name="attributes">The attributes of the picture.</param>
    /// <param name="expected">The place of the picture.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("align='right'", HorizontalAlignment.Right)]
    [Arguments("style='text-align:center'", HorizontalAlignment.Center)]
    [Arguments("align='nowhere' style='color:red;text-align:right'", HorizontalAlignment.Right)]
    [Arguments("align='42'", HorizontalAlignment.Left)]
    [Arguments("style='text-align:42'", HorizontalAlignment.Left)]
    [Arguments("", HorizontalAlignment.Left)]
    public async Task Picture_IsPlaced(string attributes, HorizontalAlignment expected)
    {
        var picture = HtmlContentParser.Parse($"<img src='a.png' alt='A' {attributes}>")[0];
        await Assert.That(picture.IsImage).IsTrue();
        await Assert.That(picture.ImageAlternativeText).IsEqualTo("A");
        await Assert.That(picture.ImageAlignment).IsEqualTo(expected);
    }

    /// <summary>Checks headings are bold, and smaller at each level.</summary>
    /// <param name="tag">The element.</param>
    /// <param name="expected">The size of its text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("h1", 32D)]
    [Arguments("h2", 28D)]
    [Arguments("h3", 24D)]
    [Arguments("h4", 20D)]
    [Arguments("h5", 18D)]
    [Arguments("h6", 16D)]
    [Arguments("h7", null)]
    public async Task Heading_HasItsSize(string tag, double? expected)
    {
        var text = HtmlContentParser.Parse($"<{tag}>a</{tag}>")[0];
        await Assert.That(text.FontSize).IsEqualTo(expected);
        await Assert.That(text.IsBold).IsEqualTo(expected is not null);
    }

    /// <summary>Checks list items are numbered from the start of the list or their own number.</summary>
    /// <param name="html">The list.</param>
    /// <param name="expected">The markers.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<ul><li>a</li></ul>", "• ")]
    [Arguments("<ol><li>a</li><li>b</li></ol>", "1. 2. ")]
    [Arguments("<ol start='5'><li>a</li><li value='9'>b</li><li>c</li></ol>", "5. 9. 10. ")]
    [Arguments("<ol start='x'><li>a</li><div></div><li value='y'>b</li></ol>", "1. 2. ")]
    [Arguments("<ol start='2147483647'><li>a</li><li>b</li></ol>", "2147483647. 2147483648. ")]
    public async Task ListItem_HasItsNumber(string html, string expected)
    {
        var markers = new StringBuilder();
        foreach (var segment in HtmlContentParser.Parse(html))
        {
            _ = markers.Append(segment.ListMarker);
        }

        await Assert.That(markers.ToString()).IsEqualTo(expected);
    }

    /// <summary>Checks the old font element sets the font and color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontElement_SetsFontAndColor()
    {
        var named = HtmlContentParser.Parse("<font face=\"'Arial'\" color='#FF0000'>a</font>")[0];
        await Assert.That(named.FontFamily?.Name).IsEqualTo("Arial");
        await Assert.That((named.Foreground as SolidColorBrush)?.Color).IsEqualTo(Colors.Red);

        var plain = HtmlContentParser.Parse("<font color='none at all'>a</font>")[0];
        await Assert.That(plain.FontFamily).IsNull();
        await Assert.That(plain.Foreground).IsNull();
    }

    /// <summary>Checks an empty font name leaves the font alone.</summary>
    /// <param name="html">The document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<font face=''>a</font>")]
    [Arguments("<font face=\"' '\">a</font>")]
    [Arguments("<span style='font-family:'>a</span>")]
    [Arguments("<span style='font-family: , '>a</span>")]
    [Arguments("<span style='font-family:#'>a</span>")]
    [Arguments("<span style='font-family://9.,A'>a</span>")]
    [Arguments("<span style=\"font-family:''\">a</span>")]
    public async Task EmptyFontName_IsLeftOut(string html) => await Assert.That(HtmlContentParser.Parse(html)[0].FontFamily).IsNull();

    /// <summary>Checks page breaks before and after a block, and comments and scripts that are not shown.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">The number of pages that start in it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p style='break-before:page'>a</p>", 1)]
    [Arguments("<p style='page-break-before:always'>a</p>", 1)]
    [Arguments("<p style='break-after:page'>a</p>", 1)]
    [Arguments("<p style='page-break-after:always'>a</p>", 1)]
    [Arguments("<table style='page-break-after:always'><tr><td>a</td></tr></table>", 1)]
    [Arguments("<p style='break-after:column;page-break-after:auto'>a</p>", 0)]
    [Arguments("<!-- page --><script>page()</script><p>a</p>", 0)]
    public async Task PageBreak_StartsAPage(string html, int expected)
    {
        var pages = 0;
        var text = new StringBuilder();
        foreach (var segment in HtmlContentParser.Parse(html))
        {
            pages += segment.BreakPageBefore ? 1 : 0;
            _ = text.Append(segment.Text);
        }

        await Assert.That(pages).IsEqualTo(expected);
        await Assert.That(text.ToString().Trim()).IsEqualTo("a");
    }

    /// <summary>Checks cells below a tall cell move to the next free column.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TallCell_MovesTheCellsBelow()
    {
        var table = HtmlContentParser.Parse("<table width='50%'><tr><td rowspan='3'>a</td><th>b</th></tr><tr><p>x</p><td>c<img src='i'></td></tr></table>")[^1].Table!;
        var last = table.Cells[^1];
        await Assert.That($"{table.RowCount} rows, {table.ColumnCount} columns").IsEqualTo("3 rows, 2 columns");
        await Assert.That($"row {last.Row}, column {last.Column}, length {last.Length}").IsEqualTo("row 1, column 1, length 2");
        await Assert.That(table.Width).IsNull();
    }

    /// <summary>Checks the plain text of a document.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "")]
    [Arguments("  ", "")]
    [Arguments("<p> a <b>b</b></p>", "a b")]
    public async Task PlainText_HasNoTags(string? html, string expected) => await Assert.That(HtmlContentParser.ToPlainText(html)).IsEqualTo(expected);

    /// <summary>Checks each piece starts where the last one ended, and has values the editor knows.</summary>
    /// <param name="segments">The pieces.</param>
    /// <returns>True when all pieces are right.</returns>
    private static bool IsInOrder(IReadOnlyList<TextSegment> segments)
    {
        var offset = 0;
        foreach (var segment in segments)
        {
            if (segment.StartIndex != offset
                || !Enum.IsDefined(segment.ImageAlignment)
                || (segment.ParagraphAlignment is { } alignment && !Enum.IsDefined(alignment))
                || segment.FontSize is <= 0
                || segment.FontFamily is { Name: "" }
                || segment.ListMarker?.StartsWith("-2147483648", StringComparison.Ordinal) == true)
            {
                return false;
            }

            offset = segment.EndIndex;
        }

        return true;
    }
}
