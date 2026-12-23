// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Converts BBCode attributes into text styles, images, links, lists and table rows.</summary>
internal static class BbCodeRenderHelpers
{
    /// <summary>The image width attribute name.</summary>
    private const string WidthAttribute = "width";

    /// <summary>The image height attribute name.</summary>
    private const string HeightAttribute = "height";

    /// <summary>The number of components in a name-value pair.</summary>
    private const int NameValuePartCount = 2;

    /// <summary>The number of letters in the English alphabet.</summary>
    private const int AlphabetLength = 26;

    /// <summary>The maximum image width or height in device-independent units.</summary>
    private const double MaximumImageDimension = 4096D;

    /// <summary>The small named font size.</summary>
    private const double SmallFontSize = 11D;

    /// <summary>The large named font size.</summary>
    private const double LargeFontSize = 22D;

    /// <summary>The extra-large named font size.</summary>
    private const double ExtraLargeFontSize = 28D;

    /// <summary>The maximum author-selected font size.</summary>
    private const double MaximumFontSize = 200D;

    /// <summary>The reference font size for percentages.</summary>
    private const double PercentageFontBase = 14D;

    /// <summary>The divisor used to convert percentages.</summary>
    private const double PercentageDivisor = 100D;

    /// <summary>The Roman numeral conversion map.</summary>
    private static readonly (int Value, string Text)[] RomanMap =
    [
        (1000, "M"),
        (900, "CM"),
        (500, "D"),
        (400, "CD"),
        (100, "C"),
        (90, "XC"),
        (50, "L"),
        (40, "XL"),
        (10, "X"),
        (9, "IX"),
        (5, "V"),
        (4, "IV"),
        (1, "I"),
    ];

    /// <summary>Copies name and value pairs from the comma-separated image syntax.</summary>
    /// <param name="node">The image node whose attributes receive the pairs.</param>
    /// <param name="attributes">The fields from the image tag. A field without an equals sign is ignored.</param>
    internal static void AddLegacyImageAttributes(BbCodeNode node, IEnumerable<string> attributes)
    {
        foreach (var attribute in attributes)
        {
            var parts = attribute.Split(['='], NameValuePartCount);
            if (parts.Length != NameValuePartCount)
            {
                continue;
            }

            node.Attributes[parts[0].Trim()] = parts[1].Trim();
        }
    }

    /// <summary>Applies an author-selected foreground color to a span.</summary>
    /// <param name="span">The text span whose foreground changes.</param>
    /// <param name="value">A WPF brush string. Null, blank or invalid input leaves the foreground unchanged.</param>
    internal static void ApplyColor(Span span, string? value)
    {
        if (!TryCreateBrush(value, out var brush))
        {
            return;
        }

        span.Foreground = brush;
    }

    /// <summary>Applies an author-selected font family to a span.</summary>
    /// <param name="span">The text span whose font family changes.</param>
    /// <param name="value">The WPF font family name. Null or blank input leaves the font unchanged.</param>
    internal static void ApplyFont(Span span, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        span.FontFamily = new(value);
    }

    /// <summary>Applies an author-selected foreground to a text block.</summary>
    /// <param name="textBlock">The text block whose foreground changes.</param>
    /// <param name="value">A WPF brush string. Null, blank or invalid input leaves the foreground unchanged.</param>
    internal static void ApplyForeground(TextBlock textBlock, string? value)
    {
        if (!TryCreateBrush(value, out var brush))
        {
            return;
        }

        textBlock.Foreground = brush;
    }

    /// <summary>Applies positive image dimensions up to 4,096 device-independent units on each axis.</summary>
    /// <param name="image">The image whose width and height can change.</param>
    /// <param name="node">The image tag with explicit or shorthand dimensions.</param>
    internal static void ApplyImageSize(Image image, BbCodeNode node)
    {
        AddShorthandDimensions(node);
        ApplyImageDimension(node, WidthAttribute, value => image.Width = value);
        ApplyImageDimension(node, HeightAttribute, value => image.Height = value);
    }

    /// <summary>Applies any size, foreground and font family attributes supplied by a style tag.</summary>
    /// <param name="span">The span whose appearance can change.</param>
    /// <param name="node">The style tag that supplies the attributes.</param>
    internal static void ApplyStyle(Span span, BbCodeNode node)
    {
        _ = node.Attributes.TryGetValue("size", out var size);
        _ = node.Attributes.TryGetValue("color", out var color);
        _ = node.Attributes.TryGetValue("font", out var font);
        ApplySize(span, size);
        ApplyColor(span, color);
        ApplyFont(span, font);
    }

    /// <summary>Applies a named, numeric, or percentage font size to a span.</summary>
    /// <param name="span">The text span whose font size can change.</param>
    /// <param name="value">A named size, a number or a percentage of 14 device-independent units. Invalid input leaves the size unchanged.</param>
    internal static void ApplySize(Span span, string? value)
    {
        if (!TryParseFontSize(value, out var size))
        {
            return;
        }

        span.FontSize = size;
    }

