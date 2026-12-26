// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>Reads sizes, colors, addresses, lists and tables from BBCode tags.</summary>
internal static class BbCodeValues
{
    /// <summary>The largest heading font size.</summary>
    private const double HeadingBaseFontSize = 32D;

    /// <summary>The font-size reduction for each heading level.</summary>
    private const double HeadingLevelStep = 3D;

    /// <summary>The length of a heading tag that has its level in its name.</summary>
    private const int NumberedHeadingLength = 2;

    /// <summary>The default heading level.</summary>
    private const int DefaultHeadingLevel = 2;

    /// <summary>The largest heading level.</summary>
    private const int MaximumHeadingLevel = 6;

    /// <summary>The default maximum rating.</summary>
    private const int DefaultMaximumRating = 5;

    /// <summary>The largest supported rating maximum.</summary>
    private const int MaximumRating = 10;

    /// <summary>The number of digits in a short color without alpha.</summary>
    private const int ShortColorLength = 3;

    /// <summary>The number of digits in a short color with alpha.</summary>
    private const int ShortAlphaColorLength = 4;

    /// <summary>The number of digits in a color without alpha.</summary>
    private const int ColorLength = 6;

    /// <summary>The number of digits in a color with alpha.</summary>
    private const int AlphaColorLength = 8;

    /// <summary>The number of bits in a color channel.</summary>
    private const int ChannelBits = 8;

    /// <summary>Gets the width of an element that is as wide as the control.</summary>
    /// <param name="available">The width that the control can use, or infinity for no limit.</param>
    /// <param name="inset">The space taken by the elements around the element.</param>
    /// <param name="minimum">The width to use when there is no limit.</param>
    /// <returns>The width.</returns>
    internal static double GetWideWidth(double available, double inset, double minimum) =>
        double.IsFinite(available) ? Math.Max(0D, available - inset) : minimum;

