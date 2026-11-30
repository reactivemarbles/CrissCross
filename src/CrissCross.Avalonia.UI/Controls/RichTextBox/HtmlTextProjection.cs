// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Net;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Holds the visible text of an HTML source, with the source position of each visible character.</summary>
internal sealed class HtmlTextProjection
{
    /// <summary>The object replacement character that stands for an image in the visible text.</summary>
    private const string EmbeddedObjectText = "\uFFFC";

    /// <summary>The largest distance, in characters, from the <c>&amp;</c> to the <c>;</c> of an HTML entity that is decoded.</summary>
    private const int MaximumEntityLength = 16;

    /// <summary>Character delimiters that terminate an HTML tag name.</summary>
    private static readonly SearchValues<char> TagNameSeparators = SearchValues.Create(" /\t\r\n");

    /// <summary>HTML block elements whose closing tag contributes a paragraph break.</summary>
    private static readonly HashSet<string> BlockEndTags = [with(StringComparer.OrdinalIgnoreCase), "P", "DIV", "LI", "TR", "H1", "H2", "H3", "H4", "H5", "H6"];

    /// <summary>The source range of each visible character, in text order.</summary>
    private readonly List<RenderedCharacter> _characters;

    /// <summary>Initializes a new instance of the <see cref="HtmlTextProjection"/> class.</summary>
    /// <param name="source">The HTML source.</param>
    /// <param name="text">The visible text taken from the source.</param>
    /// <param name="characters">The source range of each character in <paramref name="text"/>.</param>
    private HtmlTextProjection(string source, string text, List<RenderedCharacter> characters)
    {
        Source = source;
        Text = text;
        _characters = characters;
    }

    /// <summary>Gets the HTML source.</summary>
    internal string Source { get; }

    /// <summary>Gets the visible text taken from the source.</summary>
    internal string Text { get; }

    /// <summary>Gets the number of characters in the visible text.</summary>
    internal int Length => Text.Length;

    /// <summary>Builds the visible text and its source positions from HTML.</summary>
    /// <param name="source">The HTML source. <see langword="null"/> is treated as an empty string.</param>
    /// <returns>The new projection.</returns>
    /// <remarks>
    /// Comments and the content of style, script, template and head elements are skipped.
    /// Line breaks and the end tags of blocks become line endings. A page break becomes a form feed.
    /// Adjacent table cells are separated by a tab. An image becomes one object replacement character. HTML entities are decoded.
    /// </remarks>
    internal static HtmlTextProjection Create(string? source)
    {
        var html = source ?? string.Empty;
        if (html.Length == 0)
        {
            return new(string.Empty, string.Empty, []);
        }

        var text = new StringBuilder(html.Length);
        var characters = new List<RenderedCharacter>(html.Length);
        var index = 0;

        while (index < html.Length)
        {
            if (TryAppendTag(html, ref index, text, characters))
            {
                continue;
            }

            if (TryAppendEntity(html, ref index, text, characters))
            {
                continue;
            }

            AppendLiteral(html, index, text, characters);
            index++;
        }

        return new(html, text.ToString(), characters);
    }

    /// <summary>Gets part of the visible text.</summary>
    /// <param name="start">The zero-based position in the visible text. A value outside the text is moved to the nearest end.</param>
    /// <param name="length">The number of characters wanted. It is shortened to fit the text.</param>
    /// <returns>The text in the range, or an empty string when the range is empty.</returns>
    internal string GetRangeText(int start, int length)
    {
        if (length <= 0 || Length == 0)
        {
            return string.Empty;
        }

        var boundedStart = Math.Clamp(start, 0, Length);
        var boundedLength = Math.Min(length, Length - boundedStart);
        return boundedLength <= 0 ? string.Empty : Text.Substring(boundedStart, boundedLength);
    }

    /// <summary>Converts a range of visible text to the matching range of the HTML source.</summary>
    /// <param name="start">The zero-based position in the visible text.</param>
    /// <param name="length">The number of visible characters. Zero or less asks for an insertion point.</param>
    /// <returns>The source start and length. The length is 0 when the visible range is empty.</returns>
    internal (int Start, int Length) GetSourceRange(int start, int length)
    {
        if (length <= 0 || _characters.Count == 0)
        {
            var insertionOffset = GetSourceInsertionOffset(start);
            return (insertionOffset, 0);
        }

        var boundedStart = Math.Clamp(start, 0, Length);
        var boundedEnd = Math.Clamp(boundedStart + length, boundedStart, Length);
        if (boundedStart >= boundedEnd)
        {
            var insertionOffset = GetSourceInsertionOffset(boundedStart);
            return (insertionOffset, 0);
        }

        var rawStart = _characters[boundedStart].SourceStart;
        var rawEnd = _characters[boundedEnd - 1].SourceEnd;
        return (rawStart, rawEnd - rawStart);
    }

