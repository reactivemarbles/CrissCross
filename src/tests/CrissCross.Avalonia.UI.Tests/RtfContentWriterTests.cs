// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks how HTML is written as RTF.</summary>
public sealed class RtfContentWriterTests
{
    /// <summary>The number of documents to write.</summary>
    private const int Iterations = 2_000;

    /// <summary>Checks any document is written or refused, and what is written can be read again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyDocument_IsWrittenOrRefused()
    {
        await Assert.That(RtfDocumentConverter.ToRtf(string.Empty)).StartsWith("{\\rtf1");
        HtmlDocuments.Any.Sample(static html => Write(html) is not { } rtf || RtfDocumentConverter.ToHtml(rtf) is not null, iter: Iterations);
    }

    /// <summary>Checks each kind of formatting has its control words.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">The control words.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<b>a</b>", "\\b a")]
    [Arguments("<em>a</em>", "\\i a")]
    [Arguments("<u>a</u>", "\\ul a")]
    [Arguments("<del>a</del>", "\\strike a")]
    [Arguments("<sup>a</sup>", "\\super a")]
    [Arguments("<sub>a</sub>", "\\sub a")]
    [Arguments("<span style='font-weight:700'>a</span>", "\\b a")]
    [Arguments("<span style='font-weight:400'>a</span>", "\\b0 a")]
    [Arguments("<span style='font-weight:lighter'>a</span>", "\\b0 a")]
    [Arguments("<span style='font-style:italic'>a</span>", "\\i a")]
    [Arguments("<span style='font-style:oblique'>a</span>", "\\i a")]
    [Arguments("<span style='font-style:normal'>a</span>", "\\i0 a")]
    [Arguments("<span style='text-decoration:underline line-through'>a</span>", "\\ul \\strike a")]
    [Arguments("<span style='text-decoration:none'>a</span>", "\\ulnone \\strike0 a")]
    [Arguments("<span style='vertical-align:super'>a</span>", "\\super a")]
    [Arguments("<span style='vertical-align:sub'>a</span>", "\\sub a")]
    [Arguments("<span style='vertical-align:baseline'>a</span>", "\\nosupersub a")]
    [Arguments("<span style='font-size:12pt'>a</span>", "\\fs24 a")]
    [Arguments("<span style='font-size:16px'>a</span>", "\\fs24 a")]
    [Arguments("<font face='Calibri, serif'>a</font>", "\\f1 a")]
    [Arguments("<font face='Arial'>a</font>", "\\f0 a")]
    [Arguments("<font color='red'>a</font><font color='#FF0000'>b</font>", "\\cf1 a}{\\cf1 b")]
    [Arguments("<span style='background:lime'>a</span>", "\\highlight1 a")]
    [Arguments("<p style='text-align:center'>a</p>", "\\pard\\qc a")]
    [Arguments("<p style='text-align:Right'>a</p>", "\\pard\\qr a")]
    [Arguments("<p style='text-align:justify'>a</p>", "\\pard\\qj a")]
    [Arguments("<p style='text-align:left'>a</p>", "\\pard\\ql a")]
    [Arguments("a<br>b", "a\\line b")]
    [Arguments("a\r\n\tb", "a\\line \\tab b")]
    [Arguments("<p style='page-break-before:always'>a</p>", "\\page {\\pard a")]
    [Arguments("<p style='break-after:page'>a</p>", "\\par }\\page ")]
    [Arguments("<table style='page-break-after:always'><tr><td>a</td></tr></table>", "\\pard \\page ")]
    [Arguments("<table><tr></tr></table>a", "\\fs24 a}")]
    [Arguments("<table><tr><td>a<br style='break-before:page'>b</td></tr></table>", "a\\line b")]
    [Arguments("<script>x</script><!-- y -->a", "\\fs24 a}")]
    [Arguments("<a href='h\"x'>a</a>", "HYPERLINK \"h%22x\"}{\\fldrslt a}}")]
    public async Task Formatting_HasItsControlWords(string html, string expected) => await Assert.That(RtfDocumentConverter.ToRtf(html)).Contains(expected);

