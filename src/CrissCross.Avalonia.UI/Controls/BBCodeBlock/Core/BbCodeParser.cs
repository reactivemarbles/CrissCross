// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
namespace CrissCross.Avalonia.UI.Controls.BBCode;
#endif

/// <summary>Turns BBCode, a markup that uses tags in square brackets, into a tree of nodes. Text that is not a valid tag is kept as text.</summary>
internal sealed class BbCodeParser
{
    /// <summary>The name of the root node that the parser adds to hold the whole document.</summary>
    private const string RootTagName = "root";

    /// <summary>The BBCode text to parse.</summary>
    private readonly string _source;

    /// <summary>Initializes a new instance of the <see cref="BbCodeParser"/> class.</summary>
    /// <param name="source">The BBCode text to parse. It may be empty but not <see langword="null"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
    internal BbCodeParser(string source) => _source = source ?? throw new ArgumentNullException(nameof(source));

    /// <summary>Parses the BBCode text into a tree of tag and text nodes. A tag with no closing tag stays open to the end of the text.</summary>
    /// <returns>A new root node that holds the parsed content as its children.</returns>
    internal BbCodeNode Parse()
    {
        var root = new BbCodeNode(RootTagName, null, string.Empty);
        var stack = new Stack<BbCodeNode>();
        stack.Push(root);
        var text = new StringBuilder();

        for (var index = 0; index < _source.Length;)
        {
            if (_source[index] != '[' || !TryReadTag(index, out var tag, out var nextIndex))
            {
                _ = text.Append(_source[index]);
                index++;
                continue;
            }

            FlushText(stack.Peek(), text);
            if (tag.IsClosing)
            {
                CloseTag(stack, in tag);
            }
            else
            {
                var node = new BbCodeNode(tag.Name, tag.Value, tag.Raw);
                stack.Peek().Children.Add(node);
                if (!tag.IsSelfClosing && tag.Name != "br")
                {
                    stack.Push(node);
                }
            }

            index = nextIndex;
        }

        FlushText(stack.Peek(), text);
        return root;
    }

    /// <summary>Closes the nearest open tag with the same name, and any tags opened inside it. An unmatched closing tag is kept as text.</summary>
    /// <param name="stack">The open tag nodes, with the most recently opened on top and the root at the bottom.</param>
    /// <param name="tag">The closing tag.</param>
    private static void CloseTag(Stack<BbCodeNode> stack, in ParsedTag tag)
    {
        BbCodeNode? matchingNode = null;
        var scopesAboveMatch = 0;
        foreach (var node in stack)
        {
            if (string.Equals(node.Name, tag.Name, StringComparison.OrdinalIgnoreCase))
            {
                matchingNode = node;
                break;
            }

            scopesAboveMatch++;
        }

        if (matchingNode is null || scopesAboveMatch == stack.Count - 1)
        {
            stack.Peek().Children.Add(new(tag.Raw));
            return;
        }

        for (var scopesToClose = scopesAboveMatch + 1; scopesToClose > 0; scopesToClose--)
        {
            _ = stack.Pop();
        }
    }

    /// <summary>Adds any collected text to a node as a new child, then clears the buffer.</summary>
    /// <param name="parent">The node that receives the text.</param>
    /// <param name="text">The buffer of collected text. Nothing happens when it is empty.</param>
    private static void FlushText(BbCodeNode parent, StringBuilder text)
    {
        if (text.Length <= 0)
        {
            return;
        }

        parent.Children.Add(new(text.ToString()));
        _ = text.Clear();
    }

    /// <summary>Tries to read a tag that starts at a position in the source text.</summary>
    /// <param name="index">The position of the opening square bracket.</param>
    /// <param name="tag">When this method returns <see langword="true"/>, the parsed tag.</param>
    /// <param name="nextIndex">The position after the tag. It equals <paramref name="index"/> when no tag is found.</param>
    /// <returns><see langword="true"/> if a valid tag was found; otherwise, <see langword="false"/>.</returns>
    private bool TryReadTag(int index, out ParsedTag tag, out int nextIndex)
    {
        tag = default;
        nextIndex = index;
        var closingBracket = _source.IndexOf(']', index + 1);
        if (closingBracket < 0)
        {
            return false;
        }

        var raw = _source[index..(closingBracket + 1)];
        if (!TagParser.TryParse(raw, out tag))
        {
            return false;
        }

        nextIndex = closingBracket + 1;
        return true;
    }

    /// <summary>Holds the parts of one parsed tag.</summary>
    /// <param name="Name">The tag name in lower case.</param>
    /// <param name="Value">The value after the equals sign, with matching quotes removed, or <see langword="null"/> when there is none.</param>
    /// <param name="Raw">The original tag text, including the square brackets.</param>
    /// <param name="IsClosing">Whether the tag starts with a slash and closes an open tag.</param>
    /// <param name="IsSelfClosing">Whether the tag ends with a slash and holds no content.</param>
    private readonly record struct ParsedTag(string Name, string? Value, string Raw, bool IsClosing, bool IsSelfClosing);

    /// <summary>Reads the text of a single BBCode tag.</summary>
    private static class TagParser
    {
        /// <summary>Tries to parse tag text such as <c>[b]</c> or <c>[/b]</c>. A name may use letters, digits, asterisks and underscores.</summary>
        /// <param name="raw">The tag text, including the square brackets.</param>
        /// <param name="tag">When this method returns <see langword="true"/>, the parsed tag.</param>
        /// <returns><see langword="true"/> if the text has a valid tag name; otherwise, <see langword="false"/>.</returns>
        internal static bool TryParse(string raw, out ParsedTag tag)
        {
            tag = default;
            var body = raw[1..^1].Trim();
            if (body.Length == 0)
            {
                return false;
            }

            var isClosing = body[0] == '/';
            body = isClosing ? body[1..].Trim() : body;
            var isSelfClosing = body.EndsWith('/');
            body = isSelfClosing ? body[..^1].TrimEnd() : body;
            var nameLength = 0;
            while (nameLength < body.Length && (char.IsLetterOrDigit(body[nameLength]) || body[nameLength] is '*' or '_'))
            {
                nameLength++;
            }

            if (nameLength == 0)
            {
                return false;
            }

            var name = body[..nameLength].ToLowerInvariant();
            var remainder = body[nameLength..].Trim();
            tag = new(name, remainder.StartsWith('=') ? Unquote(remainder[1..].Trim()) : null, raw, isClosing, isSelfClosing);
            return true;
        }

        /// <summary>Removes one pair of matching single or double quotes around a value.</summary>
        /// <param name="value">The tag value, which may be quoted.</param>
        /// <returns>The value without the outer quotes, or the value unchanged when it has no matching pair.</returns>
        private static string Unquote(string value) =>
            value.Length >= 2 && ((value[0] == '\"' && value[^1] == '\"') || (value[0] == '\'' && value[^1] == '\''))
                ? value[1..^1]
                : value;
    }
}
