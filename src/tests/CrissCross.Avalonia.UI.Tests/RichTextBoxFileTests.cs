// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks documents can be saved and loaded again.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxFileTests
{
    /// <summary>The text of the document.</summary>
    private const string Words = "Café plan";

    /// <summary>The document.</summary>
    private const string Content = "<p>Café <strong>plan</strong></p>";

    /// <summary>Checks a document comes back from every format, with its bold text where the format is saved with formatting.</summary>
    /// <param name="format">The format.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(RichTextDataFormat.PlainText)]
    [Arguments(RichTextDataFormat.Html)]
    [Arguments(RichTextDataFormat.Markdown)]
    [Arguments(RichTextDataFormat.Rtf)]
    [Arguments(RichTextDataFormat.Docx)]
    public async Task SavedDocument_CanBeLoaded(RichTextDataFormat format)
    {
        await using var stream = new MemoryStream();
        CreateEditor().Save(stream, format);
        stream.Position = 0;
        var loaded = new RichTextBox();
        loaded.Load(stream, format);
        await Assert.That(loaded.PlainText.Trim()).IsEqualTo(Words);
        var isBold = Array.Exists([.. loaded.Document.Segments], static segment => segment.IsBold && segment.Text == "plan");
        await Assert.That(isBold).IsEqualTo(format is not (RichTextDataFormat.PlainText or RichTextDataFormat.Markdown));
    }

    /// <summary>Checks the encoding asked for is used in both directions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChosenEncoding_IsUsed()
    {
        await using var stream = new MemoryStream();
        var editor = CreateEditor();
        editor.Save(stream, Encoding.Latin1);
        await Assert.That(Encoding.Latin1.GetString(stream.ToArray())).IsEqualTo(editor.Text);
        stream.Position = 0;
        var loaded = new RichTextBox();
        loaded.Load(stream, Encoding.Latin1);
        await Assert.That(loaded.PlainText).IsEqualTo(editor.PlainText);
    }

    /// <summary>Checks UTF-8 is used when no encoding is asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultEncoding_IsUtf8()
    {
        await using var stream = new MemoryStream();
        var editor = CreateEditor();
        editor.Save(stream);
        await Assert.That(Encoding.UTF8.GetString(stream.ToArray())).IsEqualTo(editor.Text);
        stream.Position = 0;
        var loaded = new RichTextBox();
        loaded.Load(stream);
        await Assert.That(loaded.PlainText).IsEqualTo(editor.PlainText);
    }

    /// <summary>Checks an editor with nothing in it saves an empty file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyEditor_SavesNothing()
    {
        await using var stream = new MemoryStream();
        new RichTextBox { Text = null }.Save(stream);
        await Assert.That(stream.Length).IsEqualTo(0);
    }

    /// <summary>Creates an editor with a document.</summary>
    /// <returns>The editor.</returns>
    private static RichTextBox CreateEditor()
    {
        var editor = new RichTextBox();
        editor.SetHtml(Content);
        return editor;
    }
}
