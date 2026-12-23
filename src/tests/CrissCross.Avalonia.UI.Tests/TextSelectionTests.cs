// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the selection object of an editor.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class TextSelectionTests
{
    /// <summary>The text of the document.</summary>
    private const string Words = "one two";

    /// <summary>The position of the second word.</summary>
    private const int SecondWord = 4;

    /// <summary>Checks a selection can be made in either direction, and gives its text and range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Selection_GivesItsTextInEitherDirection()
    {
        var editor = new Editor { Text = Words };
        var selection = editor.Selection;
        await Assert.That(selection.IsEmpty).IsTrue();
        await Assert.That(selection.Document).IsSameReferenceAs(editor.Document);

        selection.Select(editor.Document.ContentEnd, editor.Document.GetTextPointer(SecondWord));
        await Assert.That(selection.Text).IsEqualTo("two");
        await Assert.That(selection.GetRange()).IsEqualTo((SecondWord, Words.Length - SecondWord));
        await Assert.That(selection.Length).IsEqualTo(Words.Length - SecondWord);

        selection.SelectAll();
        await Assert.That(selection.Text).IsEqualTo(Words);
        selection.Clear();
        await Assert.That(selection.IsEmpty).IsTrue();
    }

    /// <summary>Checks formatting changes the selected text only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Formatting_ChangesTheSelectedText()
    {
        var editor = new Editor { Text = Words };
        editor.Selection.ApplyFormatting(TextFormatType.Bold);
        await Assert.That(editor.Document.Text).IsEqualTo(Words);

        editor.Selection.Select(editor.Document.GetTextPointer(SecondWord), editor.Document.ContentEnd);
        editor.Selection.ApplyFormatting(TextFormatType.Bold);
        await Assert.That(editor.Document.Text).IsEqualTo("one <strong>two</strong>");
    }

    /// <summary>Checks positions from another document are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherDocuments_AreRefused()
    {
        var editor = new Editor { Text = Words };
        var other = new FlowDocument();
        await Assert.That(() => editor.Selection.Select(other.ContentStart, other.ContentEnd)).Throws<InvalidOperationException>();
        await Assert.That(() => editor.Selection.Select(editor.Document.ContentStart, null!)).Throws<ArgumentNullException>();
    }
}
