// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks how tables, lists, images and links are written to Word documents, and which content is refused.</summary>
public sealed class DocxWriterTests
{
    /// <summary>The start of every WordprocessingML element that is kept inside HTML.</summary>
    private const string WordNamespace = "xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"";

    /// <summary>Checks a list starts at its number, and at 1 when Word cannot use the number.</summary>
    /// <param name="start">The start of the list.</param>
    /// <param name="expected">The start in Word.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("0", 0)]
    [Arguments("5", 5)]
    [Arguments("1500", 1500)]
    [Arguments("32767", 32_767)]
    [Arguments("32768", 1)]
    [Arguments("-2", 1)]
    [Arguments("x", 1)]
    public async Task List_StartsAtItsNumber(string start, int expected)
    {
        using var document = Write($"<ol start='{start}'><li>a</li></ol>");
        Level[] levels = [.. document.MainDocumentPart!.NumberingDefinitionsPart!.Numbering!.Descendants<Level>()];
        await Assert.That(levels[0].StartNumberingValue!.Val!.Value).IsEqualTo(expected);
        await Assert.That(FindErrors(document)).IsEmpty();
    }

    /// <summary>Checks each row has every column, where a merged cell reaches down past shorter rows.</summary>
    /// <param name="rows">The rows of the table.</param>
    /// <param name="expected">The cells of each row. A merge starts with an R, and continues with a C.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<tr><td rowspan='3'>a</td><td>b</td></tr><tr><td>c</td></tr><tr><td>d</td></tr>", "R-|C-|C-")]
    [Arguments("<tr><td>a</td><td>b</td><td rowspan='2'>c</td></tr><tr><td>d</td></tr>", "--R|--C")]
    [Arguments("<tr><td rowspan='2' colspan='2'>a</td><td>b</td></tr><tr><td>c</td></tr>", "R-|C-")]
    public async Task MergedCell_ReachesDown(string rows, string expected)
    {
        using var document = Write($"<table>{rows}</table>");
        var text = new StringBuilder();
        foreach (var row in document.MainDocumentPart!.Document!.Body!.Descendants<TableRow>())
        {
            _ = text.Append(text.Length == 0 ? string.Empty : "|");
            foreach (var cell in row.Elements<TableCell>())
            {
                _ = text.Append(DescribeMerge(cell.TableCellProperties?.VerticalMerge));
            }
        }

        await Assert.That(text.ToString()).IsEqualTo(expected);
        await Assert.That(FindErrors(document)).IsEmpty();
    }

    /// <summary>Checks each image type that Word has is kept.</summary>
    /// <param name="type">The type of the image.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("image/png")]
    [Arguments("image/jpeg")]
    [Arguments("image/gif")]
    [Arguments("image/bmp")]
    [Arguments("image/tiff")]
    public async Task Image_KeepsItsType(string type)
    {
        using var document = Write($"<p><img src='data:{type};base64,AQID'></p>");
        ImagePart[] images = [.. document.MainDocumentPart!.ImageParts];
        await Assert.That(images.Length).IsEqualTo(1);
        await Assert.That(images[0].ContentType).IsEqualTo(type);
        await Assert.That(FindErrors(document)).IsEmpty();
    }

    /// <summary>Checks an image that is shown twice is stored once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RepeatedImage_IsStoredOnce()
    {
        using var document = Write("<p><img src='data:image/png;base64,AQID'><img src='data:image/png;base64,AQID'><img src='data:image/png;base64,AQIE'></p>");
        const int differentImages = 2;
        ImagePart[] images = [.. document.MainDocumentPart!.ImageParts];
        await Assert.That(images.Length).IsEqualTo(differentImages);
        await Assert.That(FindErrors(document)).IsEmpty();
    }

    /// <summary>Checks links and page breaks.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">The WordprocessingML.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p><a href='#place'>a</a></p>", "<w:hyperlink w:anchor=\"place\">")]
    [Arguments("<p style='break-before:page'>a</p>", "<w:pageBreakBefore w:val=\"1\" />")]
    [Arguments("<p style='page-break-before:always'>a</p>", "<w:pageBreakBefore w:val=\"1\" />")]
    [Arguments("<p>a<br style='break-before:page'>b</p>", "<w:br w:type=\"page\" />")]
    [Arguments("<p>a<br>b</p>", "<w:br />")]
    [Arguments("loose <b>text</b>", "loose ")]
    public async Task Element_BecomesItsWordForm(string html, string expected)
    {
        using var document = Write(html);
        await Assert.That(document.MainDocumentPart!.Document!.Body!.OuterXml).Contains(expected);
        await Assert.That(FindErrors(document)).IsEmpty();
    }

    /// <summary>Checks an anchor without an address is plain text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnchorWithoutAddress_IsText()
    {
        using var document = Write("<p><a>a</a></p>");
        await Assert.That(document.MainDocumentPart!.Document!.Body!.OuterXml).DoesNotContain("<w:hyperlink");
        await Assert.That(document.MainDocumentPart.Document.Body.InnerText).IsEqualTo("a");
    }

