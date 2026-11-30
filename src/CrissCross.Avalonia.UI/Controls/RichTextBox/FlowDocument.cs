// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// A rich text document that wraps a <see cref="RichTextDocument"/> and presents its content as blocks and inline elements.
/// </summary>
[System.Diagnostics.DebuggerDisplay("FlowDocument: {Blocks}")]
public sealed class FlowDocument
{
    /// <summary>The characters that mark a line break in segment text.</summary>
    private static readonly char[] NewLineSeparators = ['\r', '\n'];

    /// <summary>The blocks built from the document segments.</summary>
    private readonly ObservableCollection<Block> _blocks = new();

    /// <summary>The read-only view of the blocks.</summary>
    private readonly ReadOnlyObservableCollection<Block> _readOnlyBlocks;

    /// <summary>The document that holds the content.</summary>
    private readonly RichTextDocument _coreDocument;

    /// <summary>Initializes a new instance of the <see cref="FlowDocument"/> class. It wraps a new, empty rich text document.</summary>
    public FlowDocument()
        : this(new RichTextDocument()) { }

    /// <summary>Initializes a new instance of the <see cref="FlowDocument"/> class.</summary>
    /// <param name="document">The document to wrap.</param>
    /// <exception cref="ArgumentNullException"><paramref name="document"/> is <see langword="null"/>.</exception>
    public FlowDocument(RichTextDocument document)
    {
        _coreDocument = document ?? throw new ArgumentNullException(nameof(document));
        _readOnlyBlocks = new(_blocks);
        Blocks = _readOnlyBlocks;
        SyncBlocks();
    }

    /// <summary>Occurs after a method of this document changes or refreshes the content.</summary>
    public event EventHandler? TextChanged;

    /// <summary>Gets the block collection that represents the current layout.</summary>
    public IReadOnlyList<Block> Blocks { get; }

    /// <summary>Gets the parsed segments for the current document.</summary>
    public IReadOnlyList<TextSegment> Segments => _coreDocument.Segments;

    /// <summary>Gets the number of characters in the rendered document text.</summary>
    public int Length => _coreDocument.Length;

    /// <summary>Gets the rendered plain text for the document.</summary>
    public string PlainText => _coreDocument.RenderedText;

    /// <summary>Gets the underlying markup/plain text.</summary>
    public string Text => _coreDocument.PlainText;

    /// <summary>Gets a pointer to the start of the document.</summary>
    public TextPointer ContentStart => new(this, 0);

    /// <summary>Gets a pointer to the end of the document.</summary>
    public TextPointer ContentEnd => new(this, Length);

    /// <summary>Replaces the document content.</summary>
    /// <param name="text">New markup or plain text.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetText(string? text) => UpdateDocument(() => _coreDocument.SetText(text));

    /// <summary>Appends text to the end of the document.</summary>
    /// <param name="text">The content to append. It must not be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    public void AppendText(string text)
    {
        ArgumentException.ThrowIfNullOrEmpty(text);
        UpdateDocument(() => _coreDocument.AppendText(text));
    }

    /// <summary>Inserts text at the specified offset.</summary>
    /// <param name="offset">The zero-based insertion offset, from 0 to <see cref="Length"/>.</param>
    /// <param name="text">The text to insert. It must not be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="offset"/> is negative or greater than <see cref="Length"/>.</exception>
    public void Insert(int offset, string text)
    {
        ArgumentException.ThrowIfNullOrEmpty(text);
        ValidateOffset(offset, allowEnd: true);
        UpdateDocument(() => _coreDocument.Insert(offset, text));
    }

    /// <summary>Deletes a text range.</summary>
    /// <param name="offset">The zero-based start offset. It must be less than <see cref="Length"/>.</param>
    /// <param name="length">The number of characters to delete.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative or not less than <see cref="Length"/>, or <paramref name="length"/> is negative.
    /// </exception>
    public void Delete(int offset, int length)
    {
        ValidateOffset(offset, allowEnd: false);
        ThrowIfNegative(length, nameof(length));
        UpdateDocument(() => _coreDocument.Delete(offset, length));
    }

    /// <summary>Replaces a text range with new text.</summary>
    /// <param name="offset">The zero-based start offset, from 0 to <see cref="Length"/>.</param>
    /// <param name="length">The number of characters to replace.</param>
    /// <param name="text">The replacement text. The value may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative or greater than <see cref="Length"/>, or <paramref name="length"/> is negative.
    /// </exception>
    public void Replace(int offset, int length, string? text)
    {
        ValidateOffset(offset, allowEnd: true);
        ThrowIfNegative(length, nameof(length));
        UpdateDocument(() => _coreDocument.Replace(offset, length, text));
    }

