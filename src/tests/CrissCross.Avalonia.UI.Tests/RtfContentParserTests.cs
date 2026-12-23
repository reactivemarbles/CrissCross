// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using AngleSharp.Html.Parser;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks what each RTF control word does, and which documents are refused.</summary>
public sealed class RtfContentParserTests
{
    /// <summary>Checks a control word sets a style, and its off form clears it.</summary>
    /// <param name="control">The control words before the text.</param>
    /// <param name="style">The style expected on the text.</param>
    /// <param name="isPresent">Whether the style is expected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("\\b", "font-weight:bold", true)]
    [Arguments("\\b\\b0", "font-weight:bold", false)]
    [Arguments("\\i", "font-style:italic", true)]
    [Arguments("\\i\\i0", "font-style:italic", false)]
    [Arguments("\\ul", "text-decoration:underline", true)]
    [Arguments("\\ul\\ulnone", "text-decoration", false)]
    [Arguments("\\strike", "text-decoration:line-through", true)]
    [Arguments("\\super", "vertical-align:super", true)]
    [Arguments("\\sub", "vertical-align:sub", true)]
    [Arguments("\\super\\nosupersub", "vertical-align", false)]
    [Arguments("\\fs", "font-size:12pt", true)]
    [Arguments("\\fs25", "font-size:12.5pt", true)]
    [Arguments("\\f1", "font-family:'It\\'s'", true)]
    [Arguments("\\f1\\f", "font-family:'Calibri'", true)]
    [Arguments("\\f7", "font-family", false)]
    [Arguments("\\cf1", ";color:#FF0A00", true)]
    [Arguments("\\cf1\\cf", ";color", false)]
    [Arguments("\\cf9", ";color", false)]
    [Arguments("\\cf-1", ";color", false)]
    [Arguments("\\highlight1", "background-color:#FF0A00", true)]
    [Arguments("\\cb1\\cb", "background-color", false)]
    [Arguments("\\b\\cf1\\plain", "font-weight:bold", false)]
    public async Task ControlWord_SetsTheStyle(string control, string style, bool isPresent)
    {
        const string tables = "\\deff0{\\fonttbl\\f9{\\f0 Calibri;}{\\f1 It's;}}{\\colortbl;\\red300\\green10\\blue;}";
        var document = await new HtmlParser().ParseDocumentAsync(Read($"{tables}{control} text"));
        var spans = document.QuerySelectorAll("span");
        await Assert.That(spans[^1].TextContent).IsEqualTo("text");
        await Assert.That(spans[^1].GetAttribute(nameof(style))!.Contains(style, StringComparison.Ordinal)).IsEqualTo(isPresent);
    }

    /// <summary>Checks the paragraph controls set the alignment, and a new paragraph definition resets it.</summary>
    /// <param name="control">The control words before the text.</param>
    /// <param name="alignment">The alignment expected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("\\qc", "center")]
    [Arguments("\\qr", "right")]
    [Arguments("\\qj", "justify")]
    [Arguments("\\qr\\ql", "left")]
    [Arguments("\\qr\\pard", "left")]
    public async Task AlignmentControl_AlignsTheParagraph(string control, string alignment)
    {
        var html = Read($"{control} text\\par");
        await Assert.That(html).Contains($"<p style=\"text-align:{alignment};");
    }

    /// <summary>Checks escapes, symbols and replacement text give the right characters.</summary>
    /// <param name="content">The RTF between the document's braces.</param>
    /// <param name="text">The text expected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a\\~b\\_c\\-d", "a\u00a0b\u2011c\u00add")]
    [Arguments("\\lquote a\\rquote\\ldblquote b\\rdblquote\\bullet\\emdash\\endash", "‘a’“b”•—–")]
    [Arguments("\\'80\\'e9\\'41", "€éA")]
    [Arguments("\\\\\\{\\}", "\\{}")]
    [Arguments("\\u937 ?b", "Ωb")]
    [Arguments("\\uc2\\u937 ??b", "Ωb")]
    [Arguments("\\uc0\\u937 b", "Ωb")]
    [Arguments("\\u937\\~b", "Ωb")]
    [Arguments("\\u937\\'3fb", "Ωb")]
    [Arguments("\\u-10179?\\u-8704?", "😀")]
    [Arguments("a{\\*\\unknown hidden}b{\\info hidden}c{\\nonesttables hidden}d", "abcd")]
    [Arguments("one\r\ntwo", "onetwo")]
    public async Task Escape_GivesTheCharacter(string content, string text)
    {
        var document = await new HtmlParser().ParseDocumentAsync(Read($" {content}"));
        await Assert.That(document.Body!.TextContent).IsEqualTo(text);
    }

