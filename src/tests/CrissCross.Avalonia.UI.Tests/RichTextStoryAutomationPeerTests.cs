// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls.Templates;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using AvaloniaWindow = Avalonia.Controls.Window;
using ScrollViewer = Avalonia.Controls.ScrollViewer;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Verifies measured page stories remain independent of body positions.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextStoryAutomationPeerTests
{
    /// <summary>The identifier of the first page's header.</summary>
    private const string HeaderIdentity = "RichTextStory-1-Header";

    /// <summary>Reads resolved story fields, rich semantics and measured bounds.</summary>
    /// <returns>The asynchronous assertion task.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>header.GetProvider&lt;IValueProvider&gt;()</c> is <see langword="null"/>.</exception>
    [Test]
    public async Task PageStories_SeparateContent_ExposeReadOnlyValuesAndGeometry()
    {
        const double width = 300;
        const double height = 250;
        const double margin = 35;
        const string noteText = "Footnote reading text";
        var surface = new PagedDocumentPresenter();
        var scroll = new ScrollViewer { Content = surface };
        var editor = CreateEditor(surface, scroll, width, height, margin);
        editor.SetPlainText("Body text");
        editor.Select(0, 0);
        editor.InsertNote("1", noteText);
        editor.SetPageRegion("<a href='https://example.com'>Header link</a> <span data-page-field='PAGE'>0</span>/<span data-page-field='NUMPAGES'>0</span>");
        editor.SetPageRegion("Footer reading text", isFooter: true);
        var body = editor.Document.PlainText;
        var window = new AvaloniaWindow { Width = width, Height = height, Content = editor, ShowInTaskbar = false };
        try
        {
            window.Show();
            editor.ApplyTemplate();
            editor.UpdateLayout();
            var peer = new RichTextBoxAutomationPeer(editor);
            var header = FindStory(peer, HeaderIdentity);
            var footer = FindStory(peer, "RichTextStory-1-Footer");
            var notes = FindStory(peer, "RichTextStory-1-Footnotes");
            var headerValue = header.GetProvider<IValueProvider>() ?? throw new InvalidOperationException("The story value provider is absent.");
            await Assert.That(headerValue.IsReadOnly).IsTrue();
            await Assert.That(headerValue.Value).Contains("Header link 1/1");
            await Assert.That(() => headerValue.SetValue("Replacement")).Throws<InvalidOperationException>();
            await Assert.That(notes.GetProvider<IValueProvider>()?.Value).Contains(noteText);
            await Assert.That(footer.GetProvider<IValueProvider>()?.Value).Contains("Footer reading text");
            var link = FindHyperlink(header);
            await Assert.That(link.GetProvider<IInvokeProvider>()).IsNotNull();
            await Assert.That(link.GetHelpText()).IsEqualTo("https://example.com");
            await Assert.That(header.GetBoundingRectangle().Height > 0).IsTrue();
            await Assert.That(link.GetBoundingRectangle().Width > 0).IsTrue();
            await Assert.That(header.IsOffscreen()).IsFalse();
            await Assert.That(peer.DocumentRange.GetText()).IsEqualTo(body);
            await Assert.That(body.Contains("Header link", StringComparison.Ordinal)).IsFalse();
            await Assert.That(body.Contains(noteText, StringComparison.Ordinal)).IsFalse();
            var identity = header.GetAutomationId() ?? throw new InvalidOperationException("The story automation identifier is absent.");
            editor.SetPageRegion("Updated header");
            editor.UpdateLayout();
            var updated = FindStory(peer, identity);
            await Assert.That(updated.GetProvider<IValueProvider>()?.Value).Contains("Updated header");
            await Assert.That(updated.GetAutomationId()).IsEqualTo(identity);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a screen reader finds the table, the images and the link of a page header, and can follow the link.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderContent_IsReadByItsKind()
    {
        const double size = 400;
        const double margin = 90;
        const string image = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";
        var surface = new PagedDocumentPresenter();
        var editor = CreateEditor(surface, new() { Content = surface }, size, size, margin);
        editor.SetPlainText("Body text");
        editor.SetPageRegion($"<a href='https://example.com'>link</a><img alt='Logo' src='{image}'><img src='{image}'><table><tr><td colspan='2'>wide</td></tr></table>");
        using var host = new ControlHost(editor);
        var header = FindStory(new(editor), HeaderIdentity);
        var names = new List<string>();
        AutomationPeer? table = null;
        foreach (var child in header.GetChildren())
        {
            names.Add($"{child.GetAutomationControlType()}: {child.GetName()}");
            table = child.GetAutomationControlType() == AutomationControlType.Table ? child : table;
        }

        await Assert.That(string.Join('|', names)).IsEqualTo("Hyperlink: link|Image: Logo|Image: Image|Table: Table, 1 rows, 2 columns");
        var cell = table!.GetChildren()[0];
        await Assert.That(cell.GetName()).IsEqualTo("Row 1, column 1: wide");
        await Assert.That(cell.GetItemStatus()).IsEqualTo("Spans 1 rows and 2 columns");
        await Assert.That(cell.GetChildren()[0].GetName()).IsEqualTo("wide");
        await Assert.That(cell.GetClassName()).IsEqualTo("RichTextPageStory");
        await Assert.That(cell.IsKeyboardFocusable()).IsFalse();
        await Assert.That(cell.HasKeyboardFocus()).IsFalse();
        string? followed = null;
        editor.HyperlinkActivated += (_, e) =>
        {
            followed = e.NavigationUri;
            e.Handled = true;
        };
        FindHyperlink(header).GetProvider<IInvokeProvider>()!.Invoke();
        await Assert.That(followed).IsEqualTo("https://example.com");
        await Assert.That(((IInvokeProvider)header).Invoke).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a page header has no place on the screen once its window is closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosedWindow_HidesTheHeader()
    {
        const double size = 300;
        const double margin = 35;
        var surface = new PagedDocumentPresenter();
        var editor = CreateEditor(surface, new() { Content = surface }, size, size, margin);
        editor.SetPageRegion("Header");
        var host = new ControlHost(editor);
        var header = FindStory(new(editor), HeaderIdentity);
        header.BringIntoView();
        header.SetFocus();
        await Assert.That(header.IsOffscreen()).IsFalse();
        host.Window.Content = null;
        host.Dispose();
        await Assert.That(header.IsOffscreen()).IsTrue();
        await Assert.That(header.GetBoundingRectangle()).IsEqualTo(default(global::Avalonia.Rect));
    }

    /// <summary>Creates the same composed page viewport used by the editor.</summary>
    /// <param name="surface">The page presenter.</param>
    /// <param name="scroll">The page viewport.</param>
    /// <param name="width">The page width.</param>
    /// <param name="height">The page height.</param>
    /// <param name="margin">The page margin.</param>
    /// <returns>The composed editor.</returns>
    private static RichTextBox CreateEditor(PagedDocumentPresenter surface, ScrollViewer scroll, double width, double height, double margin) => new()
    {
        IsPageLayoutEnabled = true,
        PageSize = new(width, height),
        PagePadding = new(margin),
        Template = new FuncControlTemplate<RichTextBox>((_, scope) =>
        {
            scope.Register("PART_FormattedPresenter", new FormattedTextPresenter { IsVisible = false });
            scope.Register("PART_PagedPresenter", surface);
            scope.Register("PART_PageScrollViewer", scroll);
            return scroll;
        }),
    };

    /// <summary>Finds a measured separate story by its stable identity.</summary>
    /// <param name="peer">The editor peer.</param>
    /// <param name="identity">The story identity.</param>
    /// <returns>The matching story.</returns>
    /// <exception cref="InvalidOperationException">The measured page has no story with this identifier.</exception>
    private static AutomationPeer FindStory(RichTextBoxAutomationPeer peer, string identity)
    {
        foreach (var child in peer.GetChildren())
        {
            if (child.GetAutomationId() == identity)
            {
                return child;
            }
        }

        throw new InvalidOperationException($"The measured page story '{identity}' is absent.");
    }

    /// <summary>Finds a hyperlink in the measured page story.</summary>
    /// <param name="story">The measured story.</param>
    /// <returns>The hyperlink peer.</returns>
    /// <exception cref="InvalidOperationException">The story has no hyperlink peer.</exception>
    private static AutomationPeer FindHyperlink(AutomationPeer story)
    {
        foreach (var child in story.GetChildren())
        {
            if (child.GetAutomationControlType() == AutomationControlType.Hyperlink)
            {
                return child;
            }
        }

        throw new InvalidOperationException("The header hyperlink is absent.");
    }
}