    /// <summary>Toggles formatting for a specific range.</summary>
    /// <param name="start">The zero-based start offset, from 0 to <see cref="Length"/>.</param>
    /// <param name="length">The length of the range.</param>
    /// <param name="formatType">The formatting to toggle.</param>
    /// <returns><see langword="true"/> if the formatting is applied across the entire range afterwards; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is negative or greater than <see cref="Length"/>, or <paramref name="length"/> is negative.
    /// </exception>
    public bool ToggleFormatting(int start, int length, TextFormatType formatType)
    {
        ValidateOffset(start, allowEnd: true);
        ThrowIfNegative(length, nameof(length));
        var applied = _coreDocument.ToggleFormatting(start, length, formatType);
        SyncBlocks();
        OnTextChanged();
        return applied;
    }

    /// <summary>Removes all formatting, keeping only the textual content.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearFormatting() => UpdateDocument(_coreDocument.ClearFormatting);

    /// <summary>Gets the source HTML fragment for a rendered document range.</summary>
    /// <param name="offset">The rendered start offset.</param>
    /// <param name="length">The rendered range length.</param>
    /// <returns>The source HTML fragment for the requested range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetHtmlRange(int offset, int length) => _coreDocument.GetHtmlRange(offset, length);

    /// <summary>Creates a pointer at the specified offset.</summary>
    /// <param name="offset">The offset relative to <see cref="ContentStart"/>.</param>
    /// <returns>A new <see cref="TextPointer"/> bound to this document.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="offset"/> is negative or greater than <see cref="Length"/>.</exception>
    public TextPointer GetTextPointer(int offset)
    {
        ValidateOffset(offset, allowEnd: true);
        return new(this, offset);
    }

    /// <summary>Gets the text within a pointer range.</summary>
    /// <param name="start">The start pointer.</param>
    /// <param name="end">The end pointer.</param>
    /// <returns>The requested substring, or <see cref="string.Empty"/> when the range is empty.</returns>
    /// <exception cref="ArgumentNullException">A pointer is <see langword="null"/> and the document has text.</exception>
    /// <exception cref="InvalidOperationException">A pointer belongs to a different document and this document has text.</exception>
    public string GetTextRange(TextPointer start, TextPointer end)
    {
        var text = PlainText;
        if (text.Length == 0)
        {
            return string.Empty;
        }

        var (rangeStart, rangeLength) = GetRange(start, end);
        if (rangeStart >= text.Length || rangeLength <= 0)
        {
            return string.Empty;
        }

        var safeLength = Math.Min(rangeLength, text.Length - rangeStart);
        return safeLength <= 0 ? string.Empty : _coreDocument.GetTextRange(rangeStart, safeLength);
    }

    /// <summary>Gets numeric range information represented by two pointers.</summary>
    /// <param name="start">The start pointer.</param>
    /// <param name="end">The end pointer.</param>
    /// <returns>The zero-based start index and length. The two pointers may be given in either order.</returns>
    /// <exception cref="ArgumentNullException">A pointer is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A pointer belongs to a different document.</exception>
    public (int Start, int Length) GetRange(TextPointer start, TextPointer end)
    {
        ValidatePointer(start);
        ValidatePointer(end);
        var rangeStart = Math.Min(start.Offset, end.Offset);
        var rangeEnd = Math.Max(start.Offset, end.Offset);
        return (rangeStart, rangeEnd - rangeStart);
    }

    /// <summary>Rebuilds the block representation from the underlying document.</summary>
    public void Refresh()
    {
        SyncBlocks();
        OnTextChanged();
    }

