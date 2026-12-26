// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Chooses the smallest value from several binding sources.</summary>
public sealed class MinConverter
{
    /// <summary>Compares the source values using the default object comparer.</summary>
    /// <param name="values">The values to compare. Supply at least one mutually comparable value.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <returns>The smallest value, or the first of equal smallest values.</returns>
    /// <exception cref="InvalidOperationException">No values were supplied.</exception>
    public object Convert(object[] values, object? parameter)
    {
        if (values.Length == 0)
        {
            throw new InvalidOperationException("At least one value is required.");
        }

        var minimum = values[0];
        for (var index = 1; index < values.Length; index++)
        {
            if (Comparer<object>.Default.Compare(values[index], minimum) < 0)
            {
                minimum = values[index];
            }
        }

        return minimum;
    }
}
