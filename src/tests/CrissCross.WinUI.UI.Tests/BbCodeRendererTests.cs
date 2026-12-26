// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the WinUI elements produced for BBCode.</summary>
public sealed partial class BbCodeRendererTests
{
    /// <summary>The DefaultSeparatorWidth test value.</summary>
    private const double DefaultSeparatorWidth = 240D;

    /// <summary>The StyledFontSize test value.</summary>
    private const double StyledFontSize = 20D;

    /// <summary>The AvailableWidth test value.</summary>
    private const double AvailableWidth = 500D;

    /// <summary>The DefaultBlockWidth test value.</summary>
    private const double DefaultBlockWidth = 320D;

    /// <summary>The DefaultFontSize test value.</summary>
    private const double DefaultFontSize = 14D;

    /// <summary>Formatting tags create nested styled spans and preserve their text.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_FormatsInlineText()
    {
        string? observation = default;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[b]bold [i]italic[/i][/b][br][style size=20 color=red font=Consolas]styled[/style]");
            var bold = (Span)span.Inlines[0];
            var italic = (Span)bold.Inlines[1];
            var styled = (Span)span.Inlines[2];
            await Assert.That(bold.FontWeight).IsEqualTo(FontWeights.Bold);
            await Assert.That(((Run)bold.Inlines[0]).Text).IsEqualTo("bold ");
            await Assert.That(italic.FontStyle).IsEqualTo(Windows.UI.Text.FontStyle.Italic);
            await Assert.That(((Run)italic.Inlines[0]).Text).IsEqualTo("italic");
            await Assert.That(span.Inlines[1] is LineBreak).IsTrue();
            await Assert.That(styled.FontSize).IsEqualTo(StyledFontSize);
            await Assert.That(((SolidColorBrush)styled.Foreground).Color).IsEqualTo(Microsoft.UI.Colors.Red);
            observation = styled.FontFamily.Source;
        });
        await Assert.That(observation).IsEqualTo("Consolas");
    }

    /// <summary>Formatting aliases and typography tags produce the corresponding inline styles.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_FormatsAliasesAndTypography()
    {
        var inlineCount = 0;
        await WinUiThread.Run(async () =>
        {
            var span = Render(
                "[strong]bold[/strong][em]italic[/em][ins]under[/ins][del]strike[/del][sup]up[/sup][sub]down[/sub]"
                + "[color=blue]blue[/color][font=Consolas]fixed[/font][size=20]large[/size]");
            await Assert.That(((Span)span.Inlines[0]).FontWeight).IsEqualTo(FontWeights.Bold);
            await Assert.That(((Span)span.Inlines[1]).FontStyle).IsEqualTo(Windows.UI.Text.FontStyle.Italic);
            await Assert.That(((Span)span.Inlines[2]).TextDecorations).IsEqualTo(Windows.UI.Text.TextDecorations.Underline);
            await Assert.That(((Span)span.Inlines[3]).TextDecorations).IsEqualTo(Windows.UI.Text.TextDecorations.Strikethrough);
            await Assert.That(Typography.GetVariants((Span)span.Inlines[4])).IsEqualTo(FontVariants.Superscript);
            await Assert.That(Typography.GetVariants((Span)span.Inlines[5])).IsEqualTo(FontVariants.Subscript);
            await Assert.That(((SolidColorBrush)((Span)span.Inlines[6]).Foreground).Color).IsEqualTo(Microsoft.UI.Colors.Blue);
            await Assert.That(((Span)span.Inlines[7]).FontFamily.Source).IsEqualTo("Consolas");
            await Assert.That(((Span)span.Inlines[8]).FontSize).IsEqualTo(StyledFontSize);
            inlineCount = span.Inlines.Count;
        });

        const int ExpectedInlineCount = 9;
        await Assert.That(inlineCount).IsEqualTo(ExpectedInlineCount);
    }

    /// <summary>Images retain their dimensions and caption, while disallowed sources do not load.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_ImagesExposeAllowedSourcesAndCaptions()
    {
        const double ImageWidth = 30D;
        const double ImageHeight = 20D;
        bool unavailableSource = default;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[img src=ms-appx:///Assets/example.png alt=Cat width=30 height=20][/img][img]file:///c:/private.png[/img]");
            var valid = (Microsoft.UI.Xaml.Controls.StackPanel)((InlineUIContainer)span.Inlines[0]).Child;
            var image = (Microsoft.UI.Xaml.Controls.Image)valid.Children[0];
            var invalid = (Microsoft.UI.Xaml.Controls.StackPanel)((InlineUIContainer)span.Inlines[1]).Child;
            var unavailable = (Microsoft.UI.Xaml.Controls.Image)invalid.Children[0];
            await Assert.That(((BitmapImage)image.Source).UriSource.AbsoluteUri).IsEqualTo("ms-appx:///Assets/example.png");
            await Assert.That(image.Width).IsEqualTo(ImageWidth);
            await Assert.That(image.Height).IsEqualTo(ImageHeight);
            await Assert.That(AutomationProperties.GetName(image)).IsEqualTo("Cat");
            await Assert.That(((Microsoft.UI.Xaml.Controls.TextBlock)valid.Children[1]).Text).IsEqualTo("Cat");
            await Assert.That(invalid.Children.Count).IsEqualTo(1);
            unavailableSource = unavailable.Source is null;
        });

        await Assert.That(unavailableSource).IsTrue();
    }

    /// <summary>Lists and tables lay out markers and cells in their corresponding rows.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_ListsAndTablesArrangeTheirContents()
    {
        string? observation = default;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[ol][li]one[/li][li]two[/li][/ol][table][tr][th]A[/th][th]B[/th][/tr][tr][td]1[/td][td]2[/td][/tr][/table]");
            var list = (Microsoft.UI.Xaml.Controls.StackPanel)((InlineUIContainer)span.Inlines[0]).Child;
            var firstRow = (Microsoft.UI.Xaml.Controls.Grid)list.Children[0];
            var secondRow = (Microsoft.UI.Xaml.Controls.Grid)list.Children[1];
            const int TableDimension = 2;
            var table = (Microsoft.UI.Xaml.Controls.Grid)((InlineUIContainer)span.Inlines[1]).Child;
            var header = (RichTextBlock)((Microsoft.UI.Xaml.Controls.Border)table.Children[0]).Child;
            var cell = (RichTextBlock)((Microsoft.UI.Xaml.Controls.Border)table.Children[3]).Child;
            await Assert.That(((Microsoft.UI.Xaml.Controls.TextBlock)firstRow.Children[0]).Text).IsEqualTo("1. ");
            await Assert.That(((Microsoft.UI.Xaml.Controls.TextBlock)secondRow.Children[0]).Text).IsEqualTo("2. ");
            await Assert.That(Microsoft.UI.Xaml.Controls.Grid.GetColumn((FrameworkElement)firstRow.Children[1])).IsEqualTo(1);
            await Assert.That(table.RowDefinitions.Count).IsEqualTo(TableDimension);
            await Assert.That(table.ColumnDefinitions.Count).IsEqualTo(TableDimension);
            await Assert.That(Microsoft.UI.Xaml.Controls.Grid.GetRow((FrameworkElement)table.Children[3])).IsEqualTo(1);
            await Assert.That(Microsoft.UI.Xaml.Controls.Grid.GetColumn((FrameworkElement)table.Children[3])).IsEqualTo(1);
            await Assert.That(header.FontWeight).IsEqualTo(FontWeights.SemiBold);
            observation = ((Run)((Paragraph)cell.Blocks[0]).Inlines[0]).Text;
        });
        await Assert.That(observation).IsEqualTo("2");
    }

    /// <summary>Quotes, spoilers, headings and ratings expose their text and accessibility information.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_BlocksExposeContentAndAccessibility()
    {
        string? observation = default;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[quote=Alex]hello[/quote][spoiler=Details]secret[/spoiler][h2]Title[/h2][rate=3][/rate]");
            var quote = (Microsoft.UI.Xaml.Controls.Border)((InlineUIContainer)span.Inlines[0]).Child;
            var content = (Microsoft.UI.Xaml.Controls.StackPanel)quote.Child;
            var spoiler = (Expander)((InlineUIContainer)span.Inlines[1]).Child;
            var heading = (RichTextBlock)((InlineUIContainer)span.Inlines[2]).Child;
            var rating = (Microsoft.UI.Xaml.Controls.TextBlock)((InlineUIContainer)span.Inlines[3]).Child;
            await Assert.That(((Microsoft.UI.Xaml.Controls.TextBlock)content.Children[0]).Text).IsEqualTo("Alex wrote:");
            await Assert.That(spoiler.Header).IsEqualTo("Details");
            await Assert.That(spoiler.IsExpanded).IsFalse();
            spoiler.IsExpanded = true;
            await Assert.That(spoiler.IsExpanded).IsTrue();
            await Assert.That(((Run)((Paragraph)((RichTextBlock)spoiler.Content).Blocks[0]).Inlines[0]).Text).IsEqualTo("secret");
            await Assert.That(AutomationProperties.GetHeadingLevel(heading)).IsEqualTo(AutomationHeadingLevel.Level2);
            await Assert.That(rating.Text).IsEqualTo("★★★☆☆ 3/5");
            observation = AutomationProperties.GetName(rating);
        });
        await Assert.That(observation).IsEqualTo("Rating 3 out of 5");
    }

    /// <summary>The decorative blur copies are excluded from interaction and accessibility.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_BlurKeepsDecorativeCopiesOutOfAccessibilityTree()
    {
        string? observation = default;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[blur]hidden[/blur]");
            var grid = (Microsoft.UI.Xaml.Controls.Grid)((InlineUIContainer)span.Inlines[0]).Child;
            const int BlurLayerCount = 17;
            var copy = (RichTextBlock)grid.Children[0];
            var content = (RichTextBlock)grid.Children[16];
            await Assert.That(grid.Children.Count).IsEqualTo(BlurLayerCount);
            await Assert.That(copy.IsHitTestVisible).IsFalse();
            await Assert.That(copy.IsTextSelectionEnabled).IsFalse();
            await Assert.That(AutomationProperties.GetAccessibilityView(copy)).IsEqualTo(AccessibilityView.Raw);
            await Assert.That(((Run)((Paragraph)content.Blocks[0]).Inlines[0]).Text).IsEqualTo("hidden");
            observation = (string)ToolTipService.GetToolTip(content);
        });
        await Assert.That(observation).IsEqualTo("Blurred text");
    }

    /// <summary>Separators and aligned blocks respond to available width and its minimum.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetAvailableWidth_ResizesWideElements()
    {
        double observation = default;
        await WinUiThread.Run(async () =>
        {
            BBCodeBlock source = new();
            BbCodeRenderer renderer = new(source, new FontFamily("Arial"), DefaultFontSize);
            var span = renderer.Render(new BbCodeParser("[hr][center]middle[/center]").Parse());
            var separator = (Rectangle)((InlineUIContainer)span.Inlines[0]).Child;
            var centered = (RichTextBlock)((InlineUIContainer)span.Inlines[1]).Child;
            renderer.SetAvailableWidth(AvailableWidth);
            await Assert.That(separator.Width).IsEqualTo(AvailableWidth);
            await Assert.That(centered.Width).IsEqualTo(AvailableWidth);
            await Assert.That(centered.TextAlignment).IsEqualTo(TextAlignment.Center);
            renderer.SetAvailableWidth(double.PositiveInfinity);
            await Assert.That(separator.Width).IsEqualTo(DefaultSeparatorWidth);
            observation = centered.Width;
        });
        await Assert.That(observation).IsEqualTo(DefaultBlockWidth);
    }

    /// <summary>Allowed links become hyperlinks while disallowed addresses remain plain text.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_LinksRespectAllowedSchemes()
    {
        bool observation = default;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[url=https://example.com]safe[/url][url=javascript:alert]unsafe[/url][url=https://example.com][quote]block[/quote][/url]");
            await Assert.That(span.Inlines[0] is Hyperlink).IsTrue();
            await Assert.That(((Run)((Hyperlink)span.Inlines[0]).Inlines[0]).Text).IsEqualTo("safe");
            await Assert.That(((Run)span.Inlines[1]).Text).IsEqualTo("unsafe");
            observation = ((InlineUIContainer)span.Inlines[2]).Child is Microsoft.UI.Xaml.Controls.HyperlinkButton;
        });
        await Assert.That(observation).IsTrue();
    }

    /// <summary>Nested links remain styled text inside the outer link and empty links show their address.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_NestedAndEmptyLinksKeepTheirContent()
    {
        string? emptyLinkText = null;
        await WinUiThread.Run(async () =>
        {
            var span = Render("[url=https://example.com]outer [url=https://example.org]inner[/url][/url][url=https://example.net][/url]");
            var outer = (Hyperlink)span.Inlines[0];
            var inner = (Span)outer.Inlines[1];
            var empty = (Hyperlink)span.Inlines[1];
            await Assert.That(((Run)outer.Inlines[0]).Text).IsEqualTo("outer ");
            await Assert.That(((Run)inner.Inlines[0]).Text).IsEqualTo("inner");
            emptyLinkText = ((Run)empty.Inlines[0]).Text;
        });

        await Assert.That(emptyLinkText).IsEqualTo("https://example.net");
    }

    /// <summary>Changing BBCode and plain text replaces the control's visible inline content.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task BBCodeBlock_ReplacesRenderedContentWhenTextChanges()
    {
        var inlineCount = -1;
        await WinUiThread.Run(async () =>
        {
            BBCodeBlock block = new() { BBCode = "[b]first[/b]" };
            var first = (Span)block.Inlines[0];
            await Assert.That(((Run)((Span)first.Inlines[0]).Inlines[0]).Text).IsEqualTo("first");
            block.BBCode = "[i]second[/i]";
            var second = (Span)block.Inlines[0];
            await Assert.That(((Run)((Span)second.Inlines[0]).Inlines[0]).Text).IsEqualTo("second");
            block.Text = "plain";
            await Assert.That(((Run)block.Inlines[0]).Text).IsEqualTo("plain");
            block.BBCode = string.Empty;
            inlineCount = block.Inlines.Count;
        });

        await Assert.That(inlineCount).IsEqualTo(0);
    }

    /// <summary>External navigation can be disabled or handled by the control's caller.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Follow_RespectsExternalLinkSettings()
    {
        bool observation = default;
        await WinUiThread.Run(async () =>
        {
            BBCodeBlock source = new() { OpenExternalLinks = false };
            Uri address = new("https://example.com/path");
            Uri? requested = null;
            source.ExternalLinkRequested += (_, args) =>
            {
                requested = args.Uri;
                args.Handled = true;
            };
            source.Follow(address);
            await Assert.That(requested).IsNull();
            source.OpenExternalLinks = true;
            source.Follow(address);
            observation = requested == address;
        });
        await Assert.That(observation).IsTrue();
    }

    /// <summary>Renders a source with a default owner and font.</summary>
    /// <param name="source">The BBCode source.</param>
    /// <returns>The rendered inline tree.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Span Render(string source) => new BbCodeRenderer(new BBCodeBlock(), new FontFamily("Arial"), DefaultFontSize).Render(new BbCodeParser(source).Parse());
}