    /// <summary>Checks list items keep their numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListItem_KeepsItsNumber()
    {
        await Assert.That(RtfDocumentConverter.ToRtf("<ul><li>a</li></ul>")).Contains("\\bullet\\tab a");
        var numbered = RtfDocumentConverter.ToRtf("<ol start='4'><li>a</li><li>b</li></ol>");
        await Assert.That(numbered).Contains("4.\\tab a");
        await Assert.That(numbered).Contains("5.\\tab b");
    }

    /// <summary>Checks pictures keep a size that makes sense.</summary>
    /// <param name="attributes">The attributes of the picture.</param>
    /// <param name="expected">The control words of the picture.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("src='data:image/png;base64,iVBO'", "{\\pict\\pngblip 89504E}")]
    [Arguments("src='data:image/jpeg;base64,/9j/' width='10' height='9pt'", "{\\pict\\jpegblip\\picwgoal150\\pichgoal180 FFD8FF}")]
    [Arguments("src='data:image/jpg;base64,/9j/' style='width:10px;height:0'", "{\\pict\\jpegblip\\picwgoal150 FFD8FF}")]
    public async Task Picture_KeepsItsSize(string attributes, string expected) => await Assert.That(RtfDocumentConverter.ToRtf($"<img {attributes}>")).Contains(expected);

    /// <summary>Checks table columns and borders.</summary>
    /// <param name="table">The start of the table.</param>
    /// <param name="cell">The attributes of its first cell.</param>
    /// <param name="expected">The control words.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<table><colgroup><col width='10'><col width='x'><col width='9'></colgroup>", "", "\\cellx150\\clshdng0\\clvertalt\\clftsWidth3\\clwWidth2000\\cellx2150")]
    [Arguments("<table><colgroup span='1'><template></template><col style='width:3pt'></colgroup>", "", "\\cellx60")]
    [Arguments("<table>", "width='10'", "\\cellx150")]
    [Arguments("<table>", "style='vertical-align:middle'", "\\clvertalc")]
    [Arguments("<table>", "style='vertical-align:bottom'", "\\clvertalb")]
    [Arguments("<table>", "bgcolor='red'", "\\clcbpat1")]
    [Arguments("<table style='border:1px solid red'>", "", "\\clbrdrt\\brdrw15\\brdrs\\brdrcf1")]
    [Arguments("<table style='border:1px solid red'>", "style='border-top:none'", "\\clbrdrt\\brdrnil\\clbrdrb\\brdrw15")]
    [Arguments("<table>", "style='border:2pt double'", "\\clbrdrr\\brdrw40\\brdrdb")]
    [Arguments("<table>", "style='border:dashed'", "\\clbrdrl\\brdrdash")]
    [Arguments("<table>", "style='border-left:dotted'", "\\clbrdrl\\brdrdot")]
    [Arguments("<table>", "style='border-left:groove'", "\\clbrdrl\\clftsWidth3")]
    public async Task Table_HasItsColumnsAndBorders(string table, string cell, string expected) =>
        await Assert.That(RtfDocumentConverter.ToRtf($"{table}<tr><td {cell}>a</td><td>b</td></tr></table>")).Contains(expected);

    /// <summary>Checks content that RTF cannot hold is refused, and left out of the clipboard.</summary>
    /// <param name="html">The document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<video></video>")]
    [Arguments("<svg></svg>")]
    [Arguments("<font color='nonsense'>a</font>")]
    [Arguments("<span style='color:#80FF0000'>a</span>")]
    [Arguments("<img src='data:image/png;base64'>")]
    [Arguments("<img>")]
    public async Task UnsupportedContent_IsRefused(string html)
    {
        await Assert.That(() => RtfDocumentConverter.ToRtf(html)).Throws<NotSupportedException>();
        await Assert.That(RtfDocumentConverter.TryToRtf(html)).IsNull();
    }

    /// <summary>Checks a font name that would end the font table entry is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontNameWithSemicolon_IsRefused() =>
        await Assert.That(static () => RtfDocumentConverter.ToRtf("<font face='a;b'>a</font>")).Throws<FormatException>();

    /// <summary>Writes a document.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The RTF, or null when it was refused. Any other exception escapes.</returns>
    private static string? Write(string html)
    {
        try
        {
            return RtfDocumentConverter.ToRtf(html);
        }
        catch (Exception exception) when (exception is FormatException or NotSupportedException)
        {
            return null;
        }
    }
}