    /// <summary>Creates a marker for an ordered or unordered list item.</summary>
    /// <param name="style">The format code: 1, a, A, i, I, circle or square. Other codes use a solid bullet.</param>
    /// <param name="number">The one-based item number.</param>
    /// <returns>The prefix to display before the item text.</returns>
    internal static string CreateListMarker(string style, int number) =>
        style switch
        {
            "1" => $"{number.ToString(CultureInfo.InvariantCulture)}.",
            "a" => $"{((char)('a' + ((number - 1) % AlphabetLength))).ToString(CultureInfo.InvariantCulture)}.",
            "A" => $"{((char)('A' + ((number - 1) % AlphabetLength))).ToString(CultureInfo.InvariantCulture)}.",
            "i" => $"{ToRoman(number).ToLowerInvariant()}.",
            "I" => $"{ToRoman(number)}.",
            "circle" => "○",
            "square" => "▪",
            _ => "•",
        };

    /// <summary>Initializes a bitmap from a relative link or an HTTP, HTTPS or WPF pack URI.</summary>
    /// <param name="value">The image source text. An absolute file URI is not permitted.</param>
    /// <param name="bitmap">Receives the initialized bitmap, or null when initialization fails.</param>
    /// <returns><c>true</c> when initialization succeeds; otherwise, <c>false</c>.</returns>
    internal static bool TryCreateBitmap(string value, [NotNullWhen(true)] out BitmapImage? bitmap)
    {
        bitmap = null;
        if (
            !Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out var uri)
            || (uri.IsAbsoluteUri && uri.Scheme is not ("http" or "https" or "pack")))
        {
            return false;
        }

