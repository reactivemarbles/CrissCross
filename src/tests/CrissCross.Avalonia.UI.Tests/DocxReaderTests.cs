// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks how WordprocessingML is read into HTML.</summary>
public sealed class DocxReaderTests
{
    /// <summary>The properties of a cell with one border.</summary>
    private const string LeftBorder = "<w:tcBorders><w:left w:val='dashed' w:sz='6' w:color='0000FF'/></w:tcBorders>";

    /// <summary>Checks the formatting of a piece of text.</summary>
    /// <param name="properties">The run properties.</param>
    /// <param name="expected">The CSS.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<w:strike/>", "text-decoration:line-through;")]
    [Arguments("<w:dstrike/>", "text-decoration:line-through;")]
    [Arguments("<w:u w:val='wave'/><w:strike/>", "text-decoration:underline line-through;")]
    [Arguments("<w:vertAlign w:val='superscript'/>", "vertical-align:super;")]
    [Arguments("<w:vertAlign w:val='subscript'/>", "vertical-align:sub;")]
    [Arguments("<w:vertAlign w:val='baseline'/>", "vertical-align:baseline;")]
    [Arguments("<w:color w:val='FF0000'/>", "color:#FF0000;")]
    [Arguments("<w:shd w:val='clear' w:fill='00FF00'/>", "background-color:#00FF00;")]
    [Arguments("<w:highlight w:val='yellow'/>", "background-color:yellow;")]
    [Arguments("<w:highlight w:val='green'/>", "background-color:#00FF00;")]
    [Arguments("<w:highlight w:val='darkBlue'/>", "background-color:#000080;")]
    [Arguments("<w:highlight w:val='darkCyan'/>", "background-color:#008080;")]
    [Arguments("<w:highlight w:val='darkGreen'/>", "background-color:#008000;")]
    [Arguments("<w:highlight w:val='darkMagenta'/>", "background-color:#800080;")]
    [Arguments("<w:highlight w:val='darkRed'/>", "background-color:#800000;")]
    [Arguments("<w:highlight w:val='darkYellow'/>", "background-color:#808000;")]
    [Arguments("<w:highlight w:val='darkGray'/>", "background-color:#808080;")]
    [Arguments("<w:highlight w:val='lightGray'/>", "background-color:#C0C0C0;")]
    public async Task Run_KeepsItsFormatting(string properties, string expected) =>
        await Assert.That(Read($"<w:p><w:r><w:rPr>{properties}</w:rPr><w:t>a</w:t></w:r></w:p>")).Contains(expected);

    /// <summary>Checks automatic colors and formatting that is turned off add no CSS.</summary>
    /// <param name="properties">The run properties.</param>
    /// <param name="unexpected">The CSS property that must be missing.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<w:color w:val='auto'/>", "color:")]
    [Arguments("<w:shd w:val='clear' w:fill='auto'/>", "background-color:")]
    [Arguments("<w:highlight w:val='none'/>", "background-color:")]
    [Arguments("<w:u w:val='none'/><w:strike w:val='0'/>", "text-decoration:")]
    public async Task AutomaticFormatting_AddsNothing(string properties, string unexpected) =>
        await Assert.That(Read($"<w:p><w:r><w:rPr>{properties}</w:rPr><w:t>a</w:t></w:r></w:p>")).DoesNotContain(unexpected);

    /// <summary>Checks the formatting of a table cell.</summary>
    /// <param name="properties">The cell properties.</param>
    /// <param name="expected">The CSS.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<w:shd w:val='clear' w:fill='00FF00'/>", "style=\"background-color:#00FF00;\"")]
    [Arguments("<w:shd w:val='clear' w:fill='auto'/>", "style=\"background-color:transparent;\"")]
    [Arguments("<w:tcW w:w='150' w:type='dxa'/>", "style=\"width:10px;\"")]
    [Arguments("<w:tcW w:w='2500' w:type='pct'/>", "style=\"width:50%;\"")]
    [Arguments("<w:vAlign w:val='center'/>", "style=\"vertical-align:middle;\"")]
    [Arguments("<w:vAlign w:val='bottom'/>", "style=\"vertical-align:bottom;\"")]
    [Arguments("<w:tcMar><w:top w:w='15' w:type='dxa'/><w:left w:w='30' w:type='dxa'/></w:tcMar>", "style=\"padding:1px 0px 0px 2px;\"")]
    [Arguments("<w:tcMar><w:start w:w='30' w:type='dxa'/><w:end w:w='45' w:type='dxa'/></w:tcMar>", "style=\"padding:0px 3px 0px 2px;\"")]
    [Arguments("<w:tcBorders><w:top w:val='dotted' w:sz='12' w:color='FF0000'/></w:tcBorders>", "style=\"border-width:2px 0px 0px 0px;border-top:2px dotted #FF0000;\"")]
    [Arguments("<w:tcBorders><w:start w:val='dashed'/><w:end w:val='nil'/></w:tcBorders>", "border-right:none;border-left:1px dashed #000000;")]
    public async Task Cell_KeepsItsFormatting(string properties, string expected) => await Assert.That(ReadCell(properties)).Contains(expected);

