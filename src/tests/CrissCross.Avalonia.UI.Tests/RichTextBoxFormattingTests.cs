// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the methods of the editor that format, select and replace its content.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxFormattingTests
{
    /// <summary>The text of the document.</summary>
    private const string Words = "one two six";

    /// <summary>The position of the second word.</summary>
    private const int SecondWord = 4;

    /// <summary>The length of a word.</summary>
    private const int WordLength = 3;

    /// <summary>The font size to set.</summary>
    private const double FontSize = 12.5;

    /// <summary>The methods that format the selection, by name.</summary>
    private static readonly Dictionary<string, Action<Editor>> Formats = new(StringComparer.Ordinal)
    {
        ["italic"] = static editor => editor.ToggleItalic(),
        ["underline"] = static editor => editor.ToggleUnderline(),
        ["strikethrough"] = static editor => editor.ToggleStrikethrough(),
        ["font"] = static editor => editor.SetSelectionFontFamily("Arial"),
        ["size"] = static editor => editor.SetSelectionFontSize(FontSize),
        ["foreground"] = static editor => editor.SetSelectionForeground(Colors.Red),
        ["highlight"] = static editor => editor.SetSelectionHighlight(Colors.Lime),
    };

    /// <summary>Checks a method formats the selected word only.</summary>
    /// <param name="format">The name of the method.</param>
    /// <param name="expected">The HTML of the word.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("italic", "<em>two</em>")]
    [Arguments("underline", "<u>two</u>")]
    [Arguments("strikethrough", "<s>two</s>")]
    [Arguments("font", "<span style=\"font-family:Arial;\">two</span>")]
    [Arguments("size", "<span style=\"font-size:12.5px;\">two</span>")]
    [Arguments("foreground", "<span style=\"color:Red;\">two</span>")]
    [Arguments("highlight", "<span style=\"background-color:Lime;\">two</span>")]
    public async Task Selection_IsFormatted(string format, string expected)
    {
        var editor = CreateEditor();
        editor.Select(SecondWord, WordLength);
        Formats[format](editor);
        await Assert.That(editor.Html).IsEqualTo($"one {expected} six");
    }

    /// <summary>Checks a font size that is not a size is refused.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D)]
    [Arguments(-1D)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    public async Task UnusableSize_IsRefused(double size) =>
        await Assert.That(() => CreateEditor().SetSelectionFontSize(size)).Throws<ArgumentOutOfRangeException>();

    /// <summary>Checks a range is limited to the document.</summary>
    /// <param name="start">The first position.</param>
    /// <param name="length">The number of positions.</param>
    /// <param name="expected">The text that is selected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SecondWord, WordLength, "two")]
    [Arguments(SecondWord, int.MaxValue, "two six")]
    [Arguments(SecondWord, -SecondWord, "one ")]
    [Arguments(SecondWord, int.MinValue, "one ")]
    [Arguments(int.MaxValue, int.MaxValue, "")]
    [Arguments(int.MinValue, WordLength, "one")]
    public async Task Range_StaysInTheDocument(int start, int length, string expected)
    {
        var editor = CreateEditor();
        editor.Select(start, length);
        await Assert.That(editor.SelectedText).IsEqualTo(expected);
    }

    /// <summary>Checks two pointers select the text between them in either order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pointers_SelectTheTextBetweenThem()
    {
        var editor = CreateEditor();
        var first = editor.Document.ContentStart.GetPositionAtOffset(SecondWord)!;
        var last = editor.Document.ContentStart.GetPositionAtOffset(SecondWord + WordLength)!;
        editor.Select(last, first);
        await Assert.That(editor.SelectedText).IsEqualTo("two");
        await Assert.That(() => editor.Select(new FlowDocument().ContentStart, last)).Throws<InvalidOperationException>();
        await Assert.That(() => editor.Select(first, new FlowDocument().ContentStart)).Throws<InvalidOperationException>();
    }

    /// <summary>Checks clearing can be undone, and does nothing when the editor is read only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clear_CanBeUndone()
    {
        var editor = CreateEditor();
        await Assert.That(editor.ShouldSerializeDocument()).IsTrue();
        editor.IsReadOnly = true;
        editor.Clear();
        await Assert.That(editor.PlainText).IsEqualTo(Words);
        editor.IsReadOnly = false;
        editor.Clear();
        await Assert.That(editor.PlainText).IsEmpty();
        await Assert.That(editor.ShouldSerializeDocument()).IsFalse();
        editor.Undo();
        await Assert.That(editor.PlainText).IsEqualTo(Words);
    }

    /// <summary>Checks added text is shown as it is written, and added HTML is read as HTML.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddedContent_GoesToTheEnd()
    {
        var editor = CreateEditor();
        editor.AppendText(" <b>");
        editor.AppendHtml("<b>!</b>");
        await Assert.That(editor.PlainText).IsEqualTo($"{Words} <b>!");
        await Assert.That(editor.Html).EndsWith("&lt;b&gt;<b>!</b>");
    }

    /// <summary>Creates an editor with text.</summary>
    /// <returns>The editor.</returns>
    private static Editor CreateEditor()
    {
        var editor = new Editor();
        editor.SetHtml(Words);
        return editor;
    }
}
