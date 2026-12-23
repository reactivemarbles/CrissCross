// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a screen reader is given the places where the text is shown, in each view of the editor.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextAutomationGeometryTests
{
    /// <summary>The number of lines in a long document.</summary>
    private const int LineCount = 60;

    /// <summary>A line that is not at either end.</summary>
    private const int MiddleLine = 30;

    /// <summary>A place in the left half of a letter, as a part of its width.</summary>
    private const double LeftPart = 0.25;

    /// <summary>The text of a line, without its number.</summary>
    private const string Line = "line ";

    /// <summary>The space above the editor.</summary>
    private const double Space = 30;

    /// <summary>The size of the editor.</summary>
    private const double Size = 200;

    /// <summary>Checks the middle of the rectangle of each letter leads back to that letter.</summary>
    /// <param name="mode">The view of the editor.</param>
    /// <param name="isPaged">Whether the editor shows pages.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(RichTextEditMode.Edit, false)]
    [Arguments(RichTextEditMode.Display, false)]
    [Arguments(RichTextEditMode.Edit, true)]
    public async Task Letter_IsWhereItIsShown(RichTextEditMode mode, bool isPaged)
    {
        const string text = "one two";
        var editor = new Editor { EditMode = mode, IsPageLayoutEnabled = isPaged };
        editor.SetHtml(text);
        using var host = new ControlHost(new StackPanel { Children = { new Border { Height = Space }, editor } });
        var bounds = new Rect(editor.Bounds.Size).Translate(editor.TranslatePoint(default, host.Window)!.Value);
        for (var offset = 0; offset < text.Length; offset++)
        {
            var rectangle = editor.GetAutomationRangeRectangles(offset, 1)[0];
            await Assert.That(bounds.Contains(rectangle)).IsTrue();

            // The left half of a letter belongs to the position before it.
            var point = new Point(rectangle.X + (rectangle.Width * LeftPart), rectangle.Center.Y);
            await Assert.That(editor.GetAutomationDocumentPosition(point)).IsEqualTo(offset);
        }
    }

    /// <summary>Checks scrolling to a line shows it at the edge that was asked for, and hides the first line.</summary>
    /// <param name="mode">The view of the editor.</param>
    /// <param name="alignTop">Whether the line goes to the top.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(RichTextEditMode.Edit, true)]
    [Arguments(RichTextEditMode.Edit, false)]
    [Arguments(RichTextEditMode.Display, true)]
    [Arguments(RichTextEditMode.Display, false)]
    public async Task Range_IsScrolledToTheEdge(RichTextEditMode mode, bool alignTop)
    {
        const double tolerance = 12;
        var editor = CreateLongEditor(mode);
        using var host = new ControlHost(editor);
        var start = editor.PlainText.IndexOf($"{Line}{MiddleLine}", StringComparison.Ordinal);
        var end = start + Line.Length;
        await Assert.That(editor.GetAutomationVisibleRectangles(0, Line.Length)).IsNotEmpty();
        await Assert.That(editor.GetAutomationVisibleRectangles(start, Line.Length)).IsEmpty();

        editor.ScrollAutomationRange(start, end, alignTop);
        Dispatcher.UIThread.RunJobs();
        var shown = editor.GetAutomationVisibleRectangles(start, Line.Length);
        await Assert.That(shown).IsNotEmpty();
        var origin = editor.TranslatePoint(default, host.Window)!.Value.Y;
        await Assert.That(Math.Abs(alignTop ? shown[0].Top - origin : origin + Size - shown[0].Bottom)).IsLessThanOrEqualTo(tolerance);
        await Assert.That(editor.GetAutomationVisibleRectangles(0, Line.Length)).IsEmpty();
        await Assert.That(editor.IsAutomationCaretVisible()).IsFalse();

        editor.BringAutomationPositionIntoView(0);
        Dispatcher.UIThread.RunJobs();
        await Assert.That(editor.GetAutomationVisibleRectangles(0, Line.Length)).IsNotEmpty();
        await Assert.That(editor.IsAutomationCaretVisible()).IsTrue();
    }

    /// <summary>Checks the lines that a screen reader moves by cover the whole text in order.</summary>
    /// <param name="mode">The view of the editor.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(RichTextEditMode.Edit)]
    [Arguments(RichTextEditMode.Display)]
    public async Task Lines_CoverTheText(RichTextEditMode mode)
    {
        var editor = CreateLongEditor(mode);
        using var host = new ControlHost(editor);
        var lines = editor.GetAutomationUnitRanges(pages: false);
        await Assert.That(lines.Count).IsEqualTo(LineCount);
        var end = 0;
        for (var index = 0; index < lines.Count; index++)
        {
            await Assert.That(lines[index].Start).IsEqualTo(end);
            await Assert.That(editor.PlainText[lines[index].Start..lines[index].End].TrimEnd()).IsEqualTo($"{Line}{index}");
            end = lines[index].End;
        }

        await Assert.That(end).IsEqualTo(editor.Document.Length);
        await Assert.That(editor.GetAutomationUnitRanges(pages: true)).IsEquivalentTo([(0, editor.Document.Length)]);
    }

    /// <summary>Checks an editor that is not on the screen has no places.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenEditor_HasNoPlaces()
    {
        var editor = CreateLongEditor(RichTextEditMode.Edit);
        await Assert.That(editor.GetAutomationRangeRectangles(0, 1)).IsEmpty();
        await Assert.That(editor.GetAutomationVisibleRectangles(0, 1)).IsEmpty();
        await Assert.That(editor.GetAutomationUnitRanges(pages: false)).IsEmpty();
        await Assert.That(editor.GetAutomationDocumentPosition(default)).IsEqualTo(0);
        await Assert.That(editor.IsAutomationCaretVisible()).IsFalse();
        editor.ScrollAutomationRange(0, 1, alignTop: true);
        await Assert.That(editor.CaretIndex).IsEqualTo(0);
    }

    /// <summary>Creates an editor with more lines than it can show.</summary>
    /// <param name="mode">The view of the editor.</param>
    /// <returns>The editor.</returns>
    private static Editor CreateLongEditor(RichTextEditMode mode)
    {
        var html = new System.Text.StringBuilder();
        for (var index = 0; index < LineCount; index++)
        {
            _ = html.Append(index == 0 ? string.Empty : "<br>").Append(Line).Append(index);
        }

        var editor = new Editor { EditMode = mode, Width = Size, Height = Size };
        editor.SetHtml(html.ToString());
        return editor;
    }
}
