// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using DocumentFormat.OpenXml.Packaging;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks how CSS formatting is written to Word documents.</summary>
public sealed class DocxFormattingTests
{
    /// <summary>Checks the formatting of text and paragraphs.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">The WordprocessingML.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p style='text-align:justify'>a</p>", "<w:jc w:val=\"both\" />")]
    [Arguments("<p style='text-align:Center'>a</p>", "<w:jc w:val=\"center\" />")]
    [Arguments("<p><del>a</del></p>", "<w:strike w:val=\"1\" />")]
    [Arguments("<p><sup>a</sup></p>", "<w:vertAlign w:val=\"superscript\" />")]
    [Arguments("<p><sub>a</sub></p>", "<w:vertAlign w:val=\"subscript\" />")]
    [Arguments("<p><span style='vertical-align:super'>a</span></p>", "<w:vertAlign w:val=\"superscript\" />")]
    [Arguments("<p><span style='vertical-align:sub'>a</span></p>", "<w:vertAlign w:val=\"subscript\" />")]
    [Arguments("<p><span style='vertical-align:top'>a</span></p>", "<w:vertAlign w:val=\"baseline\" />")]
    [Arguments("<p><span style='font-weight:Bold'>a</span></p>", "<w:b w:val=\"1\" />")]
    [Arguments("<p><span style='font-weight:400'>a</span></p>", "<w:b w:val=\"0\" />")]
    [Arguments("<p><span style='font-style:oblique'>a</span></p>", "<w:i w:val=\"1\" />")]
    [Arguments("<p><span style='text-decoration-line:line-through'>a</span></p>", "<w:strike w:val=\"1\" />")]
    [Arguments("<p><span style='font-family:\"Segoe UI\", serif'>a</span></p>", "w:ascii=\"Segoe UI\"")]
    [Arguments("<p><span style='font-size:12px'>a</span></p>", "<w:sz w:val=\"18\" />")]
    [Arguments("<p><span style='background:lime'>a</span></p>", "w:fill=\"00FF00\"")]
    public async Task Text_KeepsItsFormatting(string html, string expected) => await Assert.That(ReadBody(html)).Contains(expected);

    /// <summary>Checks the formatting of tables and cells.</summary>
    /// <param name="table">The style of the table.</param>
    /// <param name="cell">The style of its cell.</param>
    /// <param name="expected">The WordprocessingML.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "vertical-align:middle", "<w:vAlign w:val=\"center\" />")]
    [Arguments("", "vertical-align:bottom", "<w:vAlign w:val=\"bottom\" />")]
    [Arguments("", "background:transparent", "w:fill=\"auto\"")]
    [Arguments("width:auto", "", "<w:tblW w:w=\"0\" w:type=\"auto\" />")]
    [Arguments("width:50%", "", "<w:tblW w:w=\"2500\" w:type=\"pct\" />")]
    [Arguments("", "width:10px", "<w:tcW w:w=\"150\" w:type=\"dxa\" />")]
    [Arguments("padding:2147483647px", "", "<w:right w:w=\"31680\" w:type=\"dxa\" />")]
    [Arguments("", "padding:1px 2px", "<w:left w:w=\"30\" w:type=\"dxa\" />")]
    [Arguments("", "padding:1px 2px 3px", "<w:bottom w:w=\"45\" w:type=\"dxa\" />")]
    [Arguments("", "padding:1px 2px 3px 4px", "<w:left w:w=\"60\" w:type=\"dxa\" />")]
    [Arguments("", "border-top-style:dotted", "<w:top w:val=\"dotted\" />")]
    [Arguments("", "border-width:0", "<w:top w:val=\"nil\" w:sz=\"2\" />")]
    [Arguments("", "border:double rgb(255, 0, 0)", "<w:top w:val=\"double\" w:color=\"FF0000\" w:sz=\"6\" />")]
    [Arguments("", "border:1px ridge", "<w:top w:val=\"outset\" w:color=\"auto\" w:sz=\"6\" />")]
    [Arguments("", "border:1px groove", "<w:top w:val=\"inset\" w:color=\"auto\" w:sz=\"6\" />")]
    public async Task Table_KeepsItsFormatting(string table, string cell, string expected) =>
        await Assert.That(ReadBody($"<table style='{table}'><tr><td style='{cell}'>a</td></tr></table>")).Contains(expected);

    /// <summary>Checks values that Word does not have are left out.</summary>
    /// <param name="html">The document.</param>
    /// <param name="unexpected">The element that would hold the value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<p style='text-align:'>a</p>", "<w:jc")]
    [Arguments("<p style='text-align:middle'>a</p>", "<w:jc")]
    [Arguments("<p><span style='font-family:'>a</span></p>", "<w:rFonts")]
    [Arguments("<p><span style='color:nonsense;background:nonsense'>a</span></p>", "<w:shd")]
    [Arguments("<table><tr><td style='vertical-align:super'>a</td></tr></table>", "<w:vAlign")]
    [Arguments("<table><tr><td style='background:#80FF0000'>a</td></tr></table>", "<w:shd")]
    [Arguments("<table><tr><td style='padding:1px 2px 3px 4px 5px'>a</td></tr></table>", "<w:tcMar")]
    [Arguments("<table><tr><td style='width:x%'>a</td></tr></table>", "w:type=\"pct\"")]
    public async Task UnknownValue_IsLeftOut(string html, string unexpected) => await Assert.That(ReadBody(html)).DoesNotContain(unexpected);

    /// <summary>Checks a font size that Word cannot hold is refused.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("0")]
    [Arguments("NaN")]
    [Arguments("10001pt")]
    public async Task FontSizeOutOfRange_IsRefused(string size) =>
        await Assert.That(() => DocxDocumentConverter.ToDocx($"<p><span style='font-size:{size}'>a</span></p>")).Throws<NotSupportedException>();

    /// <summary>Writes a document, and reads the body that Word would open.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The WordprocessingML of the body.</returns>
    private static string ReadBody(string html)
    {
        using var stream = new MemoryStream(DocxDocumentConverter.ToDocx(html));
        using var document = WordprocessingDocument.Open(stream, false);
        return document.MainDocumentPart!.Document!.Body!.OuterXml;
    }
}