        try
        {
            bitmap = new(uri);
            return true;
        }
        catch (Exception exception)
            when (exception is IOException or InvalidOperationException or NotSupportedException or UriFormatException)
        {
            bitmap = null;
            return false;
        }
    }

    /// <summary>Groups list content at each asterisk marker and keeps explicit list-item tags separate.</summary>
    /// <param name="list">The list node whose direct children are grouped.</param>
    /// <returns>The item groups in source order.</returns>
    internal static List<IReadOnlyList<BbCodeNode>> ExtractListItems(BbCodeNode list)
    {
        var items = new List<IReadOnlyList<BbCodeNode>>();
        var current = new List<BbCodeNode>();
        foreach (var child in list.Children)
        {
            if (child.Name is not ("li" or "*"))
            {
                current.Add(child);
                continue;
            }

            FlushListItem(items, current);
            if (child.Name == "li")
            {
                items.Add(new List<BbCodeNode>(child.Children));
            }
        }

        FlushListItem(items, current);
        return items;
    }

    /// <summary>Reads cells from each <c>tr</c> or <c>row</c> tag in a table.</summary>
    /// <param name="table">The table whose direct children are treated as rows.</param>
    /// <returns>The cell lists in source order. A row with no matching cells has an empty list.</returns>
    internal static List<IReadOnlyList<BbCodeNode>> GetRows(BbCodeNode table)
    {
        var rows = new List<IReadOnlyList<BbCodeNode>>();
        foreach (var row in table.Children)
        {
            if (row.Name is not ("tr" or "row"))
            {
                continue;
            }

            List<BbCodeNode> cells = [];
            foreach (var child in row.Children)
            {
                if (child.Name is "th" or "td" or "cell")
                {
                    cells.Add(child);
                }
            }

            rows.Add(cells);
        }

        return rows;
    }

    /// <summary>Checks the prefix of an image address without validating the full address.</summary>
    /// <param name="value">The address text to inspect.</param>
    /// <returns><c>true</c> for HTTP, HTTPS and pack prefixes, or a leading slash; otherwise, <c>false</c>.</returns>
    internal static bool LooksLikeAddress(string value) =>
        value.StartsWith("http:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith("https:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith("pack:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith('/');

    /// <summary>Creates a URI only for supported navigation schemes.</summary>
    /// <param name="value">An absolute URI using HTTP, HTTPS, mailto or cmd.</param>
    /// <param name="uri">Receives the parsed URI, or null when parsing or validation fails.</param>
    /// <returns><c>true</c> if the URI parses and uses a supported scheme; otherwise, <c>false</c>.</returns>
    internal static bool TryCreateAllowedUri(string value, out Uri? uri)
    {
        uri = null;
        if (
            !Uri.TryCreate(value, UriKind.Absolute, out var candidate)
            || candidate.Scheme is not ("http" or "https" or "mailto" or "cmd"))
        {
            return false;
        }

        uri = candidate;
        return true;
    }

    /// <summary>Copies shorthand dimensions into the image attributes.</summary>
    /// <param name="node">The image tag. A single number sets width. Two parts separated by a lowercase x set width and height.</param>
    private static void AddShorthandDimensions(BbCodeNode node)
    {
        var dimensions = node.Value ?? string.Empty;
        var parts = dimensions.Split('x');
        if (parts.Length == 2 && IsNumber(parts[0]) && IsNumber(parts[1]))
        {
            node.Attributes[WidthAttribute] = parts[0];
            node.Attributes[HeightAttribute] = parts[1];
            return;
        }

        if (!IsNumber(dimensions))
        {
            return;
        }

        node.Attributes[WidthAttribute] = dimensions;
    }

    /// <summary>Checks whether a text is a number, so that an address is not taken for a size.</summary>
    /// <param name="value">The text.</param>
    /// <returns><c>true</c> for a number in invariant format; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNumber(string value) => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _);

    /// <summary>Applies one positive, bounded image dimension.</summary>
    /// <param name="node">The image tag that contains the dimension.</param>
    /// <param name="name">The width or height attribute to read.</param>
    /// <param name="apply">The callback that accepts the parsed dimension, capped at the maximum.</param>
    private static void ApplyImageDimension(BbCodeNode node, string name, Action<double> apply)
    {
        if (
            !node.Attributes.TryGetValue(name, out var text)
            || !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            || value <= 0D)
        {
            return;
        }

        apply(Math.Min(value, MaximumImageDimension));
    }

    /// <summary>Appends the buffered list item and clears the buffer. Blank text between the tags of a list is not an item.</summary>
    /// <param name="items">The list that receives a copy of the buffered nodes.</param>
    /// <param name="current">The buffer of nodes that belong to the item.</param>
    private static void FlushListItem(List<IReadOnlyList<BbCodeNode>> items, List<BbCodeNode> current)
    {
        var hasContent = false;
        foreach (var node in current)
        {
            hasContent |= !node.IsText || !string.IsNullOrWhiteSpace(node.Text);
        }

        if (hasContent)
        {
            items.Add(new List<BbCodeNode>(current));
        }

        current.Clear();
    }

    /// <summary>Converts a color value into a brush.</summary>
    /// <param name="value">A WPF brush string in invariant format.</param>
    /// <param name="brush">Receives the parsed brush, or null when the input is missing or invalid.</param>
    /// <returns><c>true</c> if the text yields a brush; otherwise, <c>false</c>.</returns>
    private static bool TryCreateBrush(string? value, out Brush? brush)
    {
        brush = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        try
        {
            BrushConverter converter = new();
            brush = (Brush?)converter.ConvertFromInvariantString(value);
            return brush is not null;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }

    /// <summary>Parses a named, numeric, or percentage font size.</summary>
    /// <param name="value">Small, large, x-large, a number or a percentage. The method ignores case and surrounding spaces.</param>
    /// <param name="size">Receives the computed size in device-independent units on success.</param>
    /// <returns><c>true</c> for a parsed size above zero and at most 200; otherwise, <c>false</c>.</returns>
    private static bool TryParseFontSize(string? value, out double size)
    {
        size = double.NaN;
        if (value is null)
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length == 0)
        {
            return false;
        }

        size = normalized switch
        {
            "small" => SmallFontSize,
            "large" => LargeFontSize,
            "x-large" => ExtraLargeFontSize,
            _ => double.NaN,
        };
        var parsed = !double.IsNaN(size) || TryParseNumericSize(normalized, out size);
        return parsed && size is > 0D and <= MaximumFontSize;
    }

    /// <summary>Parses a numeric or percentage font size.</summary>
    /// <param name="value">A number in invariant format, optionally followed by a percent sign.</param>
    /// <param name="size">Receives the number or the calculated percentage of 14 device-independent units.</param>
    /// <returns><c>true</c> when the number parses; otherwise, <c>false</c>.</returns>
    private static bool TryParseNumericSize(string value, out double size)
    {
        var isPercentage = value.EndsWith('%');
        var numeric = value.TrimEnd('%');
        if (!double.TryParse(numeric, NumberStyles.Float, CultureInfo.InvariantCulture, out size))
        {
            return false;
        }

        size = isPercentage ? PercentageFontBase * size / PercentageDivisor : size;
        return true;
    }

    /// <summary>Converts a positive integer to a Roman numeral.</summary>
    /// <param name="value">The one-based list item number.</param>
    /// <returns>The upper-case numeral, or an empty string for zero or a negative number.</returns>
    private static string ToRoman(int value)
    {
        StringBuilder result = new();
        foreach (var pair in RomanMap)
        {
            while (value >= pair.Value)
            {
                _ = result.Append(pair.Text);
                value -= pair.Value;
            }
        }

        return result.ToString();
    }
}
