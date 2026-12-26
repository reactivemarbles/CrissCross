// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Windows.UI.Text;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>Creates inline content from a parsed BBCode document.</summary>
internal sealed partial class BbCodeRenderer
{
    /// <summary>The smallest change of a width that needs a new layout.</summary>
    private const double WidthTolerance = 0.01D;

    /// <summary>The control that owns the content.</summary>
    private readonly BBCodeBlock _source;

    /// <summary>The font of the content.</summary>
    private readonly FontFamily _fontFamily;

    /// <summary>The font size of the content.</summary>
    private readonly double _fontSize;

    /// <summary>The elements that are as wide as the control, each with the space taken by the elements around it.</summary>
    private readonly List<(FrameworkElement Element, double Inset, double Minimum)> _wideElements = [];

    /// <summary>The horizontal space taken by the elements around the current node.</summary>
    private double _inset;

    /// <summary>True while links must be plain colored text, because they are in another link or in a copy.</summary>
    private bool _areLinksOff;

    /// <summary>True while the content is in a blurred block. Each blurred block copies its content, so nested ones would multiply the copies.</summary>
    private bool _isBlurred;

    /// <summary>Initializes a new instance of the <see cref="BbCodeRenderer"/> class.</summary>
    /// <param name="source">The owning control.</param>
    /// <param name="fontFamily">The font of the content.</param>
    /// <param name="fontSize">The font size of the content.</param>
    internal BbCodeRenderer(BBCodeBlock source, FontFamily fontFamily, double fontSize)
    {
        _source = source;
        _fontFamily = fontFamily;
        _fontSize = fontSize;
    }

    /// <summary>Renders a parsed document.</summary>
    /// <param name="root">The document root.</param>
    /// <returns>The rendered span.</returns>
    internal Span Render(BbCodeNode root)
    {
        Span span = new();
        AddChildren(span.Inlines, root.Children);
        return span;
    }

    /// <summary>Sets the width of rules and aligned blocks.</summary>
    /// <param name="width">The width that the control can use.</param>
    internal void SetAvailableWidth(double width)
    {
        foreach (var (element, inset, minimum) in _wideElements)
        {
            var elementWidth = BbCodeValues.GetWideWidth(width, inset, minimum);
            if (double.IsNaN(element.Width) || Math.Abs(element.Width - elementWidth) > WidthTolerance)
            {
                element.Width = elementWidth;
            }
        }
    }

    /// <summary>Creates the span for a tag that formats text.</summary>
    /// <param name="node">The tag.</param>
    /// <returns>The span without its content, or null when the tag does not format text.</returns>
    private static Span? CreateSpan(BbCodeNode node)
    {
        switch (node.Name)
        {
            case "b" or "strong":
            {
                return new Span { FontWeight = FontWeights.Bold };
            }

            case "i" or "em":
            {
                return new Span { FontStyle = FontStyle.Italic };
            }

            case "u" or "ins":
            {
                return new Span { TextDecorations = TextDecorations.Underline };
            }

            case "s" or "strike" or "del":
            {
                return new Span { TextDecorations = TextDecorations.Strikethrough };
            }

            case "sup" or "sub":
            {
                Span span = new();
                Typography.SetVariants(span, node.Name == "sup" ? FontVariants.Superscript : FontVariants.Subscript);
                return span;
            }

            case "color":
            {
                return CreateSpan(null, node.Value, null);
            }

            case "font":
            {
                return CreateSpan(null, null, node.Value);
            }

            case "size":
            {
                return CreateSpan(node.Value, null, null);
            }

            case "style":
            {
                _ = node.Attributes.TryGetValue("size", out var size);
                _ = node.Attributes.TryGetValue("color", out var color);
                _ = node.Attributes.TryGetValue("font", out var font);
                return CreateSpan(size, color, font);
            }

            default:
            {
                return null;
            }
        }
    }

    /// <summary>Creates a span with a size, a color and a font. A missing or invalid value changes nothing.</summary>
    /// <param name="size">The font size.</param>
    /// <param name="color">The text color.</param>
    /// <param name="font">The font name.</param>
    /// <returns>The span.</returns>
    private static Span CreateSpan(string? size, string? color, string? font)
    {
        Span span = new();
        if (BbCodeValues.TryParseFontSize(size, out var fontSize))
        {
            span.FontSize = fontSize;
        }

        if (BbCodeValues.TryParseColor(color, out var foreground))
        {
            span.Foreground = new SolidColorBrush(foreground);
        }

        if (!string.IsNullOrWhiteSpace(font))
        {
            span.FontFamily = new(font);
        }

        return span;
    }

    /// <summary>Adds rendered child nodes to an inline collection.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="nodes">The child nodes.</param>
    private void AddChildren(InlineCollection target, IEnumerable<BbCodeNode> nodes)
    {
        foreach (var node in nodes)
        {
            AddNode(target, node);
        }
    }

