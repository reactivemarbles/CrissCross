// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="BbCodeParser"/> with generated documents.</summary>
public sealed class BbCodeParserPropertyTests
{
    /// <summary>The number of inputs for each property.</summary>
    private const int Iterations = 2_000;

    /// <summary>The longest random text.</summary>
    private const int MaximumLength = 40;

    /// <summary>The most tags beside each other.</summary>
    private const int MaximumTags = 3;

    /// <summary>The depth of a generated document.</summary>
    private const int Depth = 4;

    /// <summary>Any text is parsed, and the text of the tree is never longer than the source.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Parse_NeverFails()
    {
        var inputs = Gen.OneOf(
            Gen.String,
            Gen.String[Gen.Char["[]/=\"' b*x"], 0, MaximumLength],
            Gen.OneOf("[", "]", "[/", "b", "code", "url", "=", "\"", "'", " ", "/]", "[b]", "[/b]", "[code]").Array[0, MaximumLength].Select(string.Concat));

        await Assert
            .That(() => inputs.Sample(
                static source => new BbCodeParser(source).Parse().GetText().Length <= source.Length,
                iter: Iterations,
                threads: 1))
            .ThrowsNothing();
    }

    /// <summary>Text without a complete tag stays one text node.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Parse_KeepsPlainText() =>
        await Assert
            .That(static () => Gen.String[1, MaximumLength].Select(static text => text.Replace(']', '[')).Sample(
                static source => new BbCodeParser(source).Parse().Children is [{ IsText: true } node] && node.Text == source,
                iter: Iterations,
                threads: 1))
            .ThrowsNothing();

    /// <summary>A document that is written from a tree gives the same document again.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Parse_RoundTrips() =>
        await Assert
            .That(static () => CreateDocument(Depth).Sample(
                static source => WriteAll(new BbCodeParser(source).Parse().Children) == source,
                iter: Iterations,
                threads: 1))
            .ThrowsNothing();

    /// <summary>Generates a document with closed tags.</summary>
    /// <param name="depth">The number of nested tags.</param>
    /// <returns>The generator.</returns>
    private static Gen<string> CreateDocument(int depth)
    {
        var text = Gen.String[Gen.Char["ab ]/=\"'"], 0, MaximumLength];
        if (depth == 0)
        {
            return text;
        }

        var tag = Gen.Select(
            Gen.OneOf("b", "i", "url", "foo"),
            Gen.OneOf(string.Empty, "=red", "=https://a.b/", "=a b"),
            CreateDocument(depth - 1),
            text,
            static (name, value, content, after) => $"[{name}{value}]{content}[/{name}]{after}");
        return Gen.Select(text, tag.Array[0, MaximumTags], static (before, tags) => before + string.Concat(tags));
    }

    /// <summary>Writes nodes as source.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns>The source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string WriteAll(IList<BbCodeNode> nodes) => string.Concat(Array.ConvertAll([.. nodes], Write));

    /// <summary>Writes a node as source.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The source.</returns>
    private static string Write(BbCodeNode node)
    {
        if (node.IsText)
        {
            return node.Text!;
        }

        var value = node.Value is null ? string.Empty : $"={node.Value}";
        return $"[{node.Name}{value}]{WriteAll(node.Children)}[/{node.Name}]";
    }
}
