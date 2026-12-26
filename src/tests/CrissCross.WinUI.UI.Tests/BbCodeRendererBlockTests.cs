// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks block elements rendered from BBCode.</summary>
public sealed partial class BbCodeRendererTests
{
    /// <summary>Code preserves literal markup and optionally identifies its language.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_CodePreservesLiteralTextAndLanguage()
    {
        object? plainTooltip = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[code=csharp][b]literal[/b][/code][pre]plain[/pre]");
            var code = (Microsoft.UI.Xaml.Controls.TextBlock)((Microsoft.UI.Xaml.Controls.Border)((InlineUIContainer)span.Inlines[0]).Child).Child;
            var plain = (Microsoft.UI.Xaml.Controls.TextBlock)((Microsoft.UI.Xaml.Controls.Border)((InlineUIContainer)span.Inlines[1]).Child).Child;
            await Assert.That(code.Text).IsEqualTo("[b]literal[/b]");
            await Assert.That(code.FontFamily.Source).IsEqualTo("Consolas");
            await Assert.That(ToolTipService.GetToolTip(code)).IsEqualTo("Language: csharp");
            await Assert.That(plain.Text).IsEqualTo("plain");
            plainTooltip = ToolTipService.GetToolTip(plain);
        });

        await Assert.That(plainTooltip).IsNull();
    }

    /// <summary>Anonymous quotes omit the author and untitled spoilers use their default header.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_AnonymousQuoteAndUntitledSpoiler()
    {
        var expanded = true;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[q]quoted[/q][hide]secret[/hide]");
            var quote = (Microsoft.UI.Xaml.Controls.Border)((InlineUIContainer)span.Inlines[0]).Child;
            var quoteContent = (Microsoft.UI.Xaml.Controls.StackPanel)quote.Child;
            var spoiler = (Expander)((InlineUIContainer)span.Inlines[1]).Child;
            await Assert.That(quoteContent.Children.Count).IsEqualTo(1);
            await Assert.That(((Run)((Paragraph)((RichTextBlock)quoteContent.Children[0]).Blocks[0]).Inlines[0]).Text).IsEqualTo("quoted");
            await Assert.That(spoiler.Header).IsEqualTo("Spoiler");
            expanded = spoiler.IsExpanded;
        });

        await Assert.That(expanded).IsFalse();
    }

    /// <summary>Unordered and custom lists show their marker and keep item content in order.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_ListsUseConfiguredMarkers()
    {
        var secondItem = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[ul][li]first[/li][/ul][list=A][*]alpha[*]beta[/list]");
            var unordered = (Microsoft.UI.Xaml.Controls.StackPanel)((InlineUIContainer)span.Inlines[0]).Child;
            var ordered = (Microsoft.UI.Xaml.Controls.StackPanel)((InlineUIContainer)span.Inlines[1]).Child;
            var bullet = (Microsoft.UI.Xaml.Controls.Grid)unordered.Children[0];
            var first = (Microsoft.UI.Xaml.Controls.Grid)ordered.Children[0];
            var second = (Microsoft.UI.Xaml.Controls.Grid)ordered.Children[1];
            await Assert.That(((Microsoft.UI.Xaml.Controls.TextBlock)bullet.Children[0]).Text).IsEqualTo("• ");
            await Assert.That(((Microsoft.UI.Xaml.Controls.TextBlock)first.Children[0]).Text).IsEqualTo("A. ");
            await Assert.That(((Microsoft.UI.Xaml.Controls.TextBlock)second.Children[0]).Text).IsEqualTo("B. ");
            secondItem = ((Run)((Paragraph)((RichTextBlock)second.Children[1]).Blocks[0]).Inlines[0]).Text;
        });

        await Assert.That(secondItem).IsEqualTo("beta");
    }

    /// <summary>Pipe tables create plain text cells and grow to fit wider rows.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_PipeTableUsesTextCellsAndUnevenRows()
    {
        const int TableSize = 2;
        const int CellCount = 3;
        var lastCellText = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[pipes]| one |\n| two | three |[/pipes]");
            var table = (Microsoft.UI.Xaml.Controls.Grid)((InlineUIContainer)span.Inlines[0]).Child;
            var cell = (RichTextBlock)((Microsoft.UI.Xaml.Controls.Border)table.Children[2]).Child;
            await Assert.That(table.RowDefinitions.Count).IsEqualTo(TableSize);
            await Assert.That(table.ColumnDefinitions.Count).IsEqualTo(TableSize);
            await Assert.That(table.Children.Count).IsEqualTo(CellCount);
            await Assert.That(Microsoft.UI.Xaml.Controls.Grid.GetRow((FrameworkElement)table.Children[2])).IsEqualTo(1);
            await Assert.That(Microsoft.UI.Xaml.Controls.Grid.GetColumn((FrameworkElement)table.Children[2])).IsEqualTo(1);
            await Assert.That(cell.FontWeight).IsEqualTo(FontWeights.Normal);
            lastCellText = ((Run)((Paragraph)cell.Blocks[0]).Inlines[0]).Text;
        });

        await Assert.That(lastCellText).IsEqualTo("three");
    }

    /// <summary>Media blocks expose safe links and show unsupported addresses as text.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_MediaUsesSafeLinkOrPlainText()
    {
        var unsafeText = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[youtube]example[/youtube][video]javascript:bad[/video]");
            var safe = (RichTextBlock)((Microsoft.UI.Xaml.Controls.Border)((InlineUIContainer)span.Inlines[0]).Child).Child;
            var unsafeContent = (RichTextBlock)((Microsoft.UI.Xaml.Controls.Border)((InlineUIContainer)span.Inlines[1]).Child).Child;
            var link = (Hyperlink)((Paragraph)safe.Blocks[0]).Inlines[0];
            await Assert.That(((Run)link.Inlines[0]).Text).IsEqualTo("▶ Open youtube media");
            unsafeText = ((Run)((Paragraph)unsafeContent.Blocks[0]).Inlines[0]).Text;
        });

        await Assert.That(unsafeText).IsEqualTo("javascript:bad");
    }

    /// <summary>Nested blur uses a single inner layer and applies the specified color.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_NestedBlurUsesSingleInnerLayer()
    {
        var nestedText = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[blur=red][blur]hidden[/blur][/blur]");
            var outer = (Microsoft.UI.Xaml.Controls.Grid)((InlineUIContainer)span.Inlines[0]).Child;
            var outerCopy = (RichTextBlock)outer.Children[0];
            var inner = (Microsoft.UI.Xaml.Controls.Grid)((InlineUIContainer)((Paragraph)outerCopy.Blocks[0]).Inlines[0]).Child;
            await Assert.That(((SolidColorBrush)outerCopy.Foreground).Color).IsEqualTo(Microsoft.UI.Colors.Red);
            await Assert.That(inner.Children.Count).IsEqualTo(1);
            nestedText = ((Run)((Paragraph)((RichTextBlock)inner.Children[0]).Blocks[0]).Inlines[0]).Text;
        });

        await Assert.That(nestedText).IsEqualTo("hidden");
    }

    /// <summary>Unwrapped structural tags display their content and unknown tags remain readable as text.</summary>
    /// <param name="markup">The input without a containing layout block.</param>
    /// <param name="expected">The inline text the user can read.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[*]item", "item")]
    [Arguments("[li]item[/li]", "item")]
    [Arguments("[row]cell[/row]", "cell")]
    [Arguments("[tr]cell[/tr]", "cell")]
    [Arguments("[td]cell[/td]", "cell")]
    [Arguments("[th]header[/th]", "header")]
    [Arguments("[noparse][b]raw[/b][/noparse]", "[b]raw[/b]")]
    [Arguments("[custom]payload[/custom]", "[custom]payload[/custom]")]
    public async Task Render_StandaloneStructureKeepsReadableText(string markup, string expected)
    {
        var text = await WinUiThread.Run(() =>
        {
            var span = Render(markup);
            var value = new System.Text.StringBuilder();
            foreach (var inline in span.Inlines)
            {
                _ = value.Append(((Run)inline).Text);
            }

            return value.ToString();
        });

        await Assert.That(text).IsEqualTo(expected);
    }

    /// <summary>Link aliases produce the same clickable text as the URL tag.</summary>
    /// <param name="markup">The link to render.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[link=https://example.com]address[/link]")]
    [Arguments("[email=hello@example.com]address[/email]")]
    [Arguments("[mail=hello@example.com]address[/mail]")]
    public async Task Render_LinkAliasesKeepTheirCaption(string markup)
    {
        var text = await WinUiThread.Run(() => ((Run)((Hyperlink)Render(markup).Inlines[0]).Inlines[0]).Text);

        await Assert.That(text).IsEqualTo("address");
    }
}