    /// <summary>Throws if a number is negative.</summary>
    /// <param name="value">The number to check.</param>
    /// <param name="name">The parameter name to report in the exception.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative.</exception>
    private static void ThrowIfNegative(int value, string name)
    {
        if (value >= 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(name);
    }

    /// <summary>Creates a text run with the formatting of a segment.</summary>
    /// <param name="segment">The segment that supplies the formatting.</param>
    /// <param name="text">The text of the run.</param>
    /// <returns>The new run.</returns>
    private static RunInline CreateRun(TextSegment segment, string text)
    {
        var run = new RunInline
        {
            Text = text,
            FontWeight = segment.FontWeight,
            FontStyle = segment.FontStyle,
            FontFamily = segment.FontFamily,
            FontSize = segment.FontSize,
            Foreground = segment.Foreground,
            Background = segment.Background,
        };

        if (segment.TextDecorations is not null)
        {
            foreach (var decoration in segment.TextDecorations)
            {
                run.TextDecorations.Add(decoration);
            }
        }

        return run;
    }

    /// <summary>Creates an inline image from a segment.</summary>
    /// <param name="segment">The image segment.</param>
    /// <returns>The inline image, or <see langword="null"/> if the segment has no image source.</returns>
    private static ImageInline? CreateImageInline(TextSegment segment) => string.IsNullOrWhiteSpace(segment.ImageSource)
        ? null
        : new ImageInline(segment.ImageSource) { Alignment = segment.ImageAlignment, Width = segment.ImageWidth, Height = segment.ImageHeight, };

    /// <summary>Adds the text of a segment to a paragraph as runs, with a line break for each new line.</summary>
    /// <param name="paragraph">The paragraph that receives the runs.</param>
    /// <param name="segment">The text segment.</param>
    private static void AppendRuns(Paragraph paragraph, TextSegment segment)
    {
        if (string.IsNullOrEmpty(segment.Text))
        {
            return;
        }

        var text = segment.Text.AsSpan();
        var index = 0;
        while (index < text.Length)
        {
            var newlineIndex = text[index..].IndexOfAny(NewLineSeparators);
            if (newlineIndex < 0)
            {
                var remaining = text[index..].ToString();
                if (remaining.Length > 0)
                {
                    paragraph.Inlines.Add(CreateRun(segment, remaining));
                }

                break;
            }

            if (newlineIndex > 0)
            {
                var runText = text.Slice(index, newlineIndex).ToString();
                if (runText.Length > 0)
                {
                    paragraph.Inlines.Add(CreateRun(segment, runText));
                }
            }

            paragraph.Inlines.Add(new LineBreakInline());
            index += newlineIndex + 1;

            if (index < text.Length && text[index - 1] == '\r' && text[index] == '\n')
            {
                index++;
            }
        }
    }

    /// <summary>Applies paragraph break metadata.</summary>
    /// <param name="segment">The paragraph break segment.</param>
    /// <param name="paragraph">The current paragraph.</param>
    /// <param name="pendingAlignment">The pending paragraph alignment.</param>
    private static void ApplyParagraphBreak(
        TextSegment segment,
        ref Paragraph? paragraph,
        ref TextAlignment? pendingAlignment)
    {
        if (paragraph is not null && segment.ParagraphAlignment.HasValue)
        {
            paragraph.TextAlignment = segment.ParagraphAlignment.Value;
        }

        paragraph = null;
        pendingAlignment = segment.ParagraphAlignment;
    }

    /// <summary>Appends an image inline when the segment contains a usable image source.</summary>
    /// <param name="paragraph">The target paragraph.</param>
    /// <param name="segment">The image segment.</param>
    private static void AppendImage(Paragraph paragraph, TextSegment segment)
    {
        var imageInline = CreateImageInline(segment);
        if (imageInline is null)
        {
            return;
        }

        paragraph.Inlines.Add(imageInline);
    }

    /// <summary>Checks that an offset is inside the document.</summary>
    /// <param name="offset">The zero-based offset to check.</param>
    /// <param name="allowEnd">Whether the offset may equal the document length.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="offset"/> is outside the allowed range.</exception>
    private void ValidateOffset(int offset, bool allowEnd)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);

        if (allowEnd)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(offset, Length);

