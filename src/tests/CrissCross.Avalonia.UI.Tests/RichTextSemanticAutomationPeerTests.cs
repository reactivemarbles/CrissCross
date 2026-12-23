// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks what a screen reader is told about the parts of a document.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextSemanticAutomationPeerTests
{
    /// <summary>A document with text, a link, two pictures and a table.</summary>
    private const string Html =
        "one <a href=\"https://example.com/\">link</a><img src=\"a.png\" alt=\"A cat\"><img src=\"b.png\">"
        + "<table><tr><td colspan=\"2\">top</td></tr><tr><td>left</td><td>right</td></tr></table>";

    /// <summary>The position of the link in the list of parts.</summary>
    private const int Link = 1;

    /// <summary>Checks the kind and name of each part, in reading order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parts_AreNamedInReadingOrder()
    {
        var parts = CreateParts(new());
        List<(AutomationControlType, string)> described = [];
        foreach (var part in parts)
        {
            described.Add((part.GetAutomationControlType(), part.GetName()));
            await Assert.That(part.GetClassName()).IsEqualTo("RichTextDocumentElement");
            await Assert.That(part.GetAutomationId()).StartsWith($"RichText-{part.GetAutomationControlType()}-");
        }

        await Assert.That(described).IsEquivalentTo(
        [
            (AutomationControlType.Text, "one "),
            (AutomationControlType.Hyperlink, "link"),
            (AutomationControlType.Image, "A cat"),
            (AutomationControlType.Image, "Image"),
            (AutomationControlType.Table, "Table, 2 rows, 2 columns"),
        ]);
    }

    /// <summary>Checks each table cell says where it is, how far it spans and what it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Cells_SayWhereTheyAre()
    {
        var parts = CreateParts(new());
        await Assert.That(parts[0].GetChildren()).IsEmpty();
        var cells = parts[^1].GetChildren();
        List<string> names = [];
        foreach (var cell in cells)
        {
            names.Add($"{cell.GetName()}. {cell.GetItemStatus()}. {cell.GetChildren()[0].GetName()}");
        }

        await Assert.That(names).IsEquivalentTo(
        [
            "Row 1, column 1: top. Spans 1 rows and 2 columns. top",
            "Row 2, column 1: left. Spans 1 rows and 1 columns. left",
            "Row 2, column 2: right. Spans 1 rows and 1 columns. right",
        ]);
        await Assert.That(parts[^1].GetItemStatus()).IsNull();
    }

    /// <summary>Checks only a link can be opened, and that it opens its address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Link_CanBeOpened()
    {
        const string address = "https://example.com/";
        var editor = new Editor();
        List<string> opened = [];
        editor.HyperlinkActivated += (_, e) =>
        {
            opened.Add(e.NavigationUri);
            e.Handled = true;
        };
        var parts = CreateParts(editor);
        await Assert.That(parts[0].GetProvider<IInvokeProvider>()).IsNull();
        await Assert.That(() => ((IInvokeProvider)parts[0]).Invoke()).Throws<InvalidOperationException>();
        await Assert.That(parts[0].GetHelpText() ?? string.Empty).IsEmpty();
        await Assert.That(parts[0].IsKeyboardFocusable()).IsFalse();

        await Assert.That(parts[Link].GetHelpText()).IsEqualTo(address);
        await Assert.That(parts[Link].IsKeyboardFocusable()).IsTrue();
        parts[Link].GetProvider<IInvokeProvider>()!.Invoke();
        await Assert.That(opened).IsEquivalentTo([address]);
    }

    /// <summary>Checks a part that gets the focus is selected in the editor, and has a place on the screen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusedPart_IsSelected()
    {
        var editor = new Editor();
        var parts = CreateParts(editor);
        using var host = new ControlHost(editor);
        await Assert.That(parts[0].HasKeyboardFocus()).IsFalse();
        parts[Link].SetFocus();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(editor.SelectedText).IsEqualTo("link");
        await Assert.That(parts[0].HasKeyboardFocus()).IsFalse();

        parts[Link].BringIntoView();
        var first = parts[0].GetBoundingRectangle();
        var second = parts[Link].GetBoundingRectangle();
        await Assert.That(first.Width).IsGreaterThan(0);
        await Assert.That(second.Left).IsGreaterThanOrEqualTo(first.Right - 1);
        await Assert.That(parts[Link].IsOffscreen()).IsFalse();
        editor.IsVisible = false;
        await Assert.That(parts[Link].IsOffscreen()).IsTrue();
    }

    /// <summary>Checks a part that is scrolled out of the editor is not on the screen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrolledPart_IsOffscreen()
    {
        const int height = 60;
        var editor = new Editor { Height = height, EditMode = RichTextEditMode.Display };
        var more = new System.Text.StringBuilder().Insert(0, "<p>more</p>", height);
        editor.SetHtml($"<p>first</p>{more}<p><a href='x:y'>last</a></p>");
        using var host = new ControlHost(editor);
        var last = RichTextSemanticAutomationPeer.CreateChildren(editor)[^1];
        await Assert.That(last.IsOffscreen()).IsTrue();
        last.BringIntoView();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(last.IsOffscreen()).IsFalse();
    }

    /// <summary>Puts the document in an editor.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The parts of the document.</returns>
    private static IReadOnlyList<AutomationPeer> CreateParts(Editor editor)
    {
        editor.SetHtml(Html);
        return RichTextSemanticAutomationPeer.CreateChildren(editor);
    }
}
