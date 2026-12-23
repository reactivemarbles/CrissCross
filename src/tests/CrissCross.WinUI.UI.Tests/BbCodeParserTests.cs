// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the trees of <see cref="BbCodeParser"/>.</summary>
public sealed class BbCodeParserTests
{
    /// <summary>Tags and text become nested nodes. A slash at the end closes a tag, but not in an address without quotes. Code is literal.</summary>
    /// <param name="source">The source.</param>
    /// <param name="expected">The expected tree. A tag is its name, its value or attributes, and its children in braces.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", "root{}")]
    [Arguments("text", "root{'text'}")]
    [Arguments("a[b]c[/b]d", "root{'a' b{'c'} 'd'}")]
    [Arguments("[B]x[/b]", "root{b{'x'}}")]
    [Arguments("[ b ]x[/ b ]", "root{b{'x'}}")]
    [Arguments("[b][i]x[/i][/b]", "root{b{i{'x'}}}")]
    [Arguments("[b][i]x[/b]y", "root{b{i{'x'}} 'y'}")]
    [Arguments("[b]x", "root{b{'x'}}")]
    [Arguments("x[/b]", "root{'x' '[/b]'}")]
    [Arguments("[i]x[/b][/i]", "root{i{'x' '[/b]'}}")]
    [Arguments("[b", "root{'[b'}")]
    [Arguments("[]", "root{'[]'}")]
    [Arguments("[/]", "root{'[/]'}")]
    [Arguments("[ ]", "root{'[ ]'}")]
    [Arguments("[!]", "root{'[!]'}")]
    [Arguments("a[br]b[hr]c[line]d", "root{'a' br{} 'b' hr{} 'c' line{} 'd'}")]
    [Arguments("[br/]x", "root{br{} 'x'}")]
    [Arguments("[list][*]a[*]b[/list]", "root{list{*{} 'a' *{} 'b'}}")]
    [Arguments("[b/]x", "root{b{} 'x'}")]
    [Arguments("[b /]x", "root{b{} 'x'}")]
    [Arguments("[code/]x[b]y[/b]", "root{code{} 'x' b{'y'}}")]
    [Arguments("[img=\"a.png\"/]x", "root{img=a.png{} 'x'}")]
    [Arguments("[img=a.png /]x", "root{img=a.png{} 'x'}")]
    [Arguments("[img src=\"a.png\" /]x", "root{img(src=a.png){} 'x'}")]
    [Arguments("[url=https://a.b/]x[/url]y", "root{url=https://a.b/{'x'} 'y'}")]
    [Arguments("[url=/]x[/url]", "root{url=/{'x'}}")]
    [Arguments("[link to=https://a.b/]x[/link]", "root{link(to=https://a.b/){'x'}}")]
    [Arguments("[color=red]x[/color]", "root{color=red{'x'}}")]
    [Arguments("[quote = \"A B\" ]x[/quote]", "root{quote=A B{'x'}}")]
    [Arguments("[quote='A']x[/quote]", "root{quote=A{'x'}}")]
    [Arguments("[quote=\"A']x[/quote]", "root{quote=\"A'{'x'}}")]
    [Arguments("[quote=\"]x[/quote]", "root{quote=\"{'x'}}")]
    [Arguments("[font=]x[/font]", "root{font={'x'}}")]
    [Arguments("[style size=12 color=red]x[/style]", "root{style(size=12 color=red){'x'}}")]
    [Arguments("[style size = '1 2' COLOR=\"red\"]x[/style]", "root{style(size=1 2 COLOR=red){'x'}}")]
    [Arguments("[style size=1 SIZE=2]x[/style]", "root{style(size=2){'x'}}")]
    [Arguments("[style size=]x[/style]", "root{style(size=){'x'}}")]
    [Arguments("[style size=\"12]x[/style]", "root{style(size=12){'x'}}")]
    [Arguments("[style size]x[/style]", "root{style{'x'}}")]
    [Arguments("[style data-x=1 ?]x[/style]", "root{style(data-x=1){'x'}}")]
    [Arguments("[code][b]x[/b][/code]y", "root{code{'[b]x[/b]'} 'y'}")]
    [Arguments("[code=cs]a[0][/CODE]", "root{code=cs{'a[0]'}}")]
    [Arguments("[noparse][b][/noparse]", "root{noparse{'[b]'}}")]
    [Arguments("[c]x", "root{c{'x'}}")]
    [Arguments("[pre][i]", "root{pre{'[i]'}}")]
    [Arguments("[nfo] a [/nfo]", "root{nfo{' a '}}")]
    public async Task Parse_BuildsTheTree(string source, string expected) => await Assert.That(Describe(source)).IsEqualTo(expected);

    /// <summary>An opening tag keeps its source, so an unknown tag can be shown.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Parse_KeepsTheOpeningTag()
    {
        const string tag = "[Foo Bar=1 ]";

        await Assert.That(new BbCodeParser($"{tag}x[/foo]").Parse().Children[0].RawOpeningTag).IsEqualTo(tag);
    }

    /// <summary>The text of a node has no tags.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetText_JoinsTheText() => await Assert.That(new BbCodeParser("a[b]b[i]c[/i][/b][br]d").Parse().GetText()).IsEqualTo("abcd");

    /// <summary>Tags that are nested too deep stay text, so that untrusted text cannot overflow the stack. The tags around them still close.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Parse_LimitsTheDepth()
    {
        const int limit = 32;
        const int depth = 100_000;
        var source = $"{Repeat("[b]", depth)}x{Repeat("[/b]", depth)}y";

        var root = new BbCodeParser(source).Parse();
        var deepest = 0;
        for (var node = root; !node.Children[0].IsText; node = node.Children[0])
        {
            deepest++;
        }

        await Assert.That(deepest).IsEqualTo(limit);
        await Assert.That(root.Children[^1].Text).IsEqualTo("y");
        await Assert.That(root.GetText()).IsEqualTo($"{Repeat("[b]", depth - limit)}x{Repeat("[/b]", depth - limit)}y");
    }

    /// <summary>Missing text is refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructor_RefusesNull() => await Assert.That(static () => new BbCodeParser(null)).Throws<ArgumentNullException>();

    /// <summary>Repeats a text.</summary>
    /// <param name="value">The text.</param>
    /// <param name="count">The number of copies.</param>
    /// <returns>The copies in one text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string Repeat(string value, int count) => new StringBuilder(value.Length * count).Insert(0, value, count).ToString();

    /// <summary>Describes a parsed document.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The tree as text.</returns>
    private static string Describe(string source)
    {
        StringBuilder text = new();
        Describe(new BbCodeParser(source).Parse(), text);
        return text.ToString();
    }

    /// <summary>Describes a node and its children.</summary>
    /// <param name="node">The node.</param>
    /// <param name="text">The text to extend.</param>
    private static void Describe(BbCodeNode node, StringBuilder text)
    {
        if (node.IsText)
        {
            _ = text.Append('\'').Append(node.Text).Append('\'');
            return;
        }

        _ = text.Append(node.Name);
        if (node.Value is not null)
        {
            _ = text.Append('=').Append(node.Value);
        }

        if (node.Attributes.Count > 0)
        {
            _ = text.Append('(').AppendJoin(' ', Array.ConvertAll([.. node.Attributes], static pair => $"{pair.Key}={pair.Value}")).Append(')');
        }

        _ = text.Append('{');
        for (var index = 0; index < node.Children.Count; index++)
        {
            if (index > 0)
            {
                _ = text.Append(' ');
            }

            Describe(node.Children[index], text);
        }

        _ = text.Append('}');
    }
}
