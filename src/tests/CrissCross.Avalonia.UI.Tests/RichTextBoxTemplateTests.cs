// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using InnerTextBox = Avalonia.Controls.TextBox;
using NativeScrollViewer = Avalonia.Controls.ScrollViewer;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks an editor on the screen keeps the parts of its template in step with its settings and its text.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxTemplateTests
{
    /// <summary>The name of the text box in the template.</summary>
    private const string TextBoxPart = "PART_TextBox";

    /// <summary>The name of the formatted view in the template.</summary>
    private const string PresenterPart = "PART_FormattedPresenter";

    /// <summary>Checks settings changed while the editor is shown reach its parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_ReachTheParts()
    {
        var editor = new Editor { AcceptsReturn = true, AcceptsTab = true, TextWrapping = TextWrapping.Wrap };
        using var host = new ControlHost(editor);
        var inner = host.Find<InnerTextBox>(TextBoxPart);
        var presenter = host.Find<FormattedTextPresenter>(PresenterPart);

        editor.AcceptsReturn = false;
        editor.AcceptsTab = false;
        editor.TextWrapping = TextWrapping.NoWrap;
        editor.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
        editor.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        editor.CaretBrush = Brushes.Red;
        editor.SelectionBrush = Brushes.Green;
        editor.IsDocumentEnabled = !editor.IsDocumentEnabled;

        await Assert.That(inner.AcceptsReturn || inner.AcceptsTab).IsFalse();
        await Assert.That((inner.TextWrapping, presenter.TextWrapping)).IsEqualTo((TextWrapping.NoWrap, TextWrapping.NoWrap));
        await Assert.That(NativeScrollViewer.GetHorizontalScrollBarVisibility(inner)).IsEqualTo(ScrollBarVisibility.Visible);
        await Assert.That(NativeScrollViewer.GetVerticalScrollBarVisibility(inner)).IsEqualTo(ScrollBarVisibility.Hidden);
        await Assert.That(inner.CaretBrush).IsEqualTo(Brushes.Red);
        await Assert.That(inner.SelectionBrush).IsEqualTo(Brushes.Green);
        await Assert.That(presenter.IsHitTestVisible).IsEqualTo(editor.IsDocumentEnabled);
    }

    /// <summary>Checks an editor that gets a new template works with the new parts and leaves the old ones alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewTemplate_ReplacesTheParts()
    {
        const string Typed = "typed";
        var editor = new Editor();
        using var host = new ControlHost(editor);
        var old = host.Find<InnerTextBox>(TextBoxPart);
        var template = editor.Template;
        editor.Template = null;
        host.Window.UpdateLayout();
        editor.Template = template;
        host.Window.UpdateLayout();
        var inner = host.Find<InnerTextBox>(TextBoxPart);

        old.Text = "old";
        Dispatcher.UIThread.RunJobs();
        await Assert.That(editor.PlainText).IsEmpty();
        inner.Text = Typed;
        Dispatcher.UIThread.RunJobs();
        await Assert.That(ReferenceEquals(old, inner)).IsFalse();
        await Assert.That(editor.PlainText).IsEqualTo(Typed);
    }

    /// <summary>Checks an app can change the text as it is typed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextChangedHandler_CanReplaceTheText()
    {
        const string Limited = "ab";
        var editor = new Editor();
        using var host = new ControlHost(editor);
        var inner = host.Find<InnerTextBox>(TextBoxPart);
        editor.AddHandler(
            Editor.TextChangedEvent,
            (_, _) =>
            {
                if (editor.PlainText.Length > Limited.Length)
                {
                    editor.Text = editor.PlainText[..Limited.Length];
                }
            });

        inner.Text = "abc";
        Dispatcher.UIThread.RunJobs();

        await Assert.That(editor.Text).IsEqualTo(Limited);
        await Assert.That(editor.PlainText).IsEqualTo(Limited);
        await Assert.That(inner.Text).IsEqualTo(Limited);
    }

    /// <summary>Checks a caret set past the end of the text stops at the end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Caret_StaysInTheText()
    {
        const string Word = "word";
        var editor = new Editor { Text = Word };
        using var host = new ControlHost(editor);
        var inner = host.Find<InnerTextBox>(TextBoxPart);

        editor.CaretIndex = int.MaxValue;
        await Assert.That((editor.CaretIndex, inner.CaretIndex)).IsEqualTo((Word.Length, Word.Length));
        editor.CaretIndex = -1;
        await Assert.That((editor.CaretIndex, inner.CaretIndex)).IsEqualTo((0, 0));
    }

    /// <summary>Checks a right click on a link moves to the link and opens the menu, and other text keeps the caret.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RightClick_OpensTheMenu()
    {
        const string Html = "plain <a href=\"https://example.com/\">link</a>";
        const int LinkLetter = 8;
        var editor = new Editor { Text = Html, EditMode = RichTextEditMode.Display };
        using var host = new ControlHost(editor);
        var presenter = host.Find<FormattedTextPresenter>(PresenterPart);
        editor.CaretIndex = 1;

        RightClick(host, presenter, 1);
        await Assert.That(editor.CaretIndex).IsEqualTo(1);
        editor.EnsureContextMenu().Close();
        Dispatcher.UIThread.RunJobs();
        RightClick(host, presenter, LinkLetter);
        await Assert.That(editor.CaretIndex).IsEqualTo(LinkLetter);
        await Assert.That(editor.EnsureContextMenu().IsOpen).IsTrue();
        editor.EnsureContextMenu().Close();
    }

    /// <summary>Checks a point on a letter finds that letter in the view that is shown, not in the hidden one.</summary>
    /// <param name="mode">The view to show.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(RichTextEditMode.Display)]
    [Arguments(RichTextEditMode.Edit)]
    public async Task PointOnALetter_FindsTheLetter(RichTextEditMode mode)
    {
        const string Html = "<p style=\"font-size:30px\">big</p><p>small</p>";
        var editor = new Editor { Text = Html, EditMode = mode };
        using var host = new ControlHost(editor);
        var letter = editor.PlainText.IndexOf("mall", StringComparison.Ordinal);
        var (view, caret) = mode == RichTextEditMode.Display ? FindFormatted() : FindEditing();
        var point = view.TranslatePoint(new(caret.X + 1, caret.Center.Y), editor)!.Value;

        await Assert.That(editor.GetPositionFromPoint(point, snapToText: true)!.Offset).IsEqualTo(letter);
        await Assert.That(editor.GetPositionFromPoint(point, snapToText: false)!.Offset).IsEqualTo(letter);

        (Visual View, Rect Caret) FindFormatted()
        {
            var presenter = host.Find<FormattedTextPresenter>(PresenterPart);
            return (presenter, presenter.GetDocumentCaretRect(letter));
        }

        (Visual View, Rect Caret) FindEditing()
        {
            var presenter = host.Find<global::Avalonia.Controls.Presenters.TextPresenter>("PART_TextPresenter");
            return (presenter, presenter.TextLayout.HitTestTextPosition(letter));
        }
    }

    /// <summary>Clicks a letter with the right mouse button.</summary>
    /// <param name="host">The window.</param>
    /// <param name="presenter">The view that shows the letter.</param>
    /// <param name="offset">The position of the letter.</param>
    private static void RightClick(ControlHost host, FormattedTextPresenter presenter, int offset)
    {
        var caret = presenter.GetDocumentCaretRect(offset);
        var point = host.GetPosition(presenter, caret.X + 1, caret.Center.Y);
        host.Window.MouseDown(point, MouseButton.Right);
        host.Window.MouseUp(point, MouseButton.Right);
    }
}