    /// <summary>Gets the address of a link tag.</summary>
    /// <param name="node">The link tag. Without a value, its text is the address.</param>
    /// <returns>The address. The address of a mail tag starts with <c>mailto:</c>.</returns>
    internal static string GetLinkAddress(BbCodeNode node)
    {
        var address = node.Value ?? node.GetText();
        return node.Name is "email" or "mail" && !address.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase)
            ? $"mailto:{address}"
            : address;
    }

    /// <summary>Gets the address of a video.</summary>
    /// <param name="name">The name of the media tag.</param>
    /// <param name="value">The identifier of the video, or its address.</param>
    /// <returns>The address.</returns>
    internal static string GetMediaAddress(string name, string value) =>
        name switch
        {
            "youtube" => $"https://www.youtube.com/watch?v={value}",
            "gvideo" => $"https://video.google.com/videoplay?docid={value}",
            _ => value,
        };

    /// <summary>Gets the text alignment of a tag.</summary>
    /// <param name="node">A tag with the name of an alignment, or an align tag with the alignment as its value.</param>
    /// <returns>The alignment. It is left for an unknown name.</returns>
    internal static TextAlignment GetAlignment(BbCodeNode node) =>
        (node.Name == "align" ? node.Value : node.Name)?.ToLowerInvariant() switch
        {
            "center" => TextAlignment.Center,
            "right" => TextAlignment.Right,
            "justify" => TextAlignment.Justify,
            _ => TextAlignment.Left,
        };

    /// <summary>Gets the level of a heading.</summary>
    /// <param name="node">A tag such as h3, or a heading tag with the level as its value.</param>
    /// <returns>The level from 1 to 6. It is 2 when the tag has no valid level.</returns>
    internal static int GetHeadingLevel(BbCodeNode node)
    {
        var text = node.Name.Length == NumberedHeadingLength ? node.Name[1..] : node.Value;
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var level) && level != 0
            ? Math.Clamp(level, 1, MaximumHeadingLevel)
            : DefaultHeadingLevel;
    }

    /// <summary>Gets the font size of a heading.</summary>
    /// <param name="level">The level from 1 to 6.</param>
    /// <returns>The font size.</returns>
    internal static double GetHeadingFontSize(int level) => HeadingBaseFontSize - ((level - 1) * HeadingLevelStep);

    /// <summary>Reads a rating.</summary>
    /// <param name="node">The rating tag. Its max attribute sets the number of stars.</param>
    /// <returns>The stars to show and a sentence that describes them.</returns>
    internal static (string Stars, string Description) GetRating(BbCodeNode node)
    {
        _ = double.TryParse(node.Value ?? node.GetText(), NumberStyles.Float, CultureInfo.InvariantCulture, out var rating);
        var maximum =
            node.Attributes.TryGetValue("max", out var text)
            && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
                ? Math.Clamp(parsed, 1, MaximumRating)
                : DefaultMaximumRating;
        rating = double.IsNaN(rating) ? 0D : Math.Clamp(rating, 0D, maximum);
        var fullStars = (int)Math.Round(rating, MidpointRounding.AwayFromZero);
        var number = rating.ToString("0.#", CultureInfo.InvariantCulture);
        return (
            $"{new string('\u2605', fullStars)}{new string('\u2606', maximum - fullStars)} {number}/{maximum}",
            $"Rating {number} out of {maximum}");
    }

    /// <summary>Reads a table with a vertical bar between its cells.</summary>
    /// <param name="text">The text, with one row on each line.</param>
    /// <returns>The cells of each row.</returns>
    internal static List<IReadOnlyList<BbCodeNode>> GetPipeRows(string text)
    {
        List<IReadOnlyList<BbCodeNode>> rows = [];
        foreach (var line in text.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries))
        {
            List<BbCodeNode> row = [];
            foreach (var value in line.Trim().Trim('|').Split('|'))
            {
                row.Add(new(value.Trim()));
            }

            rows.Add(row);
        }

        return rows;
    }

    /// <summary>Reads a color.</summary>
    /// <param name="value">A color name, or a number sign with 3, 4, 6 or 8 hexadecimal digits. Alpha comes first.</param>
    /// <param name="color">Receives the color.</param>
    /// <returns><c>true</c> when the text is a color; otherwise, <c>false</c>.</returns>
    internal static bool TryParseColor(string? value, out Color color)
    {
        color = default;
        var text = (value ?? string.Empty).AsSpan().Trim();
        if (text.IsEmpty)
        {
            return false;
        }

        if (text[0] == '#')
        {
            return TryParseHexColor(text[1..], out color);
        }

        var named = System.Drawing.Color.FromName(text.ToString());
        if (!named.IsKnownColor || named.IsSystemColor)
        {
            return false;
        }

        color = Color.FromArgb(named.A, named.R, named.G, named.B);
        return true;
    }

    /// <summary>Creates a marker for an ordered or unordered list item.</summary>
    /// <param name="style">The format code: 1, a, A, i, I, circle or square. Other codes use a solid bullet.</param>
    /// <param name="number">The one-based item number.</param>
    /// <returns>The prefix to display before the item text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string CreateListMarker(string style, int number) =>
        BbCodeAlgorithms.CreateListMarker(style, number);

    /// <summary>Groups list content at each asterisk marker and keeps explicit list-item tags separate.</summary>
    /// <param name="list">The list node whose direct children are grouped.</param>
    /// <returns>The item groups in source order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static List<IReadOnlyList<BbCodeNode>> ExtractListItems(BbCodeNode list) =>
        BbCodeAlgorithms.ExtractListItems(list);

    /// <summary>Reads cells from each <c>tr</c> or <c>row</c> tag in a table.</summary>
    /// <param name="table">The table whose direct children are treated as rows.</param>
    /// <returns>The cell lists in source order. A row with no matching cells has an empty list.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static List<IReadOnlyList<BbCodeNode>> GetRows(BbCodeNode table) =>
        BbCodeAlgorithms.GetRows(table);

    /// <summary>Creates a URI only for supported navigation schemes.</summary>
    /// <param name="value">An absolute URI using HTTP, HTTPS, mailto or cmd.</param>
    /// <param name="uri">Receives the parsed URI, or null when parsing or validation fails.</param>
    /// <returns><c>true</c> if the URI parses and uses a supported scheme; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryCreateAllowedUri(string value, [NotNullWhen(true)] out Uri? uri) =>
        BbCodeAlgorithms.TryCreateAllowedUri(value, out uri);

    /// <summary>Parses a named, numeric, or percentage font size.</summary>
    /// <param name="value">Small, large, x-large, a number or a percentage. The method ignores case and surrounding spaces.</param>
    /// <param name="size">Receives the computed size in device-independent units on success.</param>
    /// <returns><c>true</c> for a parsed size above zero and at most 200; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryParseFontSize(string? value, out double size) =>
        BbCodeAlgorithms.TryParseFontSize(value, out size);

    /// <summary>Reads the digits of a color.</summary>
    /// <param name="digits">The digits without the number sign.</param>
    /// <param name="color">Receives the color.</param>
    /// <returns><c>true</c> when the digits are a color; otherwise, <c>false</c>.</returns>
    private static bool TryParseHexColor(ReadOnlySpan<char> digits, out Color color)
    {
        color = default;
        if (digits.Length is not (ShortColorLength or ShortAlphaColorLength or ColorLength or AlphaColorLength)
            || !uint.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var number))
        {
            return false;
        }

        var isShort = digits.Length <= ShortAlphaColorLength;
        var blue = TakeChannel(ref number, isShort);
        var green = TakeChannel(ref number, isShort);
        var red = TakeChannel(ref number, isShort);
        var alpha = digits.Length is ShortColorLength or ColorLength ? byte.MaxValue : TakeChannel(ref number, isShort);
        color = Color.FromArgb(alpha, red, green, blue);
        return true;
    }

    /// <summary>Takes the last channel from a color number.</summary>
    /// <param name="number">The number. The method removes the channel from it.</param>
    /// <param name="isShort">Whether the channel has one digit, which stands for two equal digits.</param>
    /// <returns>The channel.</returns>
    private static byte TakeChannel(ref uint number, bool isShort)
    {
        const uint digitMask = 0xF;
        const uint repeatDigit = 0x11;
        const int digitBits = 4;
        var channel = isShort ? (number & digitMask) * repeatDigit : number & byte.MaxValue;
        number >>= isShort ? digitBits : ChannelBits;
        return (byte)channel;
    }
}