    /// <summary>Adds one rendered node to an inline collection.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node to render.</param>
    private void AddNode(InlineCollection target, BbCodeNode node)
    {
        if (node.IsText)
        {
            target.Add(new Run { Text = node.Text ?? string.Empty });
            return;
        }

        if (CreateSpan(node) is { } span)
        {
            AddChildren(span.Inlines, node.Children);
            target.Add(span);
            return;
        }

        if (Blocks.TryGetValue(node.Name, out var createBlock))
        {
            target.Add(new InlineUIContainer { Child = createBlock(this, node) });
            return;
        }

        AddSimpleNode(target, node);
    }

    /// <summary>Adds a line break, a link, literal text, or a tag that has no look of its own.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The node.</param>
    private void AddSimpleNode(InlineCollection target, BbCodeNode node)
    {
        switch (node.Name)
        {
            case "br":
            {
                target.Add(new LineBreak());
                return;
            }

            case "noparse":
            {
                target.Add(new Run { Text = node.GetText() });
                return;
            }

            case "url" or "link" or "email" or "mail":
            {
                AddHyperlink(target, node);
                return;
            }

            case "*" or "li" or "row" or "tr" or "td" or "th":
            {
                AddChildren(target, node.Children);
                return;
            }

            default:
            {
                target.Add(new Run { Text = node.RawOpeningTag });
                AddChildren(target, node.Children);
                target.Add(new Run { Text = $"[/{node.Name}]" });
                return;
            }
        }
    }

    /// <summary>Renders a link. An address that is not allowed leaves only the content of the link.</summary>
    /// <param name="target">The target inline collection.</param>
    /// <param name="node">The link node.</param>
    private void AddHyperlink(InlineCollection target, BbCodeNode node)
    {
        var address = BbCodeValues.GetLinkAddress(node);
        if (!BbCodeValues.TryCreateAllowedUri(address, out var uri))
        {
            AddChildren(target, node.Children);
            return;
        }

        var content = node.Children.Count == 0 ? new List<BbCodeNode> { new(address) } : node.Children;
        if (_areLinksOff)
        {
            Span span = new() { Foreground = _source.LinkForeground };
            AddChildren(span.Inlines, content);
            target.Add(span);
            return;
        }

        _areLinksOff = true;
        target.Add(HasBlock(content) ? CreateBlockLink(content, uri) : CreateTextLink(content, uri));
        _areLinksOff = false;
    }

    /// <summary>Creates a link that holds only text.</summary>
    /// <param name="content">The content of the link.</param>
    /// <param name="uri">The address.</param>
    /// <returns>The link.</returns>
    private Hyperlink CreateTextLink(IEnumerable<BbCodeNode> content, Uri uri)
    {
        Hyperlink hyperlink = new() { Foreground = _source.LinkForeground };
        hyperlink.Click += (_, _) => _source.Follow(uri);
        AddChildren(hyperlink.Inlines, content);
        return hyperlink;
    }

    /// <summary>Creates a link that holds a picture or another block.</summary>
    /// <param name="content">The content of the link.</param>
    /// <param name="uri">The address.</param>
    /// <returns>The link.</returns>
    private InlineUIContainer CreateBlockLink(IEnumerable<BbCodeNode> content, Uri uri)
    {
        var text = CreateRichText(content);
        text.IsTextSelectionEnabled = false;
        text.Foreground = _source.LinkForeground;
        Microsoft.UI.Xaml.Controls.HyperlinkButton button = new() { Padding = default, Content = text };
        button.Click += (_, _) => _source.Follow(uri);
        return new() { Child = button };
    }

    /// <summary>Creates a text element that shows child nodes.</summary>
    /// <param name="nodes">The child nodes.</param>
    /// <param name="inset">The horizontal space that the caller puts around the element.</param>
    /// <returns>The text element.</returns>
    private RichTextBlock CreateRichText(IEnumerable<BbCodeNode> nodes, double inset = 0D)
    {
        Paragraph paragraph = new();
        _inset += inset;
        AddChildren(paragraph.Inlines, nodes);
        _inset -= inset;
        RichTextBlock text = new() { Style = FindStyle("BBCodeBlockRichTextStyle"), FontFamily = _fontFamily, FontSize = _fontSize, IsTextSelectionEnabled = _source.IsTextSelectionEnabled };
        text.Blocks.Add(paragraph);
        return text;
    }

    /// <summary>Creates a text element that shows literal text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="styleName">The resource key of the style.</param>
    /// <returns>The text element.</returns>
    private NativeTextBlock CreateText(string text, string styleName = "BBCodeBlockTextStyle") =>
        new() { Style = FindStyle(styleName), FontFamily = _fontFamily, FontSize = _fontSize, Text = text };

    /// <summary>Finds a style of the control library.</summary>
    /// <param name="styleResourceName">The name of the XAML style resource.</param>
    /// <returns>The style, or null when an application removed it.</returns>
    private Style? FindStyle(string styleResourceName) => ThemeResources.Find(_source, styleResourceName) as Style;
}
