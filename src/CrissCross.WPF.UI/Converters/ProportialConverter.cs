// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Scales a value in proportion to the available size.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class ProportialConverter : IMultiValueConverter
{
    /// <summary>Provides the primary value index.</summary>
    private const int PrimaryValueIndex = 0;

    /// <summary>Provides the available-size value index.</summary>
    private const int AvailableSizeIndex = 1;

    /// <summary>Provides the scale-factor value index.</summary>
    private const int ScaleFactorIndex = 2;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Multiplies the first value by the ratio of available size to the scale divisor.</summary>
    /// <param name="values">At least three inputs in order: the value to scale, available size, and a nonzero divisor. Each must be a double.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>The scaled value, or zero if any of the three inputs is not a double.</returns>
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values[PrimaryValueIndex] switch
        {
            double firstValue
                when values[AvailableSizeIndex] is double secondValue
                    && values[ScaleFactorIndex] is double scaleFactor => firstValue * (secondValue / scaleFactor),
            _ => 0,
        };

    /// <summary>Skips updates to the inputs that produced the scaled value.</summary>
    /// <param name="value">The target value. It is ignored.</param>
    /// <param name="targetTypes">The unused source property types.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>An array containing a single <see cref="Binding.DoNothing"/> value.</returns>
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        [Binding.DoNothing];
}