    /// <summary>Checks each Word border becomes the nearest CSS border.</summary>
    /// <param name="border">The Word border.</param>
    /// <param name="expected">The CSS border.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("single", "solid")]
    [Arguments("double", "double")]
    [Arguments("dashSmallGap", "dashed")]
    [Arguments("dotted", "dotted")]
    [Arguments("threeDEngrave", "inset")]
    [Arguments("threeDEmboss", "outset")]
    public async Task EqualBorders_AreOneDeclaration(string border, string expected)
    {
        var value = $"w:val='{border}' w:sz='6' w:color='auto'";
        await Assert.That(ReadCell($"<w:tcBorders><w:top {value}/><w:left {value}/><w:bottom {value}/><w:right {value}/></w:tcBorders>"))
            .Contains($"style=\"border:1px {expected} #000000;\"");
    }

    /// <summary>Checks automatic sizes and containers without sides add no CSS.</summary>
    /// <param name="properties">The cell properties.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("<w:tcW w:w='0' w:type='auto'/>")]
    [Arguments("<w:tcW w:type='dxa'/>")]
    [Arguments("<w:tcBorders/>")]
    public async Task AutomaticCell_AddsNothing(string properties) => await Assert.That(ReadCell(properties)).DoesNotContain("data-docx-table-css");

    /// <summary>Checks an edited side replaces the start or end side that Word wrote.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditedSide_ReplacesTheStart()
    {
        var html = ReadCell("<w:tcBorders><w:start w:val='dashed' w:sz='6' w:color='auto'/></w:tcBorders><w:tcMar><w:start w:w='30' w:type='dxa'/></w:tcMar>");
        const string Original = " style=\"padding:0px 0px 0px 2px;border-width:0px 0px 0px 1px;border-left:1px dashed #000000;\"";
        await Assert.That(html).Contains(Original);
        var edited = html.Replace(Original, " style=\"padding:0 0 0 4px;border-width:0 0 0 2px;border-left:2px dotted #000000\"", StringComparison.Ordinal);
        var body = ReadBody(DocxDocumentConverter.ToDocx(edited));
        await Assert.That(body).Contains("<w:start w:val=\"dotted\" w:color=\"000000\" w:sz=\"12\" />");
        await Assert.That(body).Contains("<w:left w:w=\"60\" w:type=\"dxa\" />");
        await Assert.That(body).DoesNotContain("<w:start w:w=");
    }

    /// <summary>Checks formatting that is removed from a cell is removed from the Word document, and the rest is kept.</summary>
    /// <param name="properties">The cell properties that Word wrote.</param>
    /// <param name="style">The style after the edit.</param>
    /// <param name="expected">The WordprocessingML to find.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<w:shd w:val='clear' w:fill='00FF00'/>", "", "<w:shd w:val=\"clear\" w:fill=\"auto\" />")]
    [Arguments("<w:shd w:val='clear' w:fill='00FF00'/>", "background:red", "<w:shd w:val=\"clear\" w:fill=\"FF0000\" />")]
    [Arguments("<w:tcW w:w='150' w:type='dxa'/>", "", "<w:tcW w:w=\"0\" w:type=\"auto\" />")]
    [Arguments("<w:vAlign w:val='center'/>", "", "<w:vAlign w:val=\"top\" />")]
    [Arguments("<w:tcMar><w:left w:w='30' w:type='dxa'/></w:tcMar>", "", "<w:left w:w=\"0\" w:type=\"dxa\" />")]
    [Arguments("<w:tcMar><w:left w:w='30' w:type='dxa'/></w:tcMar>", "padding-left:4px", "<w:left w:w=\"60\" w:type=\"dxa\" />")]
    [Arguments(LeftBorder, "", "<w:left w:val=\"nil\"")]
    [Arguments(LeftBorder, "border-left:1px dashed #0000FF", "<w:left w:val=\"dashed\" w:color=\"0000FF\" w:sz=\"6\" />")]
    [Arguments(LeftBorder, "border-width:0px 0px 0px 1px", "<w:left w:val=\"nil\"")]
    [Arguments(LeftBorder, "border:2px solid red", "<w:left w:val=\"single\" w:color=\"FF0000\" w:sz=\"12\" />")]
    public async Task RemovedFormatting_IsRemovedFromTheCell(string properties, string style, string expected)
    {
        const string Attribute = " style=\"";
        var html = ReadCell(properties);
        var start = html.IndexOf(Attribute, StringComparison.Ordinal);
        var end = html.IndexOf('"', start + Attribute.Length);
        await Assert.That(ReadBody(DocxDocumentConverter.ToDocx($"{html[..start]}{Attribute}{style}{html[end..]}"))).Contains(expected);
    }

