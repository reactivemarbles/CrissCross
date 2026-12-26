// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativeStackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>Creates block-like elements for BBCode nodes.</summary>
internal sealed partial class BbCodeRenderer
{
    /// <summary>The key of the border style with the control color.</summary>
    private const string FillStyleKey = "BBCodeBlockFillStyle";

    /// <summary>The compact layout spacing.</summary>
    private const double CompactSpacing = 4D;

    /// <summary>The standard layout spacing.</summary>
    private const double StandardSpacing = 8D;

    /// <summary>The wide layout spacing.</summary>
    private const double WideSpacing = 12D;

    /// <summary>The code and media horizontal padding.</summary>
    private const double ContentPadding = 10D;

    /// <summary>The vertical table-cell padding.</summary>
    private const double TableCellVerticalPadding = 5D;

    /// <summary>The maximum width of a picture.</summary>
    private const double MaximumImagePreviewWidth = 640D;

    /// <summary>The width of the quote accent stroke.</summary>
    private const double QuoteStrokeWidth = 3D;

    /// <summary>The space that a quote takes to the left and the right of its text.</summary>
    private const double QuoteInset = QuoteStrokeWidth + WideSpacing + WideSpacing;

    /// <summary>The space that a spoiler takes to the left and the right of its text.</summary>
    private const double SpoilerInset = StandardSpacing + StandardSpacing + 2D;

    /// <summary>The indentation for list content.</summary>
    private const double ListIndent = 16D;

    /// <summary>The spacing after a list marker.</summary>
    private const double ListMarkerSpacing = 6D;

    /// <summary>The width of an aligned block when the control has no limit on its width.</summary>
    private const double MinimumAlignedBlockWidth = 320D;

    /// <summary>The width of a rule when the control has no limit on its width.</summary>
    private const double MinimumSeparatorWidth = 240D;

    /// <summary>The opacity of each copy of blurred text.</summary>
    private const double BlurCopyOpacity = 0.1D;

    /// <summary>The offsets of the copies of blurred text on each axis.</summary>
    private static readonly double[] BlurOffsets = [-3D, -1D, 1D, 3D];

    /// <summary>Creates the element for each tag that takes its own space.</summary>
    private static readonly Dictionary<string, Func<BbCodeRenderer, BbCodeNode, FrameworkElement>> Blocks = new(StringComparer.Ordinal)
    {
        ["hr"] = static (r, _) => r.CreateSeparator(),
        ["line"] = static (r, _) => r.CreateSeparator(),
        ["img"] = static (r, n) => r.CreateImage(n),
        ["image"] = static (r, n) => r.CreateImage(n),
        ["quote"] = static (r, n) => r.CreateQuote(n),
        ["q"] = static (r, n) => r.CreateQuote(n),
        ["spoiler"] = static (r, n) => r.CreateSpoiler(n),
        ["spoil"] = static (r, n) => r.CreateSpoiler(n),
        ["hide"] = static (r, n) => r.CreateSpoiler(n),
        ["blur"] = static (r, n) => r.CreateBlur(n),
        ["code"] = static (r, n) => r.CreateCode(n),
        ["c"] = static (r, n) => r.CreateCode(n),
        ["pre"] = static (r, n) => r.CreateCode(n),
        ["nfo"] = static (r, n) => r.CreateCode(n),
        ["ul"] = static (r, n) => r.CreateList(n),
        ["ol"] = static (r, n) => r.CreateList(n),
        ["list"] = static (r, n) => r.CreateList(n),
        ["table"] = static (r, n) => r.CreateTable(BbCodeValues.GetRows(n)),
        ["pipes"] = static (r, n) => r.CreateTable(BbCodeValues.GetPipeRows(n.GetText())),
        ["left"] = static (r, n) => r.CreateAlignedBlock(n),
        ["center"] = static (r, n) => r.CreateAlignedBlock(n),
        ["right"] = static (r, n) => r.CreateAlignedBlock(n),
        ["justify"] = static (r, n) => r.CreateAlignedBlock(n),
        ["align"] = static (r, n) => r.CreateAlignedBlock(n),
        ["p"] = static (r, n) => r.CreateParagraph(n),
        ["paragraph"] = static (r, n) => r.CreateParagraph(n),
        ["h1"] = static (r, n) => r.CreateHeading(n),
        ["h2"] = static (r, n) => r.CreateHeading(n),
        ["h3"] = static (r, n) => r.CreateHeading(n),
        ["h4"] = static (r, n) => r.CreateHeading(n),
        ["h5"] = static (r, n) => r.CreateHeading(n),
        ["h6"] = static (r, n) => r.CreateHeading(n),
        ["header"] = static (r, n) => r.CreateHeading(n),
        ["heading"] = static (r, n) => r.CreateHeading(n),
        ["rate"] = static (r, n) => r.CreateRating(n),
        ["rating"] = static (r, n) => r.CreateRating(n),
        ["youtube"] = static (r, n) => r.CreateMediaLink(n),
        ["gvideo"] = static (r, n) => r.CreateMediaLink(n),
        ["video"] = static (r, n) => r.CreateMediaLink(n),
        ["bbvideo"] = static (r, n) => r.CreateMediaLink(n),
    };

