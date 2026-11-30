// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a document model for rich text content with formatting information.</summary>
[System.Diagnostics.DebuggerDisplay("RichTextDocument: {Segments}")]
public class RichTextDocument
{
    /// <summary>The formatted segments parsed from the content.</summary>
    private readonly List<TextSegment> _segments = [];

    /// <summary>The HTML content.</summary>
    private string _rawText = string.Empty;

    /// <summary>The visible text of the content, with the source position of each character.</summary>
    private HtmlTextProjection _projection = HtmlTextProjection.Create(string.Empty);

    /// <summary>Gets the segments in the document.</summary>
    public IReadOnlyList<TextSegment> Segments => _segments;

    /// <summary>Gets the raw HTML content of the document.</summary>
    public string PlainText => _rawText;

    /// <summary>Gets the rendered plain-text projection of the document.</summary>
    public string RenderedText => _projection.Text;

    /// <summary>Gets the total rendered text length, excluding markup tags.</summary>
    public int Length => _projection.Length;

    /// <summary>Sets the document text, replacing existing content.</summary>
    /// <param name="text">The HTML or Markdown text to set. The document reads it as HTML. <see langword="null"/> empties the document.</param>
    public void SetText(string? text)
    {
        _rawText = text ?? string.Empty;
        RebuildSegments();
    }

    /// <summary>Appends text to the end of the document.</summary>
    /// <param name="text">The HTML fragment to append. A <see langword="null"/> or empty value changes nothing.</param>
    public void AppendText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        _rawText += text;
        RebuildSegments();
    }

    /// <summary>Inserts text at the specified position in the visible text.</summary>
    /// <param name="offset">The position in the visible text. A value outside the valid range is moved to the nearest end.</param>
    /// <param name="text">The HTML fragment to insert. A <see langword="null"/> or empty value changes nothing.</param>
    public void Insert(int offset, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var index = _projection.GetSourceInsertionOffset(offset);
        _rawText = _rawText.Insert(index, text);
        RebuildSegments();
    }

    /// <summary>Deletes a range of visible text and removes empty formatting elements.</summary>
    /// <param name="offset">The start position in the visible text. A position outside the text changes nothing.</param>
    /// <param name="length">The number of characters to delete. Zero or less changes nothing.</param>
    public void Delete(int offset, int length)
    {
        if (length <= 0 || offset < 0 || offset >= _projection.Length)
        {
            return;
        }

        _rawText = RemoveEmptyFormattingElements(HtmlSelectionFragment.Replace(_rawText, offset, length, string.Empty));
        RebuildSegments();
    }

    /// <summary>Replaces a range of visible text with new content and removes empty formatting elements.</summary>
    /// <param name="offset">The start position in the visible text. A value outside the valid range is moved to the nearest end.</param>
    /// <param name="length">The length of the range to replace. A negative value is treated as 0.</param>
    /// <param name="text">The replacement HTML. <see langword="null"/> removes the range.</param>
    public void Replace(int offset, int length, string? text)
    {
        _rawText = RemoveEmptyFormattingElements(HtmlSelectionFragment.Replace(
            _rawText,
            Math.Clamp(offset, 0, _projection.Length),
            Math.Max(0, length),
            text ?? string.Empty));
        RebuildSegments();
    }

    /// <summary>Toggles formatting for a range of text by wrapping the HTML selection with tags.</summary>
    /// <param name="start">The start offset.</param>
    /// <param name="length">The length of the range.</param>
    /// <param name="formatType">The formatting to toggle.</param>
    /// <returns>True when formatting ends up applied for the whole range.</returns>
    public bool ToggleFormatting(int start, int length, TextFormatType formatType)
    {
        var (content, applied) = HtmlFormattingHelper.Toggle(_rawText, start, length, formatType);
        if (content is null)
        {
            return false;
        }

        _rawText = content;
        RebuildSegments();
        return applied;
    }

    /// <summary>Clears all formatting from the whole document and keeps the visible text.</summary>
    public void ClearFormatting()
    {
        _rawText = HtmlClipboardUtilities.EncodePlainText(_projection.Text);
        RebuildSegments();
    }

    /// <summary>Gets rendered text for a document range.</summary>
    /// <param name="offset">The rendered start offset.</param>
    /// <param name="length">The rendered range length.</param>
    /// <returns>The rendered text in the requested range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetTextRange(int offset, int length) => _projection.GetRangeText(offset, length);

    /// <summary>Gets the source HTML fragment for a rendered document range.</summary>
    /// <param name="offset">The rendered start offset.</param>
    /// <param name="length">The rendered range length.</param>
    /// <returns>The source HTML fragment for the requested range.</returns>
    public string GetHtmlRange(int offset, int length)
    {
        if (length <= 0 || string.IsNullOrEmpty(_rawText))
        {
            return string.Empty;
        }

        var (sourceStart, sourceLength) = _projection.GetSourceRange(offset, length);
        if (sourceLength <= 0 || sourceStart < 0 || sourceStart >= _rawText.Length)
        {
            return string.Empty;
        }

        var safeLength = Math.Min(sourceLength, _rawText.Length - sourceStart);
        return safeLength <= 0 ? string.Empty : _rawText.Substring(sourceStart, safeLength);
    }

    /// <summary>Removes empty bold, italic, underline and strikethrough elements, including ones that become empty during removal.</summary>
    /// <param name="text">The HTML to clean.</param>
    /// <returns>The cleaned HTML.</returns>
    private static string RemoveEmptyFormattingElements(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var cleaned = text;
        string previous;
        do
        {
            previous = cleaned;
            cleaned = cleaned
                .Replace("<strong></strong>", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("<b></b>", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("<em></em>", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("<i></i>", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("<u></u>", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("<s></s>", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("<strike></strike>", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("<del></del>", string.Empty, StringComparison.OrdinalIgnoreCase);
        }
        while (!string.Equals(previous, cleaned, StringComparison.Ordinal));

        return cleaned;
    }

    /// <summary>Parses the content again to rebuild the segments and the visible text.</summary>
    private void RebuildSegments()
    {
        _segments.Clear();
        _projection = HtmlTextProjection.Create(_rawText);
        var parsed = HtmlContentParser.Parse(_rawText);
        if (parsed.Count == 0)
        {
            return;
        }

        _segments.AddRange(parsed);
    }
}
