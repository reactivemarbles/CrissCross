// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks how a screen reader on Windows moves over, compares and selects the text of the editor.</summary>
public sealed partial class WindowsTextRangeProviderTests
{
    /// <summary>The text of the document. Its words start at 0, 4 and 8.</summary>
    private const string Words = "one two six";

    /// <summary>The position of the second word.</summary>
    private const int SecondWord = 4;

    /// <summary>The end of the second word.</summary>
    private const int SecondWordEnd = 7;

    /// <summary>The position of the third word.</summary>
    private const int ThirdWord = 8;

    /// <summary>A number of units past either end of the document.</summary>
    private const int Beyond = 99;

    /// <summary>Checks a range moves by whole words, and stops at the ends of the document.</summary>
    /// <param name="count">The number of words to move.</param>
    /// <param name="moved">The number of words it moves.</param>
    /// <param name="text">The text it then covers.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 0, "two")]
    [Arguments(1, 1, "six")]
    [Arguments(-1, -1, "one ")]
    [Arguments(Beyond, 1, "six")]
    [Arguments(-Beyond, -1, "one ")]
    public async Task Range_MovesByWholeWords(int count, int moved, string text)
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var range = CreateRange(context, editor, SecondWord, SecondWordEnd);
        await Assert.That(range.Move(WindowsTextUnit.Word, count)).IsEqualTo(moved);
        await Assert.That(range.GetText(-1)).IsEqualTo(text);
    }

    /// <summary>Checks an insertion point stays empty when it moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertionPoint_StaysEmpty()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var range = CreateRange(context, editor, 0, 0);
        await Assert.That(range.Move(WindowsTextUnit.Character, SecondWord)).IsEqualTo(SecondWord);
        await Assert.That(range.GetText(-1)).IsEmpty();
        await Assert.That(range.Compare(CreateRange(context, editor, SecondWord, SecondWord))).IsTrue();
    }

    /// <summary>Checks one end moves alone, and takes the other end with it when they cross.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Endpoint_MovesTheOtherWhenTheyCross()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var range = CreateRange(context, editor, SecondWord, SecondWordEnd);
        await Assert.That(range.MoveEndpointByUnit(WindowsTextPatternRangeEndpoint.End, WindowsTextUnit.Character, 1)).IsEqualTo(1);
        await Assert.That(range.GetText(-1)).IsEqualTo("two ");
        await Assert.That(range.MoveEndpointByUnit(WindowsTextPatternRangeEndpoint.Start, WindowsTextUnit.Document, 1)).IsEqualTo(1);
        await Assert.That(range.Compare(CreateRange(context, editor, Words.Length, Words.Length))).IsTrue();
        range.MoveEndpointByRange(WindowsTextPatternRangeEndpoint.End, CreateRange(context, editor, 0, 1), WindowsTextPatternRangeEndpoint.Start);
        await Assert.That(range.Compare(CreateRange(context, editor, 0, 0))).IsTrue();
    }

    /// <summary>Checks a range grows to the unit around it, and a copy stays where it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Copy_StaysWhenTheRangeGrows()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var range = CreateRange(context, editor, SecondWord, SecondWord + 1);
        var copy = range.Clone();
        range.ExpandToEnclosingUnit(WindowsTextUnit.Document);
        await Assert.That(range.GetText(-1)).IsEqualTo(Words);
        await Assert.That(range.GetText(SecondWord)).IsEqualTo("one ");
        await Assert.That(copy.GetText(-1)).IsEqualTo("t");
        await Assert.That(range.Compare(copy)).IsFalse();
        await Assert.That(copy.CompareEndpoints(WindowsTextPatternRangeEndpoint.End, range, WindowsTextPatternRangeEndpoint.Start)).IsEqualTo(SecondWord + 1);
    }

    /// <summary>Checks text is found from either end, with or without its case.</summary>
    /// <param name="text">The text to find.</param>
    /// <param name="isBackward">Whether to start at the end.</param>
    /// <param name="ignoresCase">Whether case is ignored.</param>
    /// <param name="expected">The position of the text, or null when it is not found.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(" ", false, false, SecondWord - 1)]
    [Arguments(" ", true, false, SecondWordEnd)]
    [Arguments("SIX", false, true, ThirdWord)]
    [Arguments("SIX", false, false, null)]
    public async Task Text_IsFound(string text, bool isBackward, bool ignoresCase, int? expected)
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var document = CreateRange(context, editor, 0, Words.Length);
        var found = document.FindText(text, isBackward, ignoresCase);
        var position = found?.CompareEndpoints(WindowsTextPatternRangeEndpoint.Start, document, WindowsTextPatternRangeEndpoint.Start);
        await Assert.That(position).IsEqualTo(expected);
    }

    /// <summary>Checks a range selects its text. The selection tells Windows about the change, so it needs Windows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [RunOn(TUnit.Core.Enums.OS.Windows)]
    public async Task Select_ReplacesTheSelection()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        CreateRange(context, editor, SecondWord, SecondWordEnd).Select();
        await Assert.That(editor.SelectionStart).IsEqualTo(SecondWord);
        await Assert.That(editor.SelectionEnd).IsEqualTo(SecondWordEnd);
    }

    /// <summary>Checks scrolling to a range keeps the selection, and a second selection is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondSelection_IsRefused()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var range = CreateRange(context, editor, SecondWord, SecondWordEnd);
        range.ScrollIntoView(true);
        await Assert.That(editor.HasSelection).IsFalse();
        await Assert.That(range.AddToSelection).Throws<InvalidOperationException>();
        await Assert.That(range.RemoveFromSelection).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a range of another document and an unknown end are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForeignRange_IsRefused()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var range = CreateRange(context, editor, 0, 1);
        var other = CreateRange(context, CreateEditor(), 0, 1);
        await Assert.That(() => range.Compare(other)).Throws<WindowsAutomationException>();
        await Assert.That(() => range.CompareEndpoints((WindowsTextPatternRangeEndpoint)Beyond, range, WindowsTextPatternRangeEndpoint.Start)).Throws<WindowsAutomationException>();
    }

    /// <summary>Checks a shown range has four numbers for each rectangle, with a real size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownText_HasRectangles()
    {
        const int valuesPerRectangle = 4;
        const int width = 2;
        const int height = 3;
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var rectangles = CreateRange(context, editor, 0, Words.Length).GetBoundingRectangles();
        await Assert.That(rectangles.Length).IsGreaterThanOrEqualTo(valuesPerRectangle);
        await Assert.That(rectangles.Length % valuesPerRectangle).IsEqualTo(0);
        await Assert.That(rectangles[width]).IsGreaterThan(0);
        await Assert.That(rectangles[height]).IsGreaterThan(0);
    }

    /// <summary>Checks a link is a child of the text around it, and encloses its own text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Link_EnclosesItsText()
    {
        var editor = new Editor();
        editor.SetHtml("one <a href='https://example.com'>two</a> six");
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var children = CreateRange(context, editor, 0, editor.Document.Length).GetChildren();
        await Assert.That(children.Length).IsGreaterThan(0);
        var link = (WindowsAutomationNode)CreateRange(context, editor, SecondWord, SecondWordEnd).GetEnclosingElement();
        await Assert.That(link.Peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Hyperlink);
        var outside = (WindowsAutomationNode)CreateRange(context, editor, 0, editor.Document.Length).GetEnclosingElement();
        await Assert.That(outside.Peer.GetAutomationControlType()).IsNotEqualTo(AutomationControlType.Hyperlink);
    }

    /// <summary>Checks the format of text is reported as Windows expects it: sizes in points, and colors as blue, green and red.</summary>
    /// <param name="html">The document.</param>
    /// <param name="attribute">The number Windows gives the format.</param>
    /// <param name="expected">The value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<span style='background:#010203'>a</span>", 40_001, 0x030201)]
    [Arguments("<font face='Arial'>a</font>", 40_005, "Arial")]
    [Arguments("<span style='font-size:16px'>a</span>", 40_006, 12D)]
    [Arguments("<b>a</b>", 40_007, 700)]
    [Arguments("<font color='#010203'>a</font>", 40_008, 0x030201)]
    [Arguments("a", 40_013, false)]
    [Arguments("<i>a</i>", 40_014, true)]
    [Arguments("a", 40_014, false)]
    [Arguments("a", 40_015, false)]
    [Arguments("<s>a</s>", 40_026, 1)]
    [Arguments("a", 40_026, 0)]
    [Arguments("<u>a</u>", 40_030, 1)]
    [Arguments("a", 40_030, 0)]
    [Arguments("<table><tr><td>a</td><td><b>b</b></td></tr></table>", 40_007, 400)]
    public async Task Format_IsReported(string html, int attribute, object expected)
    {
        var editor = new Editor();
        editor.SetHtml(html);
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        await Assert.That(CreateRange(context, editor, 0, 1).GetAttributeValue(attribute)).IsEqualTo(expected);
    }

    /// <summary>Checks an empty document reports the editor's own format.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyDocument_ReportsTheEditorsFormat()
    {
        const int weight = 40_007;
        const int italic = 40_014;
        var editor = new Editor { FontWeight = global::Avalonia.Media.FontWeight.Bold, FontStyle = global::Avalonia.Media.FontStyle.Italic };
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var range = CreateRange(context, editor, 0, 0);
        await Assert.That(range.GetAttributeValue(weight)).IsEqualTo((int)global::Avalonia.Media.FontWeight.Bold);
        await Assert.That(range.GetAttributeValue(italic) is true).IsTrue();
    }

    /// <summary>Checks formatted text is found from either end, as one piece even where another format changes inside it.</summary>
    /// <param name="html">The document.</param>
    /// <param name="isBackward">Whether to start at the end.</param>
    /// <param name="expected">The bold text, or null when there is none.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a<b>b</b>c<b>d</b>e", false, "b")]
    [Arguments("a<b>b</b>c<b>d</b>e", true, "d")]
    [Arguments("a<b>b</b>c<b>d</b>", true, "d")]
    [Arguments("a<b>b<i>c</i></b>d", false, "bc")]
    [Arguments("abc", false, null)]
    public async Task FormattedText_IsFound(string html, bool isBackward, string? expected)
    {
        const int weight = 40_007;
        var editor = new Editor();
        editor.SetHtml(html);
        using var host = new ControlHost(editor);
        using var context = new WindowsAutomationContext(host.Window);
        var document = CreateRange(context, editor, 0, editor.Document.Length);
        await Assert.That(document.FindAttribute(weight, (int)global::Avalonia.Media.FontWeight.Bold, isBackward)?.GetText(-1)).IsEqualTo(expected);
    }

    /// <summary>Creates an editor that holds three words.</summary>
    /// <returns>The editor.</returns>
    private static Editor CreateEditor()
    {
        var editor = new Editor();
        editor.SetPlainText(Words);
        return editor;
    }

    /// <summary>Creates a range of an editor's text.</summary>
    /// <param name="context">The window's automation.</param>
    /// <param name="editor">The editor.</param>
    /// <param name="start">The start of the range.</param>
    /// <param name="end">The end of the range.</param>
    /// <returns>The range.</returns>
    private static WindowsTextRangeProvider CreateRange(WindowsAutomationContext context, Editor editor, int start, int end) =>
        new(context.Node(ControlAutomationPeer.CreatePeerForElement(editor)), start, end);
}
