// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#nullable enable
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Converts a brush or color to a solid brush, with red as the fallback.</summary>
public sealed partial class FallbackBrushConverter : IValueConverter
{
    /// <summary>Preserves solid brushes and wraps colors in a new solid brush.</summary>
    /// <param name="value">The brush or color to display.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The original solid brush, a brush for the supplied color, or a red brush for any other input.</returns>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is SolidColorBrush brush)
        {
            return brush;
        }

        return new SolidColorBrush(value is Color color ? color : Colors.Red);
    }

    /// <summary>Leaves the source unchanged when the brush changes.</summary>
    /// <param name="value">The target brush. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object? value, Type targetType, object? parameter, string language) =>
        DependencyProperty.UnsetValue;
}
