// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks edits of a document by the positions of its visible text.</summary>
public sealed class RichTextDocumentTests
{
    /// <summary>The HTML of the document.</summary>
    private const string Html = "ab<strong>cd</strong>ef";

    /// <summary>The visible text of the document.</summary>
    private const string Visible = "abcdef";

    /// <summary>The position of the bold text, and its length.</summary>
    private const int Bold = 2;

    /// <summary>A position past the end.</summary>
    private const int Past = 99;

    /// <summary>Checks edits that change nothing leave the HTML alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyEdits_ChangeNothing()
    {
        var document = Create();
        document.AppendText(string.Empty);
        document.Insert(1, string.Empty);
        document.Delete(0, 0);
        document.Delete(0, -1);
        document.Delete(-1, 1);
        document.Delete(Past, 1);
        await Assert.That(document.ToggleFormatting(0, 0, TextFormatType.Bold)).IsFalse();
        await Assert.That(document.PlainText).IsEqualTo(Html);
    }

    /// <summary>Checks inserted and added HTML goes to its place in the visible text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddedText_GoesToItsPlace()
    {
        var document = Create();
        document.AppendText("<em>g</em>");
        document.Insert(1, "-");
        await Assert.That(document.RenderedText).IsEqualTo("a-bcdefg");
        document.Insert(Past, "!");
        await Assert.That(document.RenderedText).IsEqualTo("a-bcdefg!");
    }

    /// <summary>Checks deleting all the text of a bold part removes its tags as well.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeletedText_TakesItsEmptyTags()
    {
        var document = Create();
        document.Delete(Bold, Bold);
        await Assert.That(document.PlainText).IsEqualTo("abef");
        document.Replace(-1, Past, null);
        await Assert.That(document.PlainText).IsEmpty();
        document.SetText(null);
        await Assert.That(document.Length).IsEqualTo(0);
    }

    /// <summary>Checks a range gives its text and HTML, and nothing outside the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_GivesItsHtml()
    {
        var document = Create();
        await Assert.That(document.GetTextRange(1, Bold)).IsEqualTo("bc");
        await Assert.That(document.GetHtmlRange(Bold, Bold)).Contains("cd");
        await Assert.That(document.GetHtmlRange(0, Visible.Length)).IsEqualTo(Html);
        await Assert.That(document.GetHtmlRange(0, 0)).IsEmpty();
        await Assert.That(document.GetHtmlRange(Past, 1)).IsEmpty();
        await Assert.That(new RichTextDocument().GetHtmlRange(0, 1)).IsEmpty();
    }

    /// <summary>Checks clearing the formatting keeps the text, including characters that HTML reserves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearedFormatting_KeepsTheText()
    {
        var document = Create();
        document.AppendText(" &lt;b&gt; &amp;");
        document.ClearFormatting();
        await Assert.That(document.RenderedText).IsEqualTo($"{Visible} <b> &");
        await Assert.That(document.PlainText).DoesNotContain("<strong>");
    }

    /// <summary>Creates a document with bold text in the middle.</summary>
    /// <returns>The document.</returns>
    private static RichTextDocument Create()
    {
        var document = new RichTextDocument();
        document.SetText(Html);
        return document;
    }
}