    /// <summary>Checks whether nodes hold an element that takes its own space, such as a picture. A link cannot hold these as text.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns><c>true</c> when a node or one of its descendants is such an element; otherwise, <c>false</c>.</returns>
    internal static bool HasBlock(IEnumerable<BbCodeNode> nodes)
    {
        foreach (var node in nodes)
        {
            if (Blocks.ContainsKey(node.Name) || HasBlock(node.Children))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Renders a picture with its caption.</summary>
    /// <param name="node">The image node.</param>
    /// <returns>The picture.</returns>
    private NativeStackPanel CreateImage(BbCodeNode node)
    {
        var info = BbCodeImage.Read(node);
        Microsoft.UI.Xaml.Controls.Image image = new() { Stretch = Stretch.Uniform, MaxWidth = MaximumImagePreviewWidth, Width = info.Width, Height = info.Height };
        ToolTipService.SetToolTip(image, ThemeResources.Find(_source, "BBCodeBlockImageUnavailableText"));
        if (info.Address is not null)
        {
            image.Source = new BitmapImage(info.Address);
        }

        NativeStackPanel panel = new();
        panel.Children.Add(image);
        if (info.Caption is null)
        {
            return panel;
        }

        AutomationProperties.SetName(image, info.Caption);
        var caption = CreateText(info.Caption);
        caption.TextAlignment = TextAlignment.Center;
        panel.Children.Add(caption);
        return panel;
    }

    /// <summary>Renders a quotation block.</summary>
    /// <param name="node">The quote node.</param>
    /// <returns>The quote.</returns>
    private NativeBorder CreateQuote(BbCodeNode node)
    {
        NativeStackPanel content = new();
        if (!string.IsNullOrWhiteSpace(node.Value))
        {
            var author = CreateText($"{node.Value} wrote:");
            author.FontWeight = FontWeights.SemiBold;
            author.Margin = new(0D, 0D, 0D, CompactSpacing);
            content.Children.Add(author);
        }

        content.Children.Add(CreateRichText(node.Children, QuoteInset));
        return new()
        {
            Style = FindStyle("BBCodeBlockCardStyle"),
            BorderThickness = new(QuoteStrokeWidth, 0D, 0D, 0D),
            Padding = new(WideSpacing, StandardSpacing, WideSpacing, StandardSpacing),
            Margin = new(0D, CompactSpacing, 0D, CompactSpacing),
            Child = content,
        };
    }

    /// <summary>Renders an expandable spoiler.</summary>
    /// <param name="node">The spoiler node.</param>
    /// <returns>The spoiler.</returns>
    private Expander CreateSpoiler(BbCodeNode node) =>
        new()
        {
            Header = string.IsNullOrWhiteSpace(node.Value) ? "Spoiler" : node.Value,
            IsExpanded = false,
            Content = CreateRichText(node.Children, SpoilerInset),
            Padding = new(StandardSpacing),
            Margin = new(0D, CompactSpacing, 0D, CompactSpacing),
        };

    /// <summary>Renders blurred content. Faint copies of the content lie around its position, and the content itself takes the input.</summary>
    /// <param name="node">The blur node.</param>
    /// <returns>The blurred content.</returns>
    private NativeGrid CreateBlur(BbCodeNode node)
    {
        NativeGrid grid = new();
        if (_isBlurred)
        {
            grid.Children.Add(CreateBlurLayer(node, 1D));
            return grid;
        }

        _isBlurred = true;
        var areLinksOff = _areLinksOff;
        _areLinksOff = true;
        foreach (var x in BlurOffsets)
        {
            foreach (var y in BlurOffsets)
            {
                var copy = CreateBlurLayer(node, BlurCopyOpacity);
                copy.IsHitTestVisible = false;
                copy.IsTextSelectionEnabled = false;
                copy.RenderTransform = new TranslateTransform { X = x, Y = y };
                AutomationProperties.SetAccessibilityView(copy, AccessibilityView.Raw);
                grid.Children.Add(copy);
            }
        }

        _areLinksOff = areLinksOff;
        var content = CreateBlurLayer(node, 0D);
        _isBlurred = false;
        ToolTipService.SetToolTip(content, "Blurred text");
        grid.Children.Add(content);
        return grid;
    }

    /// <summary>Creates one copy of blurred content.</summary>
    /// <param name="node">The blur node.</param>
    /// <param name="opacity">The opacity of the copy.</param>
    /// <returns>The copy.</returns>
    private RichTextBlock CreateBlurLayer(BbCodeNode node, double opacity)
    {
        var layer = CreateRichText(node.Children);
        layer.Opacity = opacity;
        if (BbCodeValues.TryParseColor(node.Value, out var color))
        {
            layer.Foreground = new SolidColorBrush(color);
        }

        return layer;
    }

    /// <summary>Renders literal code or preformatted text.</summary>
    /// <param name="node">The literal node.</param>
    /// <returns>The code.</returns>
    private NativeBorder CreateCode(BbCodeNode node)
    {
        var content = CreateText(node.GetText());
        content.FontFamily = new("Consolas");
        if (!string.IsNullOrWhiteSpace(node.Value))
        {
            ToolTipService.SetToolTip(content, $"Language: {node.Value}");
        }

        return new()
        {
            Style = FindStyle(FillStyleKey),
            Padding = new(ContentPadding, StandardSpacing, ContentPadding, StandardSpacing),
            Margin = new(0D, CompactSpacing, 0D, CompactSpacing),
            Child = content,
        };
    }

    /// <summary>Renders an ordered or unordered list.</summary>
    /// <param name="node">The list node.</param>
    /// <returns>The list.</returns>
    private NativeStackPanel CreateList(BbCodeNode node)
    {
        NativeStackPanel panel = new() { Margin = new(ListIndent, CompactSpacing, 0D, CompactSpacing) };
        var items = BbCodeValues.ExtractListItems(node);
        var markerStyle = node.Name == "ol" ? "1" : node.Value ?? "disc";
        for (var index = 0; index < items.Count; index++)
        {
            NativeGrid row = new();
            row.ColumnDefinitions.Add(new() { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new() { Width = new(1D, GridUnitType.Star) });
            var marker = CreateText($"{BbCodeValues.CreateListMarker(markerStyle, index + 1)} ");
            marker.Margin = new(0D, 0D, ListMarkerSpacing, 0D);

            // The marker is about as wide as two characters of the font.
            var content = CreateRichText(items[index], ListIndent + ListMarkerSpacing + _fontSize);
            NativeGrid.SetColumn(content, 1);
            row.Children.Add(marker);
            row.Children.Add(content);
            panel.Children.Add(row);
        }

        return panel;
    }

    /// <summary>Renders a table.</summary>
    /// <param name="rows">The cells of each row.</param>
    /// <returns>The table.</returns>
    private NativeGrid CreateTable(List<IReadOnlyList<BbCodeNode>> rows)
    {
        NativeGrid grid = new() { Margin = new(0D, CompactSpacing, 0D, CompactSpacing) };
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            grid.RowDefinitions.Add(new() { Height = GridLength.Auto });
            var row = rows[rowIndex];
            for (var columnIndex = 0; columnIndex < row.Count; columnIndex++)
            {
                if (columnIndex == grid.ColumnDefinitions.Count)
                {
                    grid.ColumnDefinitions.Add(new() { Width = GridLength.Auto });
                }

                var cell = CreateTableCell(row[columnIndex]);
                NativeGrid.SetRow(cell, rowIndex);
                NativeGrid.SetColumn(cell, columnIndex);
                grid.Children.Add(cell);
            }
        }

        return grid;
    }

    /// <summary>Creates a table cell.</summary>
    /// <param name="node">The cell node, or a text node.</param>
    /// <returns>The table cell.</returns>
    private NativeBorder CreateTableCell(BbCodeNode node)
    {
        var isHeader = node.Name == "th";
        var content = CreateRichText(node.IsText ? new List<BbCodeNode> { node } : node.Children);
        content.FontWeight = isHeader ? FontWeights.SemiBold : FontWeights.Normal;
        return new()
        {
            Style = FindStyle(isHeader ? FillStyleKey : "BBCodeBlockCardStyle"),
            CornerRadius = default,
            Padding = new(StandardSpacing, TableCellVerticalPadding, StandardSpacing, TableCellVerticalPadding),
            Child = content,
        };
    }

    /// <summary>Renders an aligned text block.</summary>
    /// <param name="node">The alignment node.</param>
    /// <returns>The aligned text.</returns>
    private RichTextBlock CreateAlignedBlock(BbCodeNode node)
    {
        var text = CreateRichText(node.Children);
        text.TextAlignment = BbCodeValues.GetAlignment(node);
        _wideElements.Add((text, _inset, MinimumAlignedBlockWidth));
        return text;
    }

    /// <summary>Renders a heading.</summary>
    /// <param name="node">The heading node.</param>
    /// <returns>The heading.</returns>
    private RichTextBlock CreateHeading(BbCodeNode node)
    {
        var level = BbCodeValues.GetHeadingLevel(node);
        var heading = CreateRichText(node.Children);
        heading.FontWeight = FontWeights.SemiBold;
        heading.FontSize = BbCodeValues.GetHeadingFontSize(level);
        heading.Margin = new(0D, StandardSpacing, 0D, CompactSpacing);
        AutomationProperties.SetHeadingLevel(heading, (AutomationHeadingLevel)level);
        return heading;
    }

    /// <summary>Renders a paragraph.</summary>
    /// <param name="node">The paragraph node.</param>
    /// <returns>The paragraph.</returns>
    private RichTextBlock CreateParagraph(BbCodeNode node)
    {
        var paragraph = CreateRichText(node.Children);
        paragraph.Margin = new(0D, CompactSpacing, 0D, StandardSpacing);
        return paragraph;
    }

    /// <summary>Renders an accessible star rating.</summary>
    /// <param name="node">The rating node.</param>
    /// <returns>The rating.</returns>
    private Microsoft.UI.Xaml.Controls.TextBlock CreateRating(BbCodeNode node)
    {
        var (stars, description) = BbCodeValues.GetRating(node);
        var rating = CreateText(stars, "BBCodeBlockRatingStyle");
        ToolTipService.SetToolTip(rating, description);
        AutomationProperties.SetName(rating, description);
        return rating;
    }

    /// <summary>Renders a link that opens a video.</summary>
    /// <param name="node">The media node.</param>
    /// <returns>The link in a border.</returns>
    private NativeBorder CreateMediaLink(BbCodeNode node)
    {
        var value = node.Value ?? node.GetText().Trim();
        BbCodeNode link = new("url", BbCodeValues.GetMediaAddress(node.Name, value), node.Attributes, string.Empty);
        link.Children.Add(new(BbCodeValues.TryCreateAllowedUri(link.Value!, out _) ? $"\u25B6 Open {node.Name} media" : value));
        List<BbCodeNode> content = [link];
        return new() { Style = FindStyle(FillStyleKey), Padding = new(ContentPadding), Child = CreateRichText(content) };
    }

    /// <summary>Creates a horizontal rule.</summary>
    /// <returns>The rule.</returns>
    private Rectangle CreateSeparator()
    {
        Rectangle separator = new() { Style = FindStyle("BBCodeBlockRuleStyle") };
        _wideElements.Add((separator, _inset, MinimumSeparatorWidth));
        return separator;
    }
}
