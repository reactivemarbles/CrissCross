// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using RibbonButton = Avalonia.Controls.Button;
using RibbonPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Exercises composed ribbon targeting and structural insertion history.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextEditorRibbonTests
{
    /// <summary>The rendered length of the initial selected word.</summary>
    private const int InitialWordLength = 5;

    /// <summary>The table dimension used by structural tests.</summary>
    private const int TestTableDimension = 2;

    /// <summary>The original read-only fixture.</summary>
    private const string BeforeText = "Before";

    /// <summary>The hyperlink address shared by insertion tests.</summary>
    private const string ExampleAddress = "https://example.com";

    /// <summary>The numbered list opening markup.</summary>
    private const string NumberedListMarkup = "<ol>";

    /// <summary>The attribute that every hyperlink has.</summary>
    private const string LinkMarkup = "href=";

    /// <summary>Paragraph commands preserve table cells when adding lists inside them.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ListsInsideTablePreserveCellStructure()
    {
        var editor = new Editor();
        editor.SetHtml("<table><tr><td style='color:blue'><strong>Cell</strong></td></tr></table>");
        editor.SelectAll();
        editor.ToggleBulletedList();
        await Assert.That(editor.Html).Contains("<table>");
        await Assert.That(editor.Html).Contains("<td");
        await Assert.That(editor.Html).Contains("<ul><li><strong>Cell</strong></li></ul>");
    }

    /// <summary>Paragraph operations preserve rich inline markup and neighboring paragraphs.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ParagraphAlignmentAndListsPreserveRichSource()
    {
        var editor = new Editor();
        editor.SetHtml("<p><strong>First</strong></p><p><em>Second</em></p><p><a href='https://example.com'>Third</a></p>");
        editor.SelectAll();
        editor.SetSelectionParagraphAlignment(TextAlignment.Center);
        await Assert.That(editor.Html).Contains("text-align:center");
        await Assert.That(editor.Html).Contains("<strong>First</strong>");
        editor.SelectAll();
        editor.ToggleBulletedList();
        await Assert.That(editor.Html).Contains("<ul>");
        await Assert.That(editor.Html).Contains("<em>Second</em>");
        editor.SelectAll();
        editor.ToggleNumberedList();
        await Assert.That(editor.Html).Contains(NumberedListMarkup);
        await Assert.That(editor.Html).DoesNotContain("<ul>");
        editor.SelectAll();
        editor.ToggleNumberedList();
        await Assert.That(editor.Html).DoesNotContain("<ol>");
        await Assert.That(editor.Html).Contains(LinkMarkup);
        editor.Undo();
        await Assert.That(editor.Html).Contains(NumberedListMarkup);
    }

    /// <summary>Paragraph formatting only changes paragraphs touched by the selection.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ParagraphFormattingKeepsUnselectedNeighbors()
    {
        var editor = new Editor();
        editor.SetHtml("<p>First</p><p>Second</p>");
        editor.Select(0, "First".Length);
        editor.SetSelectionParagraphAlignment(TextAlignment.Right);
        await Assert.That(editor.Html).Contains("text-align:right");
        await Assert.That(editor.Html).Contains("<p>Second</p>");
        editor.ToggleBulletedList();
        await Assert.That(editor.Html).Contains("<p>Second</p>");
        editor.IsReadOnly = true;
        var before = editor.Html;
        editor.ToggleNumberedList();
        await Assert.That(editor.Html).IsEqualTo(before);
    }

    /// <summary>Hyperlink insertion escapes labels and is reversible.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task HyperlinkInsertionPreservesLabelAndUndo()
    {
        var editor = new Editor();
        editor.SetPlainText("Hello world");
        editor.Select(0, InitialWordLength);
        editor.InsertHyperlink(new("https://example.com/a?b=1&c=2"), "A < B");
        await Assert.That(editor.Html).Contains("&amp;c=2");
        await Assert.That(editor.Html).Contains("A &lt; B");
        await Assert.That(editor.PlainText).Contains("A < B");
        editor.Undo();
        await Assert.That(editor.PlainText).IsEqualTo("Hello world");
    }

    /// <summary>Document elements obey read-only state and preserve history.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task StructuralInsertionsRespectReadOnlyAndUndo()
    {
        var editor = new Editor();
        editor.SetPlainText(BeforeText);
        editor.Select(editor.Document.Length, 0);
        editor.InsertTable(TestTableDimension, TestTableDimension);
        await Assert.That(editor.Html).Contains("<table");
        editor.Undo();
        await Assert.That(editor.PlainText).IsEqualTo(BeforeText);
        editor.IsReadOnly = true;
        editor.InsertTable(1, 1);
        editor.InsertPageBreak();
        editor.InsertHyperlink(new(ExampleAddress));
        await Assert.That(editor.PlainText).IsEqualTo(BeforeText);
    }

    /// <summary>Changing the target routes formatting commands exclusively to the new editor.</summary>
    /// <returns>The assertion task.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>await Assert.That(candidate).IsTypeOf&lt;RibbonButton&gt;()</c> is <see langword="null"/>.</exception>
    [Test]
    public async Task RibbonRetargetsCommandsAndPreservesSelection()
    {
        var first = new Editor();
        var second = new Editor();
        first.SetPlainText("First");
        second.SetPlainText("Second");
        first.SelectAll();
        second.SelectAll();
        var ribbon = new RichTextEditorRibbon { Editor = first };
        ribbon.Editor = second;
        var group = (WrapPanel)((RibbonPanel)ribbon.Content!).Children[0];
        RibbonButton? candidate = null;
        foreach (var child in group.Children)
        {
            if (child is RibbonButton { Content: "Bold" } button)
            {
                candidate = button;
            }
        }

        var bold = await Assert.That(candidate).IsTypeOf<RibbonButton>() ?? throw new InvalidOperationException("The ribbon has no bold button.");
        await Assert.That(bold.Focusable).IsFalse();
        bold.Command!.Execute(null);
        await Assert.That(second.Html).Contains("<strong>");
        await Assert.That(first.Html).DoesNotContain("<strong>");
        await Assert.That(second.HasSelection).IsTrue();
        ribbon.Editor = null;
        group = (WrapPanel)((RibbonPanel)ribbon.Content!).Children[0];
        foreach (var child in group.Children)
        {
            if (child is RibbonButton button)
            {
                await Assert.That(button.IsEnabled).IsFalse();
            }
        }
    }

    /// <summary>The two-editor clipboard workflow retains inserted document markup.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ClipboardTransfersInsertedLinkAndTable()
    {
        var clipboard = new RichTextMemoryClipboardAdapter();
        var source = new Editor { ClipboardAdapter = clipboard };
        var destination = new Editor { ClipboardAdapter = clipboard };
        source.InsertHyperlink(new(ExampleAddress), "Visit");
        source.Select(source.Document.Length, 0);
        source.InsertTable(1, TestTableDimension);
        source.SelectAll();
        source.Copy();
        destination.Paste();
        await Assert.That(destination.Html).Contains(LinkMarkup);
        await Assert.That(destination.Html).Contains("<table");
    }

    /// <summary>Checks each button changes the document.</summary>
    /// <param name="label">The button.</param>
    /// <param name="expected">The HTML it adds.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Align left", "text-align:left")]
    [Arguments("Center", "text-align:center")]
    [Arguments("Align right", "text-align:right")]
    [Arguments("Justify", "text-align:justify")]
    [Arguments("Bullets", "<ul>")]
    [Arguments("Numbering", NumberedListMarkup)]
    [Arguments("Table 3 × 3", "<table")]
    [Arguments("Page break", "break-before")]
    public async Task Button_ChangesTheDocument(string label, string expected)
    {
        var (editor, ribbon) = CreateRibbon();
        using var host = new ControlHost(ribbon);
        Press(ribbon, label);
        await Assert.That(editor.Html).Contains(expected);
    }

    /// <summary>Checks only web and mail addresses become links, and the ribbon says so.</summary>
    /// <param name="address">The address.</param>
    /// <param name="isLink">Whether it becomes a link.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ExampleAddress, true)]
    [Arguments("http://example.com", true)]
    [Arguments("mailto:a@example.com", true)]
    [Arguments("javascript:alert(1)", false)]
    [Arguments("example", false)]
    [Arguments(null, false)]
    public async Task Link_NeedsAWebOrMailAddress(string? address, bool isLink)
    {
        var (editor, ribbon) = CreateRibbon();
        using var host = new ControlHost(ribbon);
        foreach (var visual in ribbon.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.TextBox box)
            {
                box.Text = address;
            }
        }

        Press(ribbon, "Link");
        await Assert.That(editor.Html.Contains(LinkMarkup, StringComparison.Ordinal)).IsEqualTo(isLink);
        await Assert.That(GetStatus(ribbon).Length == 0).IsEqualTo(isLink);
    }

    /// <summary>Checks the buttons follow the editor's read-only state while the ribbon is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadOnlyEditor_DisablesTheButtons()
    {
        var (editor, ribbon) = CreateRibbon();
        var host = new ControlHost(ribbon);
        var button = FindButton(ribbon, "Page break");
        await Assert.That(button.IsEnabled).IsTrue();
        editor.IsReadOnly = true;
        await Assert.That(button.IsEnabled).IsFalse();
        host.Dispose();
        editor.IsReadOnly = false;
        await Assert.That(button.IsEnabled).IsFalse();
    }

    /// <summary>Checks an image takes the place of the selection, with the type of its file.</summary>
    /// <param name="name">The name of the file.</param>
    /// <param name="mime">The type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a.JPG", "image/jpeg")]
    [Arguments("a.jpeg", "image/jpeg")]
    [Arguments("a.gif", "image/gif")]
    [Arguments("a.webp", "image/webp")]
    [Arguments("a.bmp", "image/bmp")]
    [Arguments("a.png", "image/png")]
    [Arguments("a", "image/png")]
    public async Task Image_ReplacesTheSelection(string name, string mime)
    {
        var (editor, ribbon) = CreateRibbon();
        await ribbon.InsertImageAsync(editor, (0, BeforeText.Length), name, static () => Task.FromResult<Stream>(new MemoryStream([1])));
        await Assert.That(editor.Html).Contains($"data:{mime};base64,AQ==");
        await Assert.That(editor.PlainText).DoesNotContain(BeforeText);
    }

    /// <summary>Checks a file that cannot be read is reported, and leaves the document alone.</summary>
    /// <param name="isDenied">Whether the user has no permission to read it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task UnreadableImage_IsReported(bool isDenied)
    {
        var (editor, ribbon) = CreateRibbon();
        Exception problem = isDenied ? new UnauthorizedAccessException("No.") : new IOException("No.");
        await ribbon.InsertImageAsync(editor, (0, 0), "a.png", () => Task.FromException<Stream>(problem));
        await Assert.That(GetStatus(ribbon)).IsEqualTo("The image could not be read: No.");
        await Assert.That(editor.PlainText).IsEqualTo(BeforeText);
    }

    /// <summary>Checks the picture button does nothing when the platform cannot ask for a file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageButton_NeedsAFilePicker()
    {
        var (editor, ribbon) = CreateRibbon();
        using var host = new ControlHost(ribbon);
        Press(ribbon, "Image…");
        await Assert.That(editor.PlainText).IsEqualTo(BeforeText);
        await Assert.That(GetStatus(ribbon)).IsEmpty();
    }

    /// <summary>Checks a picked file replaces the text that was selected when the picker was opened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickedImage_ReplacesTheOldSelection()
    {
        var (editor, ribbon) = CreateRibbon();
        using var host = new ControlHost(ribbon);
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, [1]);
        try
        {
            var file = (await host.Window.StorageProvider.TryGetFileFromPathAsync(path))!;
            await ribbon.InsertPickedImageAsync(editor, static () => Task.FromResult<IReadOnlyList<IStorageFile>>([]));
            await Assert.That(editor.PlainText).IsEqualTo(BeforeText);

            await ribbon.InsertPickedImageAsync(editor, () =>
            {
                editor.Select(0, 0);
                return Task.FromResult<IReadOnlyList<IStorageFile>>([file]);
            });
            await Assert.That(editor.Html).Contains("data:image/png;base64,AQ==");
            await Assert.That(editor.PlainText).DoesNotContain(BeforeText);

            var before = editor.Html;
            await ribbon.InsertPickedImageAsync(editor, () =>
            {
                ribbon.Editor = null;
                return Task.FromResult<IReadOnlyList<IStorageFile>>([file]);
            });
            await Assert.That(editor.Html).IsEqualTo(before);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks an image is left out when the ribbon moves to another editor while the file is read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageForAnotherEditor_IsLeftOut()
    {
        var (editor, ribbon) = CreateRibbon();
        await ribbon.InsertImageAsync(
            editor,
            (0, 0),
            "a.png",
            () =>
            {
                ribbon.Editor = null;
                return Task.FromResult<Stream>(new MemoryStream([1]));
            });
        await Assert.That(editor.PlainText).IsEqualTo(BeforeText);
    }

    /// <summary>Creates a ribbon for an editor with selected text.</summary>
    /// <returns>The editor and its ribbon.</returns>
    private static (Editor Editor, RichTextEditorRibbon Ribbon) CreateRibbon()
    {
        var editor = new Editor();
        editor.SetPlainText(BeforeText);
        editor.SelectAll();
        return (editor, new() { Editor = editor });
    }

    /// <summary>Presses a button of the ribbon.</summary>
    /// <param name="ribbon">The ribbon.</param>
    /// <param name="label">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Press(RichTextEditorRibbon ribbon, string label) => FindButton(ribbon, label).RaiseEvent(new(RibbonButton.ClickEvent));

    /// <summary>Finds a button of the ribbon.</summary>
    /// <param name="ribbon">The ribbon.</param>
    /// <param name="label">The text on the button.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">The ribbon has no such button.</exception>
    private static RibbonButton FindButton(RichTextEditorRibbon ribbon, string label)
    {
        foreach (var visual in ribbon.GetVisualDescendants())
        {
            if (visual is RibbonButton button && label.Equals(button.Content))
            {
                return button;
            }
        }

        throw new InvalidOperationException($"The ribbon has no {label} button.");
    }

    /// <summary>Gets the message below the buttons.</summary>
    /// <param name="ribbon">The ribbon.</param>
    /// <returns>The message.</returns>
    private static string GetStatus(RichTextEditorRibbon ribbon) => ((global::Avalonia.Controls.TextBlock)((RibbonPanel)ribbon.Content!).Children[^1]).Text ?? string.Empty;
}
