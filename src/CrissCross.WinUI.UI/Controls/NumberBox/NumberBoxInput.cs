// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Holds the rules that turn the text of a <see cref="NumberBox"/> into a number and back.</summary>
internal static class NumberBoxInput
{
    /// <summary>The state without step buttons.</summary>
    internal const string SpinButtonsCollapsed = "SpinButtonsCollapsed";

    /// <summary>The state with small step buttons, one above the other.</summary>
    internal const string SpinButtonsCompact = "SpinButtonsCompact";

    /// <summary>The state with step buttons side by side.</summary>
    internal const string SpinButtonsInline = "SpinButtonsInline";

    /// <summary>The largest number of decimal places that rounding accepts.</summary>
    private const int MaximumDecimalPlaces = 15;

    /// <summary>Reads a number from text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="parser">The parser to try first.</param>
    /// <param name="acceptsExpression">True to calculate the text if it is not a plain number.</param>
    /// <param name="culture">The culture of the expression.</param>
    /// <returns>The number, or null if the text is not a finite number.</returns>
    internal static double? Parse(string text, INumberParser parser, bool acceptsExpression, CultureInfo culture)
    {
        var number = parser.ParseDouble(text);
        if (number is null && acceptsExpression)
        {
            number = NumberExpression.Evaluate(text, culture);
        }

        return number is { } value && double.IsFinite(value) ? value : null;
    }

    /// <summary>Limits a number to a range.</summary>
    /// <param name="value">The number.</param>
    /// <param name="minimum">The smallest accepted number. It wins over a smaller maximum.</param>
    /// <param name="maximum">The largest accepted number.</param>
    /// <returns>The number in the range.</returns>
    internal static double? Limit(double? value, double minimum, double maximum) =>
        value is { } number ? Math.Max(minimum, Math.Min(maximum, number)) : null;

    /// <summary>Gets the text for a number.</summary>
    /// <param name="value">The number.</param>
    /// <param name="formatter">The formatter.</param>
    /// <param name="decimalPlaces">The largest number of decimal places.</param>
    /// <returns>The text, or an empty string without a number.</returns>
    internal static string Format(double? value, INumberFormatter formatter, int decimalPlaces) =>
        value is { } number
            ? formatter.FormatDouble(Math.Round(number, Math.Clamp(decimalPlaces, 0, MaximumDecimalPlaces)))
            : string.Empty;

    /// <summary>Selects the visual state for the step buttons.</summary>
    /// <param name="mode">The requested placement.</param>
    /// <param name="canEdit">True if the user can change the value.</param>
    /// <param name="isFocused">True if the number box has the focus.</param>
    /// <returns>The state name.</returns>
    internal static string GetSpinButtonState(NumberBoxSpinButtonPlacementMode mode, bool canEdit, bool isFocused)
    {
        if (!canEdit || mode == NumberBoxSpinButtonPlacementMode.Hidden)
        {
            return SpinButtonsCollapsed;
        }

        return mode == NumberBoxSpinButtonPlacementMode.Inline || isFocused ? SpinButtonsInline : SpinButtonsCompact;
    }
}
