// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Holds the rules for the text and the position of a <see cref="NumberPad"/>.</summary>
internal static class NumberPadEntry
{
    /// <summary>The minus sign.</summary>
    internal const string Minus = "-";

    /// <summary>The text for zero.</summary>
    private const string Zero = "0";

    /// <summary>The space between the pad, its owner and the edges of the window.</summary>
    private const double Spacing = 10D;

    /// <summary>The distance from the top of the owner up to the top of the pad.</summary>
    private const double VerticalOffset = 100D;

    /// <summary>Adds a digit to the end of the text.</summary>
    /// <param name="text">The text so far.</param>
    /// <param name="digit">The digit.</param>
    /// <returns>The new text. A lone zero is replaced.</returns>
    internal static string AppendDigit(string text, string digit) =>
        text switch
        {
            Zero => digit,
            Minus + Zero => Minus + digit,
            _ => text + digit,
        };

    /// <summary>Adds the decimal separator to the end of the text.</summary>
    /// <param name="text">The text so far.</param>
    /// <param name="separator">The decimal separator of the culture.</param>
    /// <returns>The new text, or the same text if it already has a separator.</returns>
    internal static string AppendSeparator(string text, string separator)
    {
        if (text.Contains(separator, StringComparison.Ordinal))
        {
            return text;
        }

        return text is "" or Minus ? $"{text}{Zero}{separator}" : text + separator;
    }

    /// <summary>Adds the minus sign to the start of the text, or takes it away.</summary>
    /// <param name="text">The text so far.</param>
    /// <returns>The new text.</returns>
    internal static string ToggleSign(string text)
    {
        if (text.StartsWith(Minus, StringComparison.Ordinal))
        {
            return text[1..];
        }

        return Minus + (text.Length == 0 ? Zero : text);
    }

    /// <summary>Reads the text as a number.</summary>
    /// <param name="text">The text.</param>
    /// <param name="culture">The culture that sets the separators.</param>
    /// <returns>The number, or null if the text is not a finite number.</returns>
    internal static double? Parse(string text, CultureInfo culture) =>
        double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var number) && double.IsFinite(number)
            ? number
            : null;

    /// <summary>Checks whether a number is in a range.</summary>
    /// <param name="value">The number.</param>
    /// <param name="minimum">The smallest accepted number, or null for no limit.</param>
    /// <param name="maximum">The largest accepted number, or null for no limit.</param>
    /// <returns>True if there is a number and it is in the range.</returns>
    internal static bool IsInRange(double? value, double? minimum, double? maximum) =>
        value is { } number && !(number < minimum) && !(number > maximum);

    /// <summary>Gets the number that the pad starts with.</summary>
    /// <param name="minimum">The smallest accepted number, or null for no limit.</param>
    /// <param name="maximum">The largest accepted number, or null for no limit.</param>
    /// <returns>Zero, or the limit nearest to zero if zero is not in the range.</returns>
    internal static double GetInitialValue(double? minimum, double? maximum)
    {
        if (minimum > 0D)
        {
            return minimum.GetValueOrDefault();
        }

        return maximum < 0D ? maximum.GetValueOrDefault() : 0D;
    }

    /// <summary>Gets the position of the pad: right of its owner, or left of it if the window has no space on the right.</summary>
    /// <param name="owner">The bounds of the owner in the window.</param>
    /// <param name="window">The size of the window content.</param>
    /// <param name="pad">The size of the pad.</param>
    /// <returns>The top left corner of the pad in the window.</returns>
    internal static Point GetPosition(Rect owner, Size window, Size pad)
    {
        var top = Math.Min(owner.Y - VerticalOffset, window.Height - pad.Height - Spacing);
        var left = owner.X + owner.Width + Spacing;
        if (left + pad.Width > window.Width - Spacing)
        {
            left = Math.Min(owner.X, window.Width - Spacing) - pad.Width;
        }

        return new(Math.Max(0D, left), Math.Max(0D, top));
    }
}