            return;
        }

        if (Length != 0 && offset < Length)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(offset));
    }

    /// <summary>Gets the last block if it is a paragraph, or adds a new paragraph.</summary>
    /// <param name="alignment">The alignment to set on the paragraph, or <see langword="null"/> to leave it unchanged.</param>
    /// <returns>The paragraph.</returns>
    private Paragraph EnsureParagraph(TextAlignment? alignment = null)
    {
        Paragraph paragraph;
        if (_blocks.Count == 0 || _blocks[^1] is not Paragraph existing)
        {
            paragraph = new();
            if (alignment.HasValue)
            {
                paragraph.TextAlignment = alignment.Value;
            }

            _blocks.Add(paragraph);
        }
        else
        {
            paragraph = existing;
            if (alignment.HasValue)
            {
                paragraph.TextAlignment = alignment.Value;
            }
        }

        return paragraph;
    }

    /// <summary>Applies a change, rebuilds the blocks and raises <see cref="TextChanged"/>.</summary>
    /// <param name="mutation">The change to apply to the document.</param>
    /// <exception cref="ArgumentNullException"><paramref name="mutation"/> is <see langword="null"/>.</exception>
    private void UpdateDocument(Action mutation)
    {
        ArgumentNullException.ThrowIfNull(mutation);
        mutation();
        SyncBlocks();
        OnTextChanged();
    }

    /// <summary>Clears the blocks and builds them again from the document segments.</summary>
    private void SyncBlocks()
    {
        _blocks.Clear();
        if (Segments.Count == 0)
        {
            return;
        }

        Paragraph? paragraph = null;
        TextAlignment? pendingAlignment = null;

        foreach (var segment in Segments)
        {
            SyncSegment(segment, ref paragraph, ref pendingAlignment);
        }
    }

    /// <summary>Synchronizes one segment into the current block state.</summary>
    /// <param name="segment">The segment to synchronize.</param>
    /// <param name="paragraph">The current paragraph.</param>
    /// <param name="pendingAlignment">The pending paragraph alignment.</param>
    private void SyncSegment(TextSegment segment, ref Paragraph? paragraph, ref TextAlignment? pendingAlignment)
    {
        if (segment.IsParagraphBreak)
        {
            ApplyParagraphBreak(segment, ref paragraph, ref pendingAlignment);
            return;
        }

        paragraph ??= EnsureParagraph(pendingAlignment);
        pendingAlignment = null;

        if (segment.IsLineBreak)
        {
            paragraph.Inlines.Add(new LineBreakInline());
            return;
        }

        if (segment.IsImage)
        {
            AppendImage(paragraph, segment);
            return;
        }

        if (!segment.HasRenderableText)
        {
            return;
        }

        AppendRuns(paragraph, segment);
    }

    /// <summary>Checks that a pointer belongs to this document.</summary>
    /// <param name="pointer">The pointer to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The pointer belongs to a different document.</exception>
    private void ValidatePointer(TextPointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        if (ReferenceEquals(pointer.Document, this))
        {
            return;
        }

        throw new InvalidOperationException("Pointer belongs to a different document.");
    }

    /// <summary>Raises <see cref="TextChanged"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnTextChanged() => TextChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>Base block element.</summary>
    [System.Diagnostics.DebuggerDisplay("Block: {Margin}")]
    public class Block
    {
        /// <summary>Gets or sets the block margin.</summary>
        public Thickness Margin { get; set; } = new(0);

        /// <summary>Gets or sets the text alignment for the block.</summary>
        public TextAlignment TextAlignment { get; set; } = TextAlignment.Left;
    }

    /// <summary>Paragraph block containing inline content.</summary>
    [System.Diagnostics.DebuggerDisplay("Paragraph: {Inlines}")]
    public sealed class Paragraph : Block
    {
        /// <summary>Initializes a new instance of the <see cref="Paragraph"/> class.</summary>
        public Paragraph() => Inlines = [];

        /// <summary>Gets the inline collection associated with this paragraph.</summary>
        public InlineCollection Inlines { get; }
    }

    /// <summary>Base inline element.</summary>
    [System.Diagnostics.DebuggerDisplay("Inline: {FontWeight}")]
    public class Inline
    {
        /// <summary>Gets or sets the font weight.</summary>
        public FontWeight FontWeight { get; set; } = FontWeight.Normal;

        /// <summary>Gets or sets the font style.</summary>
        public FontStyle FontStyle { get; set; } = FontStyle.Normal;

        /// <summary>Gets the text decorations.</summary>
        public TextDecorationCollection TextDecorations { get; } = [];

        /// <summary>Gets or sets the foreground brush.</summary>
        public IBrush? Foreground { get; set; }

        /// <summary>Gets or sets the background brush.</summary>
        public IBrush? Background { get; set; }

        /// <summary>Gets or sets the font family.</summary>
        public FontFamily? FontFamily { get; set; }

        /// <summary>Gets or sets the font size.</summary>
        public double? FontSize { get; set; }
    }

    /// <summary>Represents a run of text.</summary>
    [System.Diagnostics.DebuggerDisplay("RunInline: {Text}")]
    public sealed class RunInline : Inline
    {
        /// <summary>Gets or sets the run text.</summary>
        public string Text { get; set; } = string.Empty;
    }

    /// <summary>Represents a line break.</summary>
    public sealed class LineBreakInline : Inline;

    /// <summary>Represents an inline image.</summary>
    [System.Diagnostics.DebuggerDisplay("ImageInline: {Source}")]
    public sealed class ImageInline : Inline
    {
        /// <summary>Initializes a new instance of the <see cref="ImageInline"/> class.</summary>
        /// <param name="source">The image source string, such as a file path or an address.</param>
        public ImageInline(string source) => Source = source;

        /// <summary>Gets the image source string.</summary>
        public string Source { get; }

        /// <summary>Gets or sets the desired width.</summary>
        public double? Width { get; set; }

        /// <summary>Gets or sets the desired height.</summary>
        public double? Height { get; set; }

        /// <summary>Gets or sets the image alignment.</summary>
        public HorizontalAlignment Alignment { get; set; } = HorizontalAlignment.Center;
    }

    /// <summary>Represents a mutable collection of <see cref="Inline"/> instances.</summary>
    public sealed class InlineCollection : Collection<Inline>;
}
