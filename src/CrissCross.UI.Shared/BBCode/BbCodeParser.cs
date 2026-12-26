// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if CRISSCROSS_WINUI
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif
#else
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif
#endif

/// <summary>Parses BBCode, a text format that uses bracketed tags, into a tree for rendering.</summary>
internal sealed class BbCodeParser
{
    /// <summary>The name of the container that holds all top-level nodes.</summary>
    private const string RootTagName = "root";

#if CRISSCROSS_WINUI
    /// <summary>The largest number of open tags inside each other. The tree is read and laid out recursively, so text from outside must not choose its depth.</summary>
    private const int MaximumDepth = 32;
#endif

    /// <summary>Tags whose contents are treated as literal text.</summary>
    private static readonly HashSet<string> RawTags = [with(StringComparer.OrdinalIgnoreCase), "c", "code", "nfo", "noparse", "pre"];

    /// <summary>Tags that do not wait for a closing tag.</summary>
    private static readonly HashSet<string> SelfClosingTags = [with(StringComparer.OrdinalIgnoreCase), "*", "br", "hr", "line"];

    /// <summary>The BBCode source.</summary>
    private readonly string _value;

    /// <summary>Initializes a new instance of the <see cref="BbCodeParser"/> class.</summary>
    /// <param name="value">The input text, which can mix bracketed tags with plain text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    internal BbCodeParser(string? value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Parses tags and plain text into nested nodes in source order.</summary>
    /// <returns>A root node that contains the full document, with no children for empty input.</returns>
    /// <remarks>Closing tags without a matching open tag stay visible as text. Code and other raw-text tags keep their contents verbatim.</remarks>
    internal BbCodeNode Parse()
    {
        Dictionary<string, string> noAttributes = [];
        BbCodeNode root = new(RootTagName, null, noAttributes, string.Empty);
        Stack<BbCodeNode> stack = new();
        stack.Push(root);
        StringBuilder text = new();
#if CRISSCROSS_WINUI
        Dictionary<string, int> tooDeep = [with(StringComparer.Ordinal)];
#endif

        for (var index = 0; index < _value.Length;)
        {
            if (_value[index] != '[' || !TryReadTag(_value, index, out var tag, out var nextIndex))
            {
                _ = text.Append(_value[index]);
                index++;
                continue;
            }

            FlushText(stack.Peek(), text);
            if (tag.IsClosing)
            {
#if CRISSCROSS_WINUI
                CloseTag(stack, tooDeep, in tag);
#else
                CloseTag(stack, in tag);
#endif
                index = nextIndex;
                continue;
            }

#if CRISSCROSS_WINUI
            if (stack.Count > MaximumDepth && !IsLeaf(in tag))
            {
                KeepAsText(stack.Peek(), tooDeep, in tag);
                index = nextIndex;
                continue;
            }
#endif

            BbCodeNode node = new(tag.Name, tag.Value, tag.Attributes, tag.Raw);
            stack.Peek().Children.Add(node);
            index = nextIndex;
            if (tag.IsSelfClosing || SelfClosingTags.Contains(tag.Name))
            {
                continue;
            }

            if (RawTags.Contains(tag.Name))
            {
                index = ReadRawNode(_value, node, nextIndex);
                continue;
            }

            stack.Push(node);
        }

        FlushText(stack.Peek(), text);
        return root;
    }

#if CRISSCROSS_WINUI
    /// <summary>Checks whether a tag cannot hold other tags.</summary>
    /// <param name="tag">The opening tag.</param>
    /// <returns><c>true</c> when nothing can be nested in the tag; otherwise, <c>false</c>.</returns>
    private static bool IsLeaf(in ParsedTag tag) =>
        tag.IsSelfClosing || SelfClosingTags.Contains(tag.Name) || RawTags.Contains(tag.Name);