    /// <summary>Finds the HTML source position at which to insert content for a position in the visible text.</summary>
    /// <param name="offset">The zero-based position in the visible text. A value outside the valid range is moved to the nearest end.</param>
    /// <returns>
    /// The source position of the character at <paramref name="offset"/>, or the position after the last visible character at the end.
    /// When there is no visible text, <paramref name="offset"/> is limited to the length of the source.
    /// </returns>
    internal int GetSourceInsertionOffset(int offset)
    {
        if (_characters.Count == 0)
        {
            return Math.Clamp(offset, 0, Source.Length);
        }

        var boundedOffset = Math.Clamp(offset, 0, Length);
        if (boundedOffset == 0)
        {
            return _characters[0].SourceStart;
        }

        return boundedOffset >= Length ? _characters[^1].SourceEnd : _characters[boundedOffset].SourceStart;
    }

    /// <summary>Copies one source character to the visible text and records its position.</summary>
    /// <param name="source">The HTML source.</param>
    /// <param name="sourceIndex">The position of the character in the source.</param>
    /// <param name="text">The visible text builder.</param>
    /// <param name="characters">The source map. A source map lists the source range of each visible character.</param>
    private static void AppendLiteral(
        string source,
        int sourceIndex,
        StringBuilder text,
        List<RenderedCharacter> characters)
    {
        _ = text.Append(source[sourceIndex]);
        characters.Add(new(sourceIndex, sourceIndex + 1));
    }

    /// <summary>Adds visible text that stands for one source range, and records that range for each added character.</summary>
    /// <param name="rendered">The visible text to add.</param>
    /// <param name="sourceStart">The first source position of the range.</param>
    /// <param name="sourceEnd">The source position just after the range.</param>
    /// <param name="text">The visible text builder.</param>
    /// <param name="characters">The source map.</param>
    private static void AppendMapped(
        string rendered,
        int sourceStart,
        int sourceEnd,
        StringBuilder text,
        List<RenderedCharacter> characters)
    {
        foreach (var character in rendered)
        {
            _ = text.Append(character);
            characters.Add(new(sourceStart, sourceEnd));
        }
    }

    /// <summary>Tries to append a mapped tag.</summary>
    /// <param name="source">The source HTML.</param>
    /// <param name="index">The current source index.</param>
    /// <param name="text">The rendered text builder.</param>
    /// <param name="characters">The source map.</param>
    /// <returns><see langword="true"/> when a tag was consumed.</returns>
    private static bool TryAppendTag(
        string source,
        ref int index,
        StringBuilder text,
        List<RenderedCharacter> characters)
    {
        if (source[index] != '<')
        {
            return false;
        }

        if (source.AsSpan(index).StartsWith("<!--", StringComparison.Ordinal))
        {
            var commentEnd = source.IndexOf("-->", index, StringComparison.Ordinal);
            index = commentEnd < 0 ? source.Length : commentEnd + "-->".Length;
            return true;
        }

        var tagEnd = source.IndexOf('>', index);
        if (tagEnd < 0)
        {
            AppendLiteral(source, index, text, characters);
            index++;
            return true;
        }

        var tagContent = source.Substring(index + 1, tagEnd - index - 1).Trim();
        var tagName = GetTagName(tagContent);
        if (IsHiddenElement(tagContent, tagName))
        {
            var closing = source.IndexOf($"</{tagName}", tagEnd + 1, StringComparison.OrdinalIgnoreCase);
            var closingEnd = closing < 0 ? -1 : source.IndexOf('>', closing);
            index = closingEnd < 0 ? source.Length : closingEnd + 1;
            return true;
        }

        if (HasFollowingTableCell(source, tagContent, tagName, tagEnd))
        {
            AppendMapped("\t", index, tagEnd + 1, text, characters);
        }

        AppendKnownTag(tagContent, index, tagEnd + 1, text, characters);
        index = tagEnd + 1;
        return true;
    }

    /// <summary>Determines whether a tag opens non-rendered document content.</summary>
    /// <param name="tag">The tag content.</param>
    /// <param name="name">The element name.</param>
    /// <returns>Whether the element is non-rendered.</returns>
    private static bool IsHiddenElement(string tag, string name) => !tag.StartsWith('/')
        && (name.Equals("style", StringComparison.OrdinalIgnoreCase)
            || name.Equals("script", StringComparison.OrdinalIgnoreCase)
            || name.Equals("template", StringComparison.OrdinalIgnoreCase)
            || name.Equals("head", StringComparison.OrdinalIgnoreCase));

