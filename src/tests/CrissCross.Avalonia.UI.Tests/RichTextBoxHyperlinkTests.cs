// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using NativeMenuItem = Avalonia.Controls.MenuItem;
using NativeTextBlock = Avalonia.Controls.TextBlock;
using NativeTextBox = Avalonia.Controls.TextBox;
using NativeTextPresenter = Avalonia.Controls.Presenters.TextPresenter;
using NativeWindow = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Verifies hyperlink navigation, context editing and history.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxHyperlinkTests
{
    /// <summary>The original hyperlink fixture.</summary>
    private const string OriginalHtml = "<a href='https://example.com/old' target='_blank'><b>First</b><i> second</i></a> tail";

    /// <summary>The revised navigation address.</summary>
    private const string NewAddress = "https://example.com/new?a=1&b=2";

    /// <summary>The original navigation address.</summary>
    private const string OriginalAddress = "https://example.com/old";

    /// <summary>The open command header.</summary>
    private const string OpenHeader = "Open Hyperlink";

    /// <summary>The reversed selection anchor.</summary>
    private const int SelectionAnchor = 4;

    /// <summary>The fraction of a character's height used for hit testing.</summary>
    private const double HalfHeight = 0.5;

    /// <summary>The validation message item index.</summary>
    private const int StatusItemIndex = 2;

    /// <summary>The test window width.</summary>
    private const double WindowWidth = 600;

    /// <summary>The test window height.</summary>
    private const double WindowHeight = 400;

    /// <summary>The horizontal point inside a character.</summary>
    private const double CharacterInset = 2;

    /// <summary>The displacement that must be treated as a drag.</summary>
    private const double DragDistance = 20;

    /// <summary>Editing the address preserves all nested markup, selection and undo.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditHyperlink_PreservesContentSelectionAndHistory()
    {
        var editor = new Editor { Text = OriginalHtml, SelectionStart = SelectionAnchor, SelectionEnd = 1, CaretIndex = 1 };
        editor.EditHyperlink(new(NewAddress));
        await Assert.That(editor.Html).Contains("href=\"https://example.com/new?a=1&amp;b=2\"");
        await Assert.That(editor.Html).Contains("target=\"_blank\"");
        await Assert.That(editor.Html).Contains("<b>First</b><i> second</i>");
        await Assert.That(editor.PlainText).IsEqualTo("First second tail");
        await Assert.That(editor.SelectionStart).IsEqualTo(SelectionAnchor);
        await Assert.That(editor.SelectionEnd).IsEqualTo(1);
        var revised = editor.Html;
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
        editor.Redo();
        await Assert.That(editor.Html).IsEqualTo(revised);
    }

    /// <summary>Removing the anchor preserves its nested label and can be undone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveHyperlink_PreservesFormattingAndUndo()
    {
        var editor = new Editor { Text = OriginalHtml };
        editor.RemoveHyperlink();
        await Assert.That(editor.Html).DoesNotContain("<a ");
        await Assert.That(editor.Html).Contains("<b>First</b><i> second</i>");
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
    }

    /// <summary>Checks a link in a table, or in a table inside a table, is found by the position of its text.</summary>
    /// <param name="html">A document with one link.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("before<table><tr><td>one</td><td>two <a href='https://example.com/old'>link</a> end</td></tr></table>")]
    [Arguments("before<table><tr><td>a</td><td>b<table><tr><td>c</td><td>d<a href='https://example.com/old'>link</a>e</td></tr></table></td></tr></table>")]
    public async Task TableLink_IsFoundAtItsText(string html)
    {
        const string label = "link";
        var editor = new Editor { Text = html };
        var start = editor.PlainText.IndexOf(label, StringComparison.Ordinal);
        for (var offset = 0; offset < editor.Document.Length; offset++)
        {
            var position = offset;
            editor.SetHtml(html);
            editor.Select(position, 0);
            if (position >= start && position < start + label.Length)
            {
                editor.EditHyperlink(new(NewAddress));
                await Assert.That(editor.Html).Contains("/new?a=1");
            }
            else
            {
                await Assert.That(() => editor.EditHyperlink(new(NewAddress))).Throws<InvalidOperationException>();
            }
        }
    }

    /// <summary>Checks a launcher that fails is reported instead of ending the application.</summary>
    /// <param name="isNative">Whether the failure comes from the operating system.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task FailedLauncher_IsReported(bool isNative)
    {
        const string problem = "No application can open this.";
        var editor = new FailingEditor(isNative ? new System.ComponentModel.Win32Exception(1, problem) : new NotSupportedException(problem)) { Text = OriginalHtml };
        List<string> failures = [];
        editor.HyperlinkNavigationFailed += (_, e) => failures.Add(e.Message);
        editor.InvokeAutomationHyperlink(OriginalAddress, null);
        await Assert.That(failures).IsEquivalentTo([problem]);
        editor.InvokeAutomationHyperlink("file:///etc/passwd", null);
        await Assert.That(failures[^1]).Contains("absolute HTTP");
    }

    /// <summary>Unsupported addresses cannot mutate a hyperlink.</summary>
    /// <param name="address">The unsupported address.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("javascript:alert(1)")]
    [Arguments("file:///C:/Windows/notepad.exe")]
    [Arguments("relative/path")]
    public async Task EditHyperlink_RejectsUnsupportedAddress(string address)
    {
        var editor = new Editor { Text = OriginalHtml };
        await Assert.That(() => editor.EditHyperlink(new(address, UriKind.RelativeOrAbsolute))).Throws<ArgumentException>();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
        await Assert.That(editor.CanUndo).IsFalse();
    }

    /// <summary>The menu edits the current address and retains invalid input for correction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContextMenu_EditAddressValidatesAndSupportsUndo()
    {
        var editor = new Editor { Text = OriginalHtml };
        var menu = editor.EnsureContextMenu();
        var edit = FindMenuItem(menu.Items, "Edit Hyperlink");
        var children = (object[])edit.ItemsSource!;
        var input = (NativeTextBox)((NativeMenuItem)children[0]).Header!;
        var apply = FindMenuItem(children, "Apply");
        var status = (NativeTextBlock)((NativeMenuItem)children[StatusItemIndex]).Header!;
        await Assert.That(input.Text).IsEqualTo(OriginalAddress);
        input.Text = "javascript:alert(1)";
        apply.Command!.Execute(null);
        await Assert.That(status.Text).Contains("absolute HTTP");
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
        input.Text = NewAddress;
        apply.Command.Execute(null);
        await Assert.That(editor.Html).Contains("/new?a=1&amp;b=2");
        await Assert.That(status.Text).IsEmpty();
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
    }

    /// <summary>Read-only links remain navigable but cannot be edited or removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContextMenu_ReadOnlyPreservesNavigationAndPreventsMutation()
    {
        var editor = new RecordingEditor { Text = OriginalHtml, IsReadOnly = true };
        var menu = editor.EnsureContextMenu();
        await Assert.That(FindMenuItem(menu.Items, "Edit Hyperlink").IsEnabled).IsFalse();
        await Assert.That(FindMenuItem(menu.Items, "Remove Hyperlink").IsEnabled).IsFalse();
        var open = FindMenuItem(menu.Items, OpenHeader);
        await Assert.That(open.IsEnabled).IsTrue();
        open.Command!.Execute(null);
        await Assert.That(editor.LaunchedAddress?.AbsoluteUri).IsEqualTo(OriginalAddress);
        editor.EditHyperlink(new(NewAddress));
        editor.RemoveHyperlink();
        await Assert.That(editor.Html).IsEqualTo(OriginalHtml);
    }

    /// <summary>Hosts can handle activation without triggering a second launch.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_HandledEventPreventsDefaultLaunch()
    {
        var editor = new RecordingEditor { Text = OriginalHtml };
        string? target = null;
        editor.HyperlinkActivated += (_, args) =>
        {
            target = args.Target;
            args.Handled = true;
        };
        FindMenuItem(editor.EnsureContextMenu().Items, OpenHeader).Command!.Execute(null);
        await Assert.That(target).IsEqualTo("_blank");
        await Assert.That(editor.LaunchedAddress).IsNull();
    }

    /// <summary>Unavailable platforms report failure instead of pretending to navigate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_UnavailablePlatformReportsFailure()
    {
        var editor = new Editor { Text = OriginalHtml };
        var failures = new List<RichTextHyperlinkNavigationFailedEventArgs>();
        editor.HyperlinkNavigationFailed += (_, args) => failures.Add(args);
        FindMenuItem(editor.EnsureContextMenu().Items, OpenHeader).Command!.Execute(null);
        await Assert.That(failures.Count).IsEqualTo(1);
        await Assert.That(failures[0].NavigationUri).IsEqualTo(OriginalAddress);
        await Assert.That(failures[0].Message).Contains("could not open");
    }

    /// <summary>Control-click activates both editing layouts while ordinary clicks still select text.</summary>
    /// <param name="paged">Whether to use paper layout.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Pointer_ControlClickNavigatesWithoutLaunchingOnSelectionOrDrag(bool paged)
    {
        var editor = new RecordingEditor { Text = OriginalHtml, IsDocumentEnabled = true, IsPageLayoutEnabled = paged, EditMode = RichTextEditMode.Edit };
        var window = new NativeWindow { Content = editor, Width = WindowWidth, Height = WindowHeight };
        try
        {
            window.Show();
            window.UpdateLayout();
            var point = GetLinkPoint(editor, paged);
            Click(editor, point, KeyModifiers.Control, 0);
            await Assert.That(editor.LaunchedAddress?.AbsoluteUri).IsEqualTo(OriginalAddress);
            editor.LaunchedAddress = null;
            Click(editor, point, KeyModifiers.None, 0);
            await Assert.That(editor.LaunchedAddress).IsNull();
            Click(editor, point, KeyModifiers.Control, DragDistance);
            await Assert.That(editor.LaunchedAddress).IsNull();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Display and read-only links launch once without treating a drag as activation.</summary>
    /// <param name="paged">Whether to use paper layout.</param>
    /// <param name="display">Whether to use display mode.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task Pointer_ReadOnlyClickNavigatesOnceAndHonorsDocumentOptIn(bool paged, bool display)
    {
        var editor = new RecordingEditor
        {
            Text = OriginalHtml,
            IsDocumentEnabled = true,
            IsPageLayoutEnabled = paged,
            IsReadOnly = true,
            EditMode = display ? RichTextEditMode.Display : RichTextEditMode.Edit,
        };
        var window = new NativeWindow { Content = editor, Width = WindowWidth, Height = WindowHeight };
        try
        {
            window.Show();
            window.UpdateLayout();
            var point = GetLinkPoint(editor, paged);
            var presenter = GetFormattedPresenter(editor);
            Click(editor, point, KeyModifiers.None, 0, presenter);
            await Assert.That(editor.LaunchedAddress?.AbsoluteUri).IsEqualTo(OriginalAddress);
            await Assert.That(editor.LaunchCount).IsEqualTo(1);
            Click(editor, point, KeyModifiers.None, DragDistance, presenter);
            await Assert.That(editor.LaunchCount).IsEqualTo(1);
            editor.IsDocumentEnabled = false;
            Click(editor, point, KeyModifiers.None, 0, presenter);
            await Assert.That(editor.LaunchCount).IsEqualTo(1);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Repeated addresses and implicitly closed anchors edit only the selected link.</summary>
    /// <param name="separator">The explicit or implied anchor closing tag.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("</a>")]
    [Arguments("")]
    public async Task EditHyperlink_RepeatedAddressEditsSelectedAnchor(string separator)
    {
        var editor = new Editor { Text = $"<a href='{OriginalAddress}'>First{separator} <a href='{OriginalAddress}'>Second</a>" };
        editor.SelectionStart = editor.PlainText.IndexOf("Second", StringComparison.Ordinal);
        editor.SelectionEnd = editor.SelectionStart;
        editor.EditHyperlink(new(NewAddress));
        await Assert.That(editor.Html).Contains($"href=\"{OriginalAddress}\">First");
        await Assert.That(editor.Html).Contains("href=\"https://example.com/new?a=1&amp;b=2\">Second</a>");
    }

    /// <summary>Finds a required menu command.</summary>
    /// <param name="items">The menu hierarchy.</param>
    /// <param name="header">The command label.</param>
    /// <returns>The command item.</returns>
    /// <exception cref="InvalidOperationException">The menu has no item with this header.</exception>
    private static NativeMenuItem FindMenuItem(IEnumerable<object?> items, string header)
    {
        foreach (var item in items)
        {
            if (item is NativeMenuItem menuItem && Equals(menuItem.Header, header))
            {
                return menuItem;
            }
        }

        throw new InvalidOperationException($"Missing menu item: {header}");
    }

    /// <summary>Finds the composed read-only input surface.</summary>
    /// <param name="editor">The rendered editor.</param>
    /// <returns>The first formatted presenter.</returns>
    /// <exception cref="InvalidOperationException">The editor has no formatted text presenter.</exception>
    private static FormattedTextPresenter GetFormattedPresenter(Editor editor)
    {
        foreach (var child in editor.GetVisualDescendants())
        {
            if (child is FormattedTextPresenter presenter)
            {
                return presenter;
            }
        }

        throw new InvalidOperationException("No formatted presenter was found.");
    }

    /// <summary>Locates the first link character using the rendered document geometry.</summary>
    /// <param name="editor">The rendered editor.</param>
    /// <param name="paged">Whether to use the paged presenter.</param>
    /// <returns>The point in editor coordinates.</returns>
    /// <exception cref="InvalidOperationException">The editor has no document input presenter.</exception>
    private static Point GetLinkPoint(Editor editor, bool paged)
    {
        foreach (var child in editor.GetVisualDescendants())
        {
            if (paged && child is PagedDocumentPresenter pages)
            {
                var caret = pages.GetDocumentCaretRect(0);
                return pages.TranslatePoint(new(caret.X + CharacterInset, caret.Y + (caret.Height * HalfHeight)), editor)!.Value;
            }

            if (!paged && child is FormattedTextPresenter formatted)
            {
                var caret = formatted.GetDocumentCaretRect(0);
                return formatted.TranslatePoint(new(caret.X + CharacterInset, caret.Y + (caret.Height * HalfHeight)), editor)!.Value;
            }

            if (!paged && child is NativeTextPresenter text)
            {
                var caret = text.TextLayout.HitTestTextPosition(0);
                return text.TranslatePoint(new(caret.X + CharacterInset, caret.Y + (caret.Height * HalfHeight)), editor)!.Value;
            }
        }

        throw new InvalidOperationException("No document input presenter was found.");
    }

    /// <summary>Raises a deterministic routed pointer gesture.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="point">The press position.</param>
    /// <param name="modifiers">The key modifiers.</param>
    /// <param name="movement">The release displacement.</param>
    /// <param name="inputSource">The composed control receiving input.</param>
    private static void Click(Editor editor, Point point, KeyModifiers modifiers, double movement, Control? inputSource = null)
    {
        inputSource ??= editor;
        var pointer = new Pointer(1, PointerType.Mouse, true);
        inputSource.RaiseEvent(new PointerPressedEventArgs(
            inputSource,
            pointer,
            editor,
            point,
            0,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed),
            modifiers));
        inputSource.RaiseEvent(new PointerReleasedEventArgs(
            inputSource,
            pointer,
            editor,
            new(point.X + movement, point.Y),
            0,
            new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
            modifiers,
            MouseButton.Left));
    }

    /// <summary>Fails to open every address.</summary>
    /// <param name="problem">The failure.</param>
    private sealed class FailingEditor(Exception problem) : Editor
    {
        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Editor);

        /// <inheritdoc/>
        protected override Task<bool> LaunchHyperlinkAsync(Uri address) => Task.FromException<bool>(problem);
    }

    /// <summary>Records platform launch requests without opening a browser during tests.</summary>
    private sealed class RecordingEditor : Editor
    {
        /// <summary>Gets or sets the last launched address.</summary>
        public Uri? LaunchedAddress { get; set; }

        /// <summary>Gets the number of platform launch requests.</summary>
        public int LaunchCount { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Editor);

        /// <inheritdoc/>
        protected override Task<bool> LaunchHyperlinkAsync(Uri address)
        {
            LaunchedAddress = address;
            LaunchCount++;
            return Task.FromResult(true);
        }
    }
}
