// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.VisualTree;
using CsCheck;
using InnerTextBox = Avalonia.Controls.TextBox;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the selection of an editor that is on the screen, where it is shared with the text box inside it.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxSelectionTests
{
    /// <summary>The text of the document.</summary>
    private const string Words = "one two six";

    /// <summary>The position of the second word.</summary>
    private const int SecondWord = 4;

    /// <summary>The length of the second word.</summary>
    private const int WordLength = 3;

    /// <summary>Checks a command works on the text that code selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Command_WorksOnTheSelectedText()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        editor.Select(SecondWord, WordLength);
        editor.ToggleBold();
        await Assert.That(editor.Html).Contains("<strong>two</strong>");
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((SecondWord, SecondWord + WordLength));
        var inner = FindTextBox(editor);
        await Assert.That((inner.SelectionStart, inner.SelectionEnd)).IsEqualTo((SecondWord, SecondWord + WordLength));
    }

    /// <summary>Checks undo brings back the text and its selection, and select all covers the text box too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Undo_RestoresTheSelection()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var inner = FindTextBox(editor);
        editor.Select(SecondWord, WordLength);
        editor.ReplaceSelection("2");
        await Assert.That((inner.SelectionStart, inner.SelectionEnd)).IsEqualTo((SecondWord + 1, SecondWord + 1));
        editor.Undo();
        await Assert.That(editor.PlainText).IsEqualTo(Words);
        await Assert.That((inner.SelectionStart, inner.SelectionEnd)).IsEqualTo((SecondWord, SecondWord + WordLength));
        editor.SelectAll();
        await Assert.That((inner.SelectionStart, inner.SelectionEnd)).IsEqualTo((0, Words.Length));
    }

    /// <summary>Checks a selection made in the text box reaches the editor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextBoxSelection_ReachesTheEditor()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var inner = FindTextBox(editor);
        inner.SelectionStart = SecondWord;
        inner.SelectionEnd = SecondWord + WordLength;
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((SecondWord, SecondWord + WordLength));
    }

    /// <summary>Checks any run of selections leaves the editor, its selection object and its text box with the last one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySelection_IsTheSameEverywhere()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var inner = FindTextBox(editor);
        var position = Gen.Int[0, Words.Length];
        Gen.Select(position, position).Array[1, 5].Sample(
            ranges =>
            {
                foreach (var (from, to) in ranges)
                {
                    editor.Select(from, to - from);
                }

                var expected = (Math.Min(ranges[^1].Item1, ranges[^1].Item2), Math.Max(ranges[^1].Item1, ranges[^1].Item2));
                return (editor.SelectionStart, editor.SelectionEnd) == expected
                    && (editor.Selection.Start.Offset, editor.Selection.End.Offset) == expected
                    && (inner.SelectionStart, inner.SelectionEnd) == expected
                    && editor.CaretIndex == expected.Item2;
            },
            threads: 1);
        await Assert.That(editor.PlainText).IsEqualTo(Words);
    }

    /// <summary>Creates an editor that holds three words.</summary>
    /// <returns>The editor.</returns>
    private static Editor CreateEditor()
    {
        var editor = new Editor();
        editor.SetPlainText(Words);
        return editor;
    }

    /// <summary>Finds the text box inside an editor.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The text box.</returns>
    /// <exception cref="InvalidOperationException">The editor has no text box.</exception>
    private static InnerTextBox FindTextBox(Editor editor)
    {
        foreach (var visual in editor.GetVisualDescendants())
        {
            if (visual is InnerTextBox inner)
            {
                return inner;
            }
        }

        throw new InvalidOperationException("The editor has no text box.");
    }
}