    /// <summary>Checks content that Word cannot hold is refused, not lost.</summary>
    /// <param name="html">The document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p><img src='data:image/webp;base64,AQID'></p>")]
    [Arguments("<p><img src='data:image/png,AQID'></p>")]
    [Arguments("<p><img src='https://example.com/a.png'></p>")]
    [Arguments("<p><img></p>")]
    [Arguments("<video></video>")]
    public async Task UnsupportedContent_IsRefused(string html) => await Assert.That(() => DocxDocumentConverter.ToDocx(html)).Throws<NotSupportedException>();

    /// <summary>Checks lists are refused past the nine levels that Word has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TenthListLevel_IsRefused()
    {
        const int levels = 9;
        using var document = Write(NestList(levels));
        await Assert.That(document.MainDocumentPart!.Document!.Body!.InnerText).IsEqualTo("a");
        await Assert.That(static () => DocxDocumentConverter.ToDocx(NestList(levels + 1))).Throws<NotSupportedException>();
    }

    /// <summary>Checks tables whose cells do not fit together are refused.</summary>
    /// <param name="rows">The rows of the table.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<tr><td>a</td><td rowspan='2'>b</td></tr><tr><td colspan='2'>c</td></tr>")]
    [Arguments("<tr><td rowspan='2'>a</td></tr>")]
    [Arguments("<tr><td colspan='1001'>a</td></tr>")]
    public async Task CellsThatDoNotFit_AreRefused(string rows) =>
        await Assert.That(() => DocxDocumentConverter.ToDocx($"<table>{rows}</table>")).Throws<InvalidDataException>();

    /// <summary>Checks Word markup that was kept in the HTML is refused in the wrong place.</summary>
    /// <param name="html">The document. A zero stands for the kept markup.</param>
    /// <param name="element">The name of the kept element.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p><span data-docx-properties='{0}'>a</span></p>", "pPr")]
    [Arguments("<p>a<template data-docx-xml='{0}'></template></p>", "sectPr")]
    [Arguments("<section data-docx-section-properties='{0}'><p>a</p></section>", "pPr")]
    [Arguments("<p><img src='data:image/png;base64,AQID' data-docx-drawing='{0}'></p>", "pict")]
    [Arguments("<section data-page-padding='1,2,3'><p>a</p></section>", "p")]
    [Arguments("<section data-page-padding='1,2,3,x'><p>a</p></section>", "p")]
    [Arguments("<section data-page-width='100' data-page-height='100'><p>a</p></section><template data-page-region='side'></template>", "p")]
    public async Task MisplacedMarkup_IsRefused(string html, string element)
    {
        var kept = Convert.ToBase64String(Encoding.UTF8.GetBytes($"<w:{element} {WordNamespace}/>"));
        var document = html.Replace("{0}", kept, StringComparison.Ordinal);
        await Assert.That(() => DocxDocumentConverter.ToDocx(document)).Throws<InvalidDataException>();
    }

    /// <summary>Checks an empty page header still has the paragraph that Word needs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyHeader_HasAParagraph()
    {
        using var document = Write("<section data-page-width='400' data-page-height='400'><p>a</p></section><template data-page-region='header' data-page-variant='odd'></template>");
        HeaderPart[] headers = [.. document.MainDocumentPart!.HeaderParts];
        await Assert.That(headers.Length).IsEqualTo(1);
        Paragraph[] paragraphs = [.. headers[0].Header!.Elements<Paragraph>()];
        await Assert.That(paragraphs.Length).IsEqualTo(1);
        await Assert.That(FindErrors(document)).IsEmpty();
    }

    /// <summary>Writes a document, and opens it as Word would.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The Word document.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static WordprocessingDocument Write(string html) => WordprocessingDocument.Open(new MemoryStream(DocxDocumentConverter.ToDocx(html)), false);

    /// <summary>Finds everything Word's schema does not allow.</summary>
    /// <param name="document">The Word document.</param>
    /// <returns>The problems, one on each line.</returns>
    private static string FindErrors(WordprocessingDocument document)
    {
        var text = new StringBuilder();
        foreach (var error in new OpenXmlValidator().Validate(document))
        {
            _ = text.AppendLine(error.Description);
        }

        return text.ToString();
    }

    /// <summary>Describes how a cell is merged with the cells above and below it.</summary>
    /// <param name="merge">The merge, or null when the cell stands alone.</param>
    /// <returns>R where a merge starts, C where it continues, and a dash for a cell that stands alone.</returns>
    private static char DescribeMerge(VerticalMerge? merge)
    {
        if (merge is null)
        {
            return '-';
        }

        return merge.Val?.Value == MergedCellValues.Restart ? 'R' : 'C';
    }

    /// <summary>Creates lists inside lists, with text in the last.</summary>
    /// <param name="levels">The number of lists.</param>
    /// <returns>The HTML.</returns>
    private static string NestList(int levels)
    {
        var text = new StringBuilder();
        for (var i = 0; i < levels; i++)
        {
            _ = text.Append("<ul><li>");
        }

        return text.Append('a').ToString();
    }
}
