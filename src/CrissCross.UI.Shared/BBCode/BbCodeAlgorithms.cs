// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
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

/// <summary>Reads the platform-independent values and structures of BBCode tags.</summary>
internal static class BbCodeAlgorithms
{
    /// <summary>The maximum image width or height in device-independent units.</summary>
    private const double MaximumImageDimension = 4096D;

    /// <summary>The number of letters in the English alphabet.</summary>
    private const int AlphabetLength = 26;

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
        (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
        (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
        (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
    ];

    /// <summary>Copies comma-separated image attributes into their destination.</summary>
    /// <param name="attributes">The destination attributes.</param>
    /// <param name="parts">The fields to inspect.</param>
    /// <param name="skipFirst">Whether the first field contains the address.</param>
    internal static void AddImageAttributes(Dictionary<string, string> attributes, IEnumerable<string> parts, bool skipFirst)
    {
        foreach (var part in parts)
        {
            if (skipFirst)
            {
                skipFirst = false;
                continue;
            }

            var separator = part.IndexOf('=');
            if (separator >= 0)
            {
                attributes[part[..separator].Trim()] = part[(separator + 1)..].Trim();
            }
        }
    }

    /// <summary>Reads a bounded image dimension.</summary>
    /// <param name="attributes">The image attributes.</param>
    /// <param name="name">The dimension attribute name.</param>
    /// <param name="value">Receives the dimension when present.</param>
    /// <returns>Whether the dimension can be applied.</returns>
    internal static bool TryGetImageDimension(Dictionary<string, string> attributes, string name, out double value)
    {
        value = double.NaN;
        if (!attributes.TryGetValue(name, out var text)
            || !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            || value <= 0D)
        {
            return false;
        }

        value = Math.Min(value, MaximumImageDimension);
        return true;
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

    /// <summary>Creates a URI only for supported navigation schemes.</summary>
    /// <param name="value">An absolute URI using HTTP, HTTPS, mailto or cmd.</param>
    /// <param name="uri">Receives the parsed URI, or null when parsing or validation fails.</param>
    /// <returns><c>true</c> if the URI parses and uses a supported scheme; otherwise, <c>false</c>.</returns>
    internal static bool TryCreateAllowedUri(string value, [NotNullWhen(true)] out Uri? uri)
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

    /// <summary>Parses a named, numeric, or percentage font size.</summary>
    /// <param name="value">Small, large, x-large, a number or a percentage. The method ignores case and surrounding spaces.</param>
    /// <param name="size">Receives the computed size in device-independent units on success.</param>
    /// <returns><c>true</c> for a parsed size above zero and at most 200; otherwise, <c>false</c>.</returns>
    internal static bool TryParseFontSize(string? value, out double size)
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