    /// <summary>Determines whether a cell boundary separates adjacent table cells.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="tag">The current tag.</param>
    /// <param name="name">The current element name.</param>
    /// <param name="tagEnd">The current tag boundary.</param>
    /// <returns>Whether a tab separator is required.</returns>
    private static bool HasFollowingTableCell(string source, string tag, string name, int tagEnd)
    {
        if (!tag.StartsWith('/') || !(name.Equals("td", StringComparison.OrdinalIgnoreCase) || name.Equals("th", StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        var next = tagEnd + 1;
        while (next < source.Length && char.IsWhiteSpace(source[next]))
        {
            next++;
        }

        return source.AsSpan(next).StartsWith("<td", StringComparison.OrdinalIgnoreCase)
            || source.AsSpan(next).StartsWith("<th", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Appends the rendered representation for supported tags.</summary>
    /// <param name="tagContent">The tag content.</param>
    /// <param name="sourceStart">The source start offset.</param>
    /// <param name="sourceEnd">The source end offset.</param>
    /// <param name="text">The rendered text builder.</param>
    /// <param name="characters">The source map.</param>
    private static void AppendKnownTag(
        string tagContent,
        int sourceStart,
        int sourceEnd,
        StringBuilder text,
        List<RenderedCharacter> characters)
    {
        if (IsBreakTag(tagContent))
        {
            var pageBreak = tagContent.Contains("break-before:page", StringComparison.OrdinalIgnoreCase)
                || tagContent.Contains("page-break-before:always", StringComparison.OrdinalIgnoreCase);
            AppendMapped(pageBreak ? "\f" : Environment.NewLine, sourceStart, sourceEnd, text, characters);
            return;
        }

        if (IsBlockEndTag(tagContent))
        {
            AppendMapped(Environment.NewLine, sourceStart, sourceEnd, text, characters);
            return;
        }

        if (!IsImageTag(tagContent))
        {
            return;
        }

        AppendMapped(EmbeddedObjectText, sourceStart, sourceEnd, text, characters);
    }

    /// <summary>Tries to append a decoded HTML entity.</summary>
    /// <param name="source">The source HTML.</param>
    /// <param name="index">The current source index.</param>
    /// <param name="text">The rendered text builder.</param>
    /// <param name="characters">The source map.</param>
    /// <returns><see langword="true"/> when an entity was consumed.</returns>
    private static bool TryAppendEntity(
        string source,
        ref int index,
        StringBuilder text,
        List<RenderedCharacter> characters)
    {
        if (source[index] != '&')
        {
            return false;
        }

        var entityEnd = source.IndexOf(';', index);
        if (entityEnd <= index || entityEnd - index > MaximumEntityLength)
        {
            return false;
        }

        var entity = source.Substring(index, entityEnd - index + 1);
        var decoded = WebUtility.HtmlDecode(entity);
        if (string.IsNullOrEmpty(decoded) || decoded == entity)
        {
            return false;
        }

        AppendMapped(decoded, index, entityEnd + 1, text, characters);
        index = entityEnd + 1;
        return true;
    }

    /// <summary>Determines whether a tag is a line break tag.</summary>
    /// <param name="tagContent">The text between the angle brackets of the tag.</param>
    /// <returns><see langword="true"/> when the tag name is <c>br</c>.</returns>
    private static bool IsBreakTag(string tagContent)
    {
        if (string.IsNullOrWhiteSpace(tagContent))
        {
            return false;
        }

        var tagName = GetTagName(tagContent);
        return string.Equals(tagName, "br", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Determines whether a tag closes a block that contributes a paragraph break.</summary>
    /// <param name="tagContent">The tag content.</param>
    /// <returns><see langword="true"/> when the tag contributes a rendered line break.</returns>
    private static bool IsBlockEndTag(string tagContent) =>
        tagContent.StartsWith('/') && BlockEndTags.Contains(GetTagName(tagContent[1..]));

    /// <summary>Determines whether a tag is an opening image tag.</summary>
    /// <param name="tagContent">The text between the angle brackets of the tag.</param>
    /// <returns><see langword="true"/> when the tag name is <c>img</c> and the tag is not an end tag.</returns>
    private static bool IsImageTag(string tagContent)
    {
        if (string.IsNullOrWhiteSpace(tagContent) || tagContent.StartsWith('/'))
        {
            return false;
        }

        var tagName = GetTagName(tagContent);
        return string.Equals(tagName, "img", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Gets a normalized tag name without allocating an intermediate token array.</summary>
    /// <param name="tagContent">The tag content.</param>
    /// <returns>The leading tag token.</returns>
    private static string GetTagName(string tagContent)
    {
        var content = tagContent.AsSpan().TrimStart('/');
        var separatorIndex = content.IndexOfAny(TagNameSeparators);
        return (separatorIndex >= 0 ? content[..separatorIndex] : content).ToString();
    }

    /// <summary>The HTML source range that produced one visible character.</summary>
    /// <param name="SourceStart">The first source position of the range.</param>
    /// <param name="SourceEnd">The source position just after the range.</param>
    private readonly record struct RenderedCharacter(int SourceStart, int SourceEnd);
}
