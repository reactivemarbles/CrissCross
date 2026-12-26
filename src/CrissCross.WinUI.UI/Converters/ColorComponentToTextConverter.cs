// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Shows a color component as text with fixed decimals, and reads edited text back within a range.</summary>
[DebuggerDisplay("ColorComponentToTextConverter: {Format}")]
public sealed partial class ColorComponentToTextConverter : IValueConverter
{
    /// <summary>Gets or sets the largest component that a user can enter. The smallest is 0. The default is 255.</summary>
    public double Maximum { get; set; } = byte.MaxValue;

    /// <summary>Gets or sets the number format. The default shows whole numbers.</summary>
    public string Format { get; set; } = "F0";

    /// <summary>Formats a component.</summary>
    /// <param name="value">The component as a double.</param>
    /// <param name="targetType">The type of the target. The converter does not use it.</param>
    /// <param name="parameter">The converter argument. The converter does not use it.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The text with a decimal point, or an empty string for another type.</returns>
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is double component ? component.ToString(Format, CultureInfo.InvariantCulture) : string.Empty;

    /// <summary>Reads a component from text. A comma works as a decimal point.</summary>
    /// <param name="value">The text.</param>
    /// <param name="targetType">The type of the source. The converter does not use it.</param>
    /// <param name="parameter">The converter argument. The converter does not use it.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The component in range, or the unset value when the text is not a number.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        TryParse(value as string, Maximum, out var component) ? component : DependencyProperty.UnsetValue;

    /// <summary>Reads a component from text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="maximum">The largest result.</param>
    /// <param name="component">The number, limited to the range from 0 to the maximum.</param>
    /// <returns><see langword="true"/> when the text is a number.</returns>
    internal static bool TryParse(string? text, double maximum, out double component)
    {
        if (!double.TryParse(text?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            || double.IsNaN(number))
        {
            component = 0D;
            return false;
        }

        component = Math.Clamp(number, 0D, maximum);
        return true;
    }
}
