// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Scales a value in proportion to the available size.</summary>
public sealed class ProportialConverter
{
    /// <summary>Provides the primary value index.</summary>
    private const int PrimaryValueIndex = 0;

    /// <summary>Provides the available-size value index.</summary>
    private const int AvailableSizeIndex = 1;

    /// <summary>Provides the scale-factor value index.</summary>
    private const int ScaleFactorIndex = 2;

    /// <summary>Multiplies the first value by the ratio of available size to the scale divisor.</summary>
    /// <param name="values">At least three inputs in order: the value to scale, available size, and a nonzero divisor. Each must be a double.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <returns>The scaled value, or zero if any of the three inputs is not a double.</returns>
    public object Convert(object[] values, object? parameter) =>
        values[PrimaryValueIndex] switch
        {
            double firstValue
                when values[AvailableSizeIndex] is double secondValue
                    && values[ScaleFactorIndex] is double scaleFactor => firstValue * (secondValue / scaleFactor),
            _ => 0,
        };
}
