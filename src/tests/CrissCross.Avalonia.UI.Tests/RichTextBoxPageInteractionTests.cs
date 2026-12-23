// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Works the mouse, the keyboard and an input method on an editor that shows its document on pages.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxPageInteractionTests
{
    /// <summary>The first paragraph.</summary>
    private const string First = "first line";

    /// <summary>The second paragraph.</summary>
    private const string Second = "second line";

    /// <summary>A position in the first paragraph.</summary>
    private const int Start = 2;

    /// <summary>A later position in the first paragraph.</summary>
    private const int End = 7;

    /// <summary>The number of bytes in a pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The text of the document, with the line ending of the platform.</summary>
    private static readonly string Words = $"{First}{Environment.NewLine}{Second}";

    /// <summary>Checks the mouse selects text by dragging, and shift extends the selection to a click.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mouse_SelectsText()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var pages = FindPages(editor);

        host.Window.MouseMove(GetPoint(host, pages, End));
        await Assert.That(editor.HasSelection).IsFalse();

        host.Window.MouseDown(GetPoint(host, pages, Start), MouseButton.Left);
        host.Window.MouseMove(GetPoint(host, pages, End));
        host.Window.MouseUp(GetPoint(host, pages, End), MouseButton.Left);
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((Start, End));

        host.Window.MouseMove(GetPoint(host, pages, 0));
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((Start, End));

        host.Window.MouseDown(GetPoint(host, pages, End + 1), MouseButton.Left, RawInputModifiers.Shift);
        host.Window.MouseUp(GetPoint(host, pages, End + 1), MouseButton.Left, RawInputModifiers.Shift);
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((Start, End + 1));

        host.Window.MouseDown(GetPoint(host, pages, 0), MouseButton.Left, RawInputModifiers.Control);
        host.Window.MouseUp(GetPoint(host, pages, 0), MouseButton.Left, RawInputModifiers.Control);
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((Start, End + 1));
    }

    /// <summary>Checks the arrow keys move between lines and letters, and stop at the ends of the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrows_MoveTheCaret()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(0, 0);

        Press(host, PhysicalKey.ArrowLeft);
        await Assert.That(editor.CaretIndex).IsEqualTo(0);
        Press(host, PhysicalKey.ArrowUp);
        await Assert.That(editor.CaretIndex).IsEqualTo(0);
        Press(host, PhysicalKey.ArrowDown);
        await Assert.That(editor.CaretIndex).IsEqualTo(Words.Length - Second.Length);
        Press(host, PhysicalKey.ArrowUp);
        await Assert.That(editor.CaretIndex).IsEqualTo(0);
        Press(host, PhysicalKey.ArrowRight, RawInputModifiers.Shift);
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((0, 1));
        Press(host, PhysicalKey.End, RawInputModifiers.Control);
        Press(host, PhysicalKey.ArrowRight);
        await Assert.That(editor.CaretIndex).IsEqualTo(Words.Length);
        await Assert.That(editor.PlainText).IsEqualTo(Words);
    }

    /// <summary>Checks the tab and return keys type text only when the editor accepts them.</summary>
    /// <param name="isAccepted">Whether the editor accepts them.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task TabAndReturn_TypeText(bool isAccepted)
    {
        var editor = CreateEditor();
        editor.AcceptsTab = isAccepted;
        editor.AcceptsReturn = isAccepted;
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(0, 0);

        Press(host, PhysicalKey.Enter);
        Press(host, PhysicalKey.Tab);

        var expected = isAccepted ? $"\n\t{Words}" : Words;
        await Assert.That(editor.PlainText.ReplaceLineEndings()).IsEqualTo(expected.ReplaceLineEndings());
    }

    /// <summary>Checks the selection, the caret and the text of an input method are drawn on the page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Page_ShowsSelectionCaretAndComposition()
    {
        var editor = CreateEditor();
        editor.SelectionBrush = Brushes.Red;
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(Start, 0);
        var caret = Capture(host);
        editor.Select(End, 0);
        var movedCaret = Capture(host);
        editor.Select(Start, End - Start);
        var selection = Capture(host);
        editor.Select(Start, 0);
        var client = Request(editor);
        client.SetPreeditText("typing", 1);
        var composition = Capture(host);
        client.SetPreeditText(null);
        var canceled = Capture(host);

        await Assert.That(CountRed(caret)).IsEqualTo(0);
        await Assert.That(CountRed(selection)).IsGreaterThan(0);
        await Assert.That(movedCaret.AsSpan().SequenceEqual(caret)).IsFalse();
        await Assert.That(composition.AsSpan().SequenceEqual(caret)).IsFalse();
        await Assert.That(canceled.AsSpan().SequenceEqual(caret)).IsTrue();
        await Assert.That(editor.PlainText).IsEqualTo(Words);
    }

    /// <summary>Checks an input method can read the text and select all of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InputMethod_ReadsAndSelectsTheText()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var client = Request(editor);

        await Assert.That(client.SupportsPreedit && client.SupportsSurroundingText).IsTrue();
        await Assert.That(client.SurroundingText).IsEqualTo(Words);
        await Assert.That(client.TextViewVisual).IsSameReferenceAs(editor);
        client.ExecuteContextMenuAction((ContextMenuAction)(-1));
        await Assert.That(editor.HasSelection).IsFalse();
        client.ExecuteContextMenuAction(ContextMenuAction.SelectAll);
        await Assert.That((editor.SelectionStart, editor.SelectionEnd)).IsEqualTo((0, Words.Length));
    }

    /// <summary>Checks text that changes in the middle of a composition ends the composition.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextChange_EndsTheComposition()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var client = Request(editor);
        var resets = 0;
        client.ResetRequested += (_, _) => resets++;

        client.SetPreeditText("typing");
        editor.AppendText("!");

        await Assert.That(resets).IsGreaterThan(0);
        await Assert.That(editor.PlainText).IsEqualTo($"{Words}!");
    }

    /// <summary>Creates an editor with two paragraphs on a page.</summary>
    /// <returns>The editor.</returns>
    private static RichTextBox CreateEditor()
    {
        const int PageSide = 300;
        var editor = new RichTextBox { IsPageLayoutEnabled = true, PageSize = new(PageSide, PageSide), Foreground = Brushes.Black };
        editor.SetHtml($"{First}<br>{Second}");
        return editor;
    }

    /// <summary>Finds the view that holds the pages.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The view.</returns>
    /// <exception cref="InvalidOperationException">The editor has no pages.</exception>
    private static PagedDocumentPresenter FindPages(RichTextBox editor)
    {
        foreach (var visual in editor.GetVisualDescendants())
        {
            if (visual is PagedDocumentPresenter pages)
            {
                return pages;
            }
        }

        throw new InvalidOperationException("The editor has no pages.");
    }

    /// <summary>Finds the point on the window where a letter starts.</summary>
    /// <param name="host">The window.</param>
    /// <param name="pages">The view that holds the pages.</param>
    /// <param name="offset">The position of the letter.</param>
    /// <returns>The point.</returns>
    private static Point GetPoint(ControlHost host, PagedDocumentPresenter pages, int offset)
    {
        var caret = pages.GetDocumentCaretRect(offset);
        return host.GetPosition(pages, caret.X + 1, caret.Center.Y);
    }

    /// <summary>Presses and releases a key.</summary>
    /// <param name="host">The window.</param>
    /// <param name="key">The key.</param>
    /// <param name="modifiers">The keys held down with it.</param>
    private static void Press(ControlHost host, PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        host.Window.KeyPressQwerty(key, modifiers);
        host.Window.KeyReleaseQwerty(key, modifiers);
    }

    /// <summary>Asks the editor for its input method client.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The client.</returns>
    private static TextInputMethodClient Request(RichTextBox editor)
    {
        var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
        editor.RaiseEvent(request);
        return request.Client!;
    }

    /// <summary>Takes a picture of the window.</summary>
    /// <param name="host">The window.</param>
    /// <returns>The bytes of its pixels.</returns>
    private static byte[] Capture(ControlHost host)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = host.Window.CaptureRenderedFrame()!;
        using var pixels = frame.Lock();
        var bytes = new byte[pixels.RowBytes * pixels.Size.Height];
        Marshal.Copy(pixels.Address, bytes, 0, bytes.Length);
        return bytes;
    }

    /// <summary>Counts the pixels that are pure red, whichever end of a pixel its red byte is at. Nothing else in the window is red or blue.</summary>
    /// <param name="pixels">The bytes of the pixels.</param>
    /// <returns>The number of pixels.</returns>
    private static int CountRed(byte[] pixels)
    {
        const int LastColor = 2;
        var count = 0;
        for (var index = 0; index < pixels.Length; index += BytesPerPixel)
        {
            if (pixels[index + 1] == 0 && pixels[index] + pixels[index + LastColor] == byte.MaxValue && pixels[index] is 0 or byte.MaxValue)
            {
                count++;
            }
        }

        return count;
    }
}