    /// <summary>Keeps an opening tag as text because it is nested too deep.</summary>
    /// <param name="parent">The node that receives the text.</param>
    /// <param name="tooDeep">The number of such tags by name that still wait for their closing tag.</param>
    /// <param name="tag">The opening tag.</param>
    private static void KeepAsText(BbCodeNode parent, Dictionary<string, int> tooDeep, in ParsedTag tag)
    {
        parent.Children.Add(new(tag.Raw));
        _ = tooDeep.TryGetValue(tag.Name, out var count);
        tooDeep[tag.Name] = count + 1;
    }

#endif

#if CRISSCROSS_WINUI
    /// <summary>Closes nodes through the matching open tag. Keeps the closing tag as text if no node matches.</summary>
    /// <param name="stack">The open nodes, with the document root at the bottom.</param>
    /// <param name="tooDeep">The number of opening tags by name that were kept as text and wait for their closing tag.</param>
    /// <param name="tag">The closing tag whose name is compared without regard to case.</param>
    private static void CloseTag(Stack<BbCodeNode> stack, Dictionary<string, int> tooDeep, in ParsedTag tag)
#else
    /// <summary>Closes nodes through the matching open tag. Keeps the closing tag as text if no node matches.</summary>
    /// <param name="stack">The open nodes, with the document root at the bottom.</param>
    /// <param name="tag">The closing tag whose name is compared without regard to case.</param>
    private static void CloseTag(Stack<BbCodeNode> stack, in ParsedTag tag)
#endif
    {
#if CRISSCROSS_WINUI
        if (tooDeep.TryGetValue(tag.Name, out var count) && count > 0)
        {
            tooDeep[tag.Name] = count - 1;
            stack.Peek().Children.Add(new(tag.Raw));
            return;
        }

#endif

        if (stack.Count <= 1)
        {
            stack.Peek().Children.Add(new(tag.Raw));
            return;
        }

        BbCodeNode? matchingNode = null;
        foreach (var node in stack)
        {
            if (!string.Equals(node.Name, tag.Name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            matchingNode = node;
            break;
        }

        if (matchingNode is null)
        {
            stack.Peek().Children.Add(new(tag.Raw));
            return;
        }

#if CRISSCROSS_WINUI
        tooDeep.Clear();
#endif
        while (stack.Count > 1)
        {
            if (ReferenceEquals(stack.Pop(), matchingNode))
            {
                return;
            }
        }
    }

    /// <summary>Adds buffered text as a child node and clears the buffer.</summary>
    /// <param name="parent">The node that receives the plain-text child.</param>
    /// <param name="text">The pending text. An empty buffer adds no child.</param>
    private static void FlushText(BbCodeNode parent, StringBuilder text)
    {
        if (text.Length == 0)
        {
            return;
        }

        parent.Children.Add(new(text.ToString()));
        _ = text.Clear();
    }

    /// <summary>Reads the name at the beginning of a tag body.</summary>
    /// <param name="body">The text inside the brackets, starting at the first name character.</param>
    /// <returns>The number of consecutive name characters, or zero if the first character is invalid.</returns>
    private static int GetNameLength(string body)
    {
        var length = 0;
        while (length < body.Length && IsNameCharacter(body[length]))
        {
            length++;
        }

        return length;
    }

    /// <summary>Checks whether a character can occur in a tag name.</summary>
    /// <param name="value">The character to check.</param>
    /// <returns><c>true</c> for a letter, digit, asterisk or underscore; otherwise, <c>false</c>.</returns>
    private static bool IsNameCharacter(char value) => char.IsLetterOrDigit(value) || value is '*' or '_';

    /// <summary>Reads named attributes from a tag.</summary>
    /// <param name="source">The text after the tag name that contains name and value pairs.</param>
    /// <returns>The attributes keyed by name without regard to case. The last value for a repeated name wins.</returns>
    private static Dictionary<string, string> ParseAttributes(string source)
    {
        var attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var index = 0;
        while (TryReadAttribute(source, ref index, out var name, out var value))
        {
            attributes[name] = value;
        }

        return attributes;
    }

    /// <summary>Copies the contents of a raw-text tag without parsing them.</summary>
    /// <param name="source">The complete BBCode source.</param>
    /// <param name="node">The open raw-text node that receives the literal content.</param>
    /// <param name="index">The offset just after the opening tag.</param>
    /// <returns>The offset after the closing tag, or the source length if the tag does not close.</returns>
    private static int ReadRawNode(string source, BbCodeNode node, int index)
    {
        var closingTag = $"[/{node.Name}]";
        var closingIndex = source.IndexOf(closingTag, index, StringComparison.OrdinalIgnoreCase);
        var text = closingIndex < 0 ? source[index..] : source[index..closingIndex];
        node.Children.Add(new(text));
        return closingIndex < 0 ? source.Length : closingIndex + closingTag.Length;
    }

    /// <summary>Reads an attribute name and advances the index.</summary>
    /// <param name="source">The attribute source.</param>
    /// <param name="index">The offset to read, advanced to the first character not in the name.</param>
    /// <returns>The name, or an empty string if no name begins at the offset.</returns>
    private static string ReadAttributeName(string source, ref int index)
    {
        var start = index;
        while (index < source.Length && (char.IsLetterOrDigit(source[index]) || source[index] is '_' or '-'))
        {
            index++;
        }

        return source[start..index];
    }

    /// <summary>Reads one named attribute.</summary>
    /// <param name="source">The remaining attribute source.</param>
    /// <param name="index">The offset to scan. On success it advances past the value.</param>
    /// <param name="name">Receives the attribute name if present.</param>
    /// <param name="value">Receives the value without quotes, or an empty string when none was read.</param>
    /// <returns><c>true</c> if a name and equals sign were found; otherwise, <c>false</c>.</returns>
    private static bool TryReadAttribute(string source, ref int index, out string name, out string value)
    {
        SkipWhitespace(source, ref index);
        name = ReadAttributeName(source, ref index);
        value = string.Empty;
        if (name.Length == 0)
        {
            return false;
        }

        SkipWhitespace(source, ref index);
        if (index >= source.Length || source[index] != '=')
        {
            return false;
        }

        index++;
        SkipWhitespace(source, ref index);
        value = ReadAttributeValue(source, ref index);
        return true;
    }

    /// <summary>Reads a quoted or unquoted attribute value.</summary>
    /// <param name="source">The attribute source.</param>
    /// <param name="index">The offset to scan, advanced past the closing quote or to the next unquoted space.</param>
    /// <returns>The value text without quotes, or an empty string when the offset is at the end.</returns>
    private static string ReadAttributeValue(string source, ref int index)
    {
        if (index >= source.Length)
        {
            return string.Empty;
        }

        var quote = source[index] is '\'' or '"' ? source[index] : '\0';
        if (quote != '\0')
        {
            index++;
        }

        var start = index;
        index = FindAttributeValueEnd(source, index, quote);

        var value = source[start..index];
        if (index < source.Length && quote != '\0')
        {
            index++;
        }

        return value;
    }

    /// <summary>Finds the end of an attribute value.</summary>
    /// <param name="source">The attribute source.</param>
    /// <param name="index">The first value character.</param>
    /// <param name="quote">The closing quote character, or a null character to stop at whitespace instead.</param>
    /// <returns>The offset of the closing quote or first unquoted space. If neither appears, returns the source length.</returns>
    private static int FindAttributeValueEnd(string source, int index, char quote)
    {
        while (index < source.Length && (quote == '\0' ? !char.IsWhiteSpace(source[index]) : source[index] != quote))
        {
            index++;
        }

        return index;
    }

    /// <summary>Advances past whitespace.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="index">The offset to scan, advanced to the next non-whitespace character or to the end.</param>
    private static void SkipWhitespace(string source, ref int index)
    {
        while (index < source.Length && char.IsWhiteSpace(source[index]))
        {
            index++;
        }
    }

    /// <summary>Reads a tag at a source position.</summary>
    /// <param name="source">The complete source.</param>
    /// <param name="index">The opening-bracket position.</param>
    /// <param name="tag">Receives the parsed tag on success.</param>
    /// <param name="nextIndex">Receives the offset after the closing bracket, or the input offset on failure.</param>
    /// <returns><c>true</c> if both brackets surround a valid tag name; otherwise, <c>false</c>.</returns>
    private static bool TryReadTag(string source, int index, out ParsedTag tag, out int nextIndex)
    {
        tag = default;
        nextIndex = index;
        var closingBracket = source.IndexOf(']', index + 1);
        if (closingBracket < 0)
        {
            return false;
        }

        var raw = source[index..(closingBracket + 1)];
        var body = raw[1..^1].Trim();
        if (body.Length == 0)
        {
            return false;
        }

        var isClosing = body[0] == '/';
        body = isClosing ? body[1..].Trim() : body;
        var isSelfClosing = body.EndsWith('/') && !EndsInValue(body);
        body = isSelfClosing ? body[..^1].TrimEnd() : body;
        var nameLength = GetNameLength(body);
        if (nameLength == 0)
        {
            return false;
        }

        var name = body[..nameLength].ToLowerInvariant();
        var remainder = body[nameLength..].Trim();
        var value = remainder.StartsWith('=') ? Unquote(remainder[1..].Trim()) : null;
        var attributes = value is null && remainder.Length > 0 ? ParseAttributes(remainder) : [];
        tag = new(name, value, attributes, raw, isClosing, isSelfClosing);
        nextIndex = closingBracket + 1;
        return true;
    }

    /// <summary>Checks whether the last character of a tag belongs to a value without quotes, such as the slash of a web address.</summary>
    /// <param name="body">The text inside the brackets.</param>
    /// <returns><c>true</c> when the tag has a value and no space or quote comes before the last character; otherwise, <c>false</c>.</returns>
    private static bool EndsInValue(string body)
    {
        var separator = body.IndexOf('=');
        if (separator < 0 || separator == body.Length - 1)
        {
            return false;
        }

        var previous = body[..^1][^1];
        return !char.IsWhiteSpace(previous) && previous is not ('"' or '\'');
    }

    /// <summary>Removes matching quote characters around a shorthand value.</summary>
    /// <param name="value">The text after the equals sign in a shorthand tag.</param>
    /// <returns>The inner text if both ends use the same quote character; otherwise, the input unchanged.</returns>
    private static string Unquote(string value) =>
        value.Length >= 2 && ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\''))
            ? value[1..^1]
            : value;