    /// <summary>Checks page numbers become fields that keep the last number shown.</summary>
    /// <param name="content">The content of the paragraph.</param>
    /// <param name="expected">The field.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<w:fldSimple w:instr=' page \\* MERGEFORMAT '><w:r><w:t>3</w:t></w:r></w:fldSimple>", "<span data-page-field=\"PAGE\">3</span>")]
    [Arguments(
        "<w:r><w:fldChar w:fldCharType='begin'/></w:r><w:r><w:instrText>NUM</w:instrText></w:r><!-- split --><w:r><w:instrText>PAGES</w:instrText></w:r>"
            + "<w:r><w:fldChar w:fldCharType='separate'/></w:r><w:r><w:t>12</w:t></w:r><w:r><w:fldChar w:fldCharType='end'/></w:r>",
        "<span data-page-field=\"NUMPAGES\">12</span>")]
    public async Task PageNumber_BecomesAField(string content, string expected) => await Assert.That(Read($"<w:p>{content}</w:p>")).Contains(expected);

    /// <summary>Checks other simple fields are kept for the next export.</summary>
    /// <param name="instruction">The instruction of the field.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("DATE")]
    [Arguments(" ")]
    public async Task OtherSimpleField_SurvivesExport(string instruction)
    {
        var html = Read($"<w:p><w:fldSimple w:instr='{instruction}'><w:r><w:t>shown</w:t></w:r></w:fldSimple></w:p>");
        await Assert.That(html).DoesNotContain("data-page-field");
        await Assert.That(ReadBody(DocxDocumentConverter.ToDocx(html))).Contains($"w:instr=\"{instruction}\"><w:r><w:t>shown</w:t></w:r></w:fldSimple>");
    }

    /// <summary>Checks double strikethrough is kept in its place, and is removed with the CSS.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DoubleStrikethrough_IsKeptOrRemoved()
    {
        var html = Read("<w:p><w:r><w:rPr><w:dstrike/><w:color w:val='FF0000'/></w:rPr><w:t>a</w:t></w:r></w:p>");
        await Assert.That(ReadBody(DocxDocumentConverter.ToDocx(html))).Contains("<w:dstrike /><w:color");
        var plain = html.Replace("text-decoration:line-through", "text-decoration:none", StringComparison.Ordinal);
        await Assert.That(ReadBody(DocxDocumentConverter.ToDocx(plain))).DoesNotContain("dstrike");
    }

    /// <summary>Checks other fields, and fields that are nested or never end, keep their text.</summary>
    /// <param name="content">The content of the paragraph.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<w:r><w:fldChar w:fldCharType='begin'/></w:r><w:r><w:instrText>PAGE</w:instrText></w:r><w:r><w:t>shown</w:t></w:r>")]
    [Arguments("<w:r><w:fldChar w:fldCharType='begin'/></w:r><w:r><w:fldChar w:fldCharType='begin'/></w:r><w:r><w:t>shown</w:t></w:r>")]
    [Arguments(
        "<w:r><w:fldChar w:fldCharType='begin'/></w:r><w:r><w:instrText>DATE</w:instrText></w:r><w:r><w:fldChar w:fldCharType='separate'/></w:r>"
            + "<w:r><w:t>shown</w:t></w:r><w:r><w:fldChar w:fldCharType='end'/></w:r>")]
    public async Task OtherField_KeepsItsText(string content)
    {
        var html = Read($"<w:p>{content}</w:p>");
        await Assert.That(html).Contains("shown");
        await Assert.That(html).DoesNotContain("data-page-field");
    }

    /// <summary>Checks a paragraph's alignment, and tabs and breaks in its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paragraph_KeepsAlignmentTabsAndBreaks()
    {
        var html = Read("<w:p><w:pPr><w:jc w:val='both'/></w:pPr><w:r><w:tab/><w:t>a</w:t><w:cr/><w:br w:type='page'/></w:r></w:p>");
        await Assert.That(html).Contains("text-align:justify;");
        await Assert.That(html).Contains("&#9;a<br><br style=\"break-before:page\" data-docx-break=\"page\">");
    }

    /// <summary>Reads a table with one cell.</summary>
    /// <param name="properties">The cell properties.</param>
    /// <returns>The HTML.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ReadCell(string properties) => Read($"<w:tbl><w:tr><w:tc><w:tcPr>{properties}</w:tcPr><w:p/></w:tc></w:tr></w:tbl>");

    /// <summary>Opens a Word document.</summary>
    /// <param name="package">The document.</param>
    /// <returns>The WordprocessingML of the body.</returns>
    private static string ReadBody(byte[] package)
    {
        using var stream = new MemoryStream(package);
        using var document = WordprocessingDocument.Open(stream, false);
        return document.MainDocumentPart!.Document!.Body!.OuterXml;
    }

    /// <summary>Makes a Word document and reads it.</summary>
    /// <param name="body">The WordprocessingML of the body.</param>
    /// <returns>The HTML.</returns>
    private static string Read(string body)
    {
        using var stream = new MemoryStream();
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var xml = $"<w:document xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'><w:body>{body}</w:body></w:document>";
            document.AddMainDocumentPart().Document = new(xml);
        }

        return DocxDocumentConverter.ToHtml(stream.ToArray());
    }
}
