// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the formatting, selection and content editing members of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>Determines whether the document should be serialized.</summary>
    /// <returns><see langword="true"/> when the current document has content.</returns>
    public bool ShouldSerializeDocument() => !string.IsNullOrWhiteSpace(Document.PlainText);

    /// <summary>Toggles bold formatting on the selection, or on text typed next when there is no selection.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ToggleBold() => ToggleBoldCommand.Execute(null);

    /// <summary>Toggles italic formatting on the selection, or on text typed next when there is no selection.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ToggleItalic() => ToggleItalicCommand.Execute(null);

    /// <summary>Toggles underline formatting on the selection, or on text typed next when there is no selection.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ToggleUnderline() => ToggleUnderlineCommand.Execute(null);

    /// <summary>Toggles strikethrough formatting on the selection, or on text typed next when there is no selection.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ToggleStrikethrough() => ToggleStrikethroughCommand.Execute(null);

    /// <summary>Applies a font family to the selected content. With no selection, it applies to text typed next.</summary>
    /// <param name="fontFamily">The font family name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="fontFamily"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="fontFamily"/> is empty or white space.</exception>
    /// <remarks>Nothing happens when formatting is disabled or the control cannot be edited.</remarks>
    public void SetSelectionFontFamily(string fontFamily)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fontFamily);
        ApplySpanStyleToSelection($"font-family:{fontFamily};");
    }

    /// <summary>Applies a font size to the selected content. With no selection, it applies to text typed next.</summary>
    /// <param name="fontSize">The font size in pixels. It must be finite and above 0.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="fontSize"/> is 0, negative, infinite or not a number.</exception>
    /// <remarks>Nothing happens when formatting is disabled or the control cannot be edited.</remarks>
    public void SetSelectionFontSize(double fontSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fontSize);
        if (!double.IsFinite(fontSize))
        {
            throw new ArgumentOutOfRangeException(nameof(fontSize));
        }

        ApplySpanStyleToSelection($"font-size:{fontSize.ToString(CultureInfo.InvariantCulture)}px;");
    }

    /// <summary>Applies a text color to the selected content, or to text typed next when there is no selection.</summary>
    /// <param name="color">The text color.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetSelectionForeground(in Color color) =>
        ApplySpanStyleToSelection($"color:{color};");

    /// <summary>Applies a highlight color to the selected content, or to text typed next when there is no selection.</summary>
    /// <param name="color">The highlight color.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetSelectionHighlight(in Color color) =>
        ApplySpanStyleToSelection($"background-color:{color};");

    /// <summary>Selects all text.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SelectAll() => SelectAllCommand.Execute(null);

    /// <summary>Selects a range by offset and length.</summary>
    /// <param name="startIndex">The zero-based position in the document text. It is limited to the document length.</param>
    /// <param name="length">The number of positions to select. The end of the range is limited to the document.</param>
    public void Select(int startIndex, int length)
    {
        var max = Document.Length;
        var start = Math.Clamp(startIndex, 0, max);
        var end = Math.Clamp(start + length, 0, max);
        SelectionStart = Math.Min(start, end);
        SelectionEnd = Math.Max(start, end);
        CaretIndex = SelectionEnd;
        ApplySelectionToTextBox();
        SynchronizeSelectionFromIndexes(raiseEvent: true);
        NotifyCommandStateChanged();
    }

    /// <summary>Selects the range between two text pointers. A text pointer marks a position in a document. The pointers may be in either order.</summary>
    /// <param name="start">One end of the selection.</param>
    /// <param name="end">The other end of the selection.</param>
    /// <exception cref="ArgumentNullException"><paramref name="start"/> or <paramref name="end"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A pointer belongs to a different document.</exception>
    public void Select(TextPointer start, TextPointer end)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(end);
        if (!ReferenceEquals(start.Document, Document) || !ReferenceEquals(end.Document, Document))
        {
            throw new InvalidOperationException("Selection pointers must belong to this document.");
        }

        var min = Math.Min(start.Offset, end.Offset);
        var max = Math.Max(start.Offset, end.Offset);
        SelectionStart = min;
        SelectionEnd = max;
        CaretIndex = max;
        ApplySelectionToTextBox();
        SynchronizeSelectionFromIndexes(raiseEvent: true);
        NotifyCommandStateChanged();
    }

    /// <summary>Clears all content as an action that can be undone. Nothing happens when the control cannot be edited.</summary>
    public void Clear()
    {
        if (IsReadOnlyInternal)
        {
            return;
        }

        var before = CaptureHistory();
        SetHtmlCore(string.Empty, resetUndo: false);
        CommitHistory(before);
    }

    /// <summary>Runs the clear formatting command.</summary>
    /// <remarks>With a selection, it clears formatting from the whole document. With no selection, it clears the formatting for text typed next.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearFormatting() => ClearFormattingCommand.Execute(null);

    /// <summary>Appends plain text to the end of the document. It is not added to the undo history.</summary>
    /// <param name="text">The text to append.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    public void AppendText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var encoded = HtmlClipboardUtilities.EncodePlainText(text);
        Document.AppendText(encoded);
        SyncTextFromDocument();
    }

    /// <summary>Appends HTML content to the end of the document. It is not added to the undo history.</summary>
    /// <param name="html">The HTML fragment to append.</param>
    /// <exception cref="ArgumentNullException"><paramref name="html"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="html"/> is empty.</exception>
    public void AppendHtml(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        Document.AppendText(html);
        SyncTextFromDocument();
    }

    /// <summary>Replaces the current content with HTML and clears the undo history.</summary>
    /// <param name="html">The HTML content. May be <see langword="null"/>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetHtml(string? html) => SetHtmlCore(html, resetUndo: true);

    /// <summary>Replaces the current content with plain text and clears the undo history.</summary>
    /// <param name="text">The plain text content. <see langword="null"/> gives empty content.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetPlainText(string? text) => SetHtml(HtmlClipboardUtilities.EncodePlainText(text));

    /// <summary>Replaces the current content with Markdown converted to HTML and clears the undo history.</summary>
    /// <param name="markdown">The Markdown content. <see langword="null"/> or white space gives empty content.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetMarkdown(string? markdown) => SetHtml(MarkdownUtilities.ToHtml(markdown));

    /// <summary>Replaces the current selection with plain text. Nothing happens when the control cannot be edited.</summary>
    /// <param name="text">The replacement text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public void ReplaceSelection(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (IsReadOnlyInternal)
        {
            return;
        }

        ReplaceSelectionWithHtml(EncodeTypedText(text, Math.Min(SelectionStart, SelectionEnd)));
        _typingStylePosition = CaretIndex;
    }

    /// <summary>Replaces the current selection with HTML. Nothing happens when the control cannot be edited.</summary>
    /// <param name="html">The replacement HTML content. An empty string removes the selection.</param>
    /// <exception cref="ArgumentNullException"><paramref name="html"/> is <see langword="null"/>.</exception>
    public void ReplaceSelectionWithHtml(string html)
    {
        ArgumentNullException.ThrowIfNull(html);

        if (IsReadOnlyInternal)
        {
            return;
        }

        if (TryReplaceTrackedSelection(html))
        {
            return;
        }

        var before = CaptureHistory();
        var start = Math.Min(SelectionStart, SelectionEnd);
        var length = Math.Abs(SelectionEnd - SelectionStart);
        Document.Replace(start, length, html);
        SyncTextFromDocument();

        var insertedLength = HtmlTextProjection.Create(html).Length;
        var newCaret = Math.Clamp(start + insertedLength, 0, Document.Length);
        SelectionStart = newCaret;
        SelectionEnd = newCaret;
        CaretIndex = newCaret;
        ApplySelectionToTextBox();
        SynchronizeSelectionFromIndexes(raiseEvent: true);
        CommitHistory(before);
    }
}
