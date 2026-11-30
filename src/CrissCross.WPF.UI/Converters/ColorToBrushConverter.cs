// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Converts between a color and a solid brush in a binding.</summary>
[ValueConversion(typeof(Color), typeof(SolidColorBrush))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class ColorToBrushConverter : IValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates a solid brush from the color's opacity and red, green and blue bytes.</summary>
    /// <param name="value">The color to copy into the brush.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>A new brush with the color's four byte components.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var col = (Color)value;
        var c = Color.FromArgb(col.A, col.R, col.G, col.B);
        return new SolidColorBrush(c);
    }

    /// <summary>Creates a color from the solid brush's opacity and red, green and blue bytes.</summary>
    /// <param name="value">The solid brush containing the color to copy.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>A color with the brush color's four byte components.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var c = (SolidColorBrush)value;
        return Color.FromArgb(c.Color.A, c.Color.R, c.Color.G, c.Color.B);
    }
}