    /// <summary>Represents a tag header read from the source.</summary>
    private readonly struct ParsedTag
    {
        /// <summary>Initializes a new instance of the <see cref="ParsedTag"/> struct.</summary>
        /// <param name="name">The normalized tag name.</param>
        /// <param name="value">The text after an equals sign directly following the tag name, or null if absent.</param>
        /// <param name="attributes">The parsed name and value pairs.</param>
        /// <param name="raw">The exact source text, including the outer brackets.</param>
        /// <param name="isClosing">Whether the tag closes a scope.</param>
        /// <param name="isSelfClosing">Whether the tag is self-closing.</param>
        internal ParsedTag(
            string name,
            string? value,
            IDictionary<string, string> attributes,
            string raw,
            bool isClosing,
            bool isSelfClosing)
        {
            Name = name;
            Value = value;
            Attributes = attributes;
            Raw = raw;
            IsClosing = isClosing;
            IsSelfClosing = isSelfClosing;
        }

        /// <summary>Gets the normalized name used to match opening and closing tags.</summary>
        internal string Name { get; }

        /// <summary>Gets the text after a shorthand equals sign, or <see langword="null"/> if absent.</summary>
        internal string? Value { get; }

        /// <summary>Gets the attribute values keyed by their names.</summary>
        internal IDictionary<string, string> Attributes { get; }

        /// <summary>Gets the tag's exact source text, including the brackets.</summary>
        internal string Raw { get; }

        /// <summary>Gets a value indicating whether the tag closes a scope.</summary>
        internal bool IsClosing { get; }

        /// <summary>Gets a value indicating whether the tag is self-closing.</summary>
        internal bool IsSelfClosing { get; }
    }
}
