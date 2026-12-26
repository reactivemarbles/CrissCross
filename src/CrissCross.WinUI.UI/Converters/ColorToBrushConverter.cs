// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Converts between a color and a solid brush in a binding.</summary>
public sealed partial class ColorToBrushConverter : IValueConverter
{
    /// <summary>Creates a solid brush from the color's opacity and red, green and blue bytes.</summary>
    /// <param name="value">The color to copy into the brush.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>A new brush with the color's four byte components.</returns>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var col = (Color)value;
        var c = Color.FromArgb(col.A, col.R, col.G, col.B);
        return new SolidColorBrush(c);
    }

    /// <summary>Creates a color from the solid brush's opacity and red, green and blue bytes.</summary>
    /// <param name="value">The solid brush containing the color to copy.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>A color with the brush color's four byte components.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        var c = (SolidColorBrush)value;
        return Color.FromArgb(c.Color.A, c.Color.R, c.Color.G, c.Color.B);
    }
}