    /// <summary>Checks a backslash before a line break ends the paragraph, as TextEdit on macOS writes it.</summary>
    /// <param name="lineBreak">The line break.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("\n")]
    [Arguments("\r")]
    [Arguments("\r\n")]
    public async Task EscapedLineBreak_EndsTheParagraph(string lineBreak)
    {
        var document = await new HtmlParser().ParseDocumentAsync(Read($" one\\{lineBreak}two\\par"));
        var paragraphs = document.QuerySelectorAll("p");
        await Assert.That(paragraphs.Length).IsEqualTo(1 + 1);
        await Assert.That(paragraphs[0].TextContent).IsEqualTo("one");
        await Assert.That(paragraphs[1].TextContent).IsEqualTo("two");
    }

    /// <summary>Checks a font table without inner groups is read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlatFontTable_NamesTheFonts()
    {
        var html = Read("{\\fonttbl\\f0\\fswiss Helvetica;\\f1\\froman Times New Roman;}\\f0 a\\f1 b");
        await Assert.That(html).Contains("<span style=\"font-family:&#39;Helvetica&#39;;font-size:12pt;\">a<");
        await Assert.That(html).Contains("<span style=\"font-family:&#39;Times New Roman&#39;;font-size:12pt;\">b<");
    }

    /// <summary>Checks links are read with and without quotes, and without a result.</summary>
    /// <param name="field">The parts of the field.</param>
    /// <param name="address">The address expected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("{\\fldinst HYPERLINK https://a.test/}{\\fldrslt go}", "https://a.test/")]
    [Arguments("{\\fldinst HYPERLINK \"https://a.test/\" \\\\o \"tip\"}{\\fldrslt go}", "https://a.test/")]
    [Arguments("{\\fldinst HYPERLINK \"https://a.test/}", "https://a.test/")]
    [Arguments("{\\fldinst HYPERLINK \"https://a.test/\\uc-1\\u233 x\"}", "https://a.test/éx")]
    [Arguments("{\\fldinst {\\uc1 HYPERLINK \"https://a.test/\\u233?\"}{\\*\\x hidden}}{\\fldrslt go}", "https://a.test/é")]
    public async Task HyperlinkField_KeepsTheAddress(string field, string address)
    {
        var document = await new HtmlParser().ParseDocumentAsync(Read($"{{\\field{field}}}"));
        await Assert.That(document.QuerySelector("a")!.GetAttribute("href")).IsEqualTo(address);
    }

    /// <summary>Checks documents that are damaged are refused.</summary>
    /// <param name="rtf">The document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("text")]
    [Arguments("{\\rtf1} more")]
    [Arguments("{\\rtf1\\")]
    [Arguments("{\\rtf1\\'4")]
    [Arguments("{\\rtf1\\'zz}")]
    [Arguments("{\\rtf1\\fs99999999999 a}")]
    [Arguments("{\\rtf1{\\pict\\pngblip\\bin9 abc}}")]
    [Arguments("{\\rtf1{\\pict\\pngblip\\bin abc}}")]
    [Arguments("{\\rtf1{\\pict\\pngblip abc}}")]
    [Arguments("{\\rtf1\\u-10179?}")]
    [Arguments("{\\rtf1\\u-10179?a}")]
    [Arguments("{\\rtf1\\u-10179?\\u-10179?}")]
    [Arguments("{\\rtf1\\u-10179?\\u937?}")]
    [Arguments("{\\rtf1\\u-8704?}")]
    public async Task DamagedDocument_IsRefused(string rtf) =>
        await Assert.That(() => RtfDocumentConverter.ToHtml(rtf)).Throws<FormatException>();

    /// <summary>Checks groups can be nested, but not without limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Groups_HaveADepthLimit()
    {
        const int deepest = 128;
        await Assert.That(Read(Nest(deepest))).Contains(">a<");
        await Assert.That(static () => Read(Nest(deepest + 1))).Throws<FormatException>();
    }

    /// <summary>Checks content the editor cannot show is refused rather than lost.</summary>
    /// <param name="content">The RTF between the document's braces.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("\\ansicpg932 a")]
    [Arguments("{\\pict\\wmetafile8 00}")]
    [Arguments("{\\field{\\fldinst PAGE}{\\fldrslt 1}}")]
    [Arguments("{\\field{\\fldrslt 1}}")]
    [Arguments("{\\footnote note}")]
    public async Task UnsupportedContent_IsRefused(string content) =>
        await Assert.That(() => Read(content)).Throws<NotSupportedException>();

    /// <summary>Reads content as a whole document.</summary>
    /// <param name="content">The RTF between the document's braces.</param>
    /// <returns>The HTML.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string Read(string content) => RtfDocumentConverter.ToHtml($"{{\\rtf1{content}}}");

    /// <summary>Puts a letter inside nested groups.</summary>
    /// <param name="depth">The number of groups.</param>
    /// <returns>The RTF.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string Nest(int depth) => $"{new string('{', depth)}a{new string('}', depth)}";
}
