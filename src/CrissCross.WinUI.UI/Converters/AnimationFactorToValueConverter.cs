// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Scales an animation's final value by its current progress.</summary>
public sealed class AnimationFactorToValueConverter
{
    /// <summary>Multiplies the full value by the animation factor.</summary>
    /// <param name="values">Two doubles in order: the full value, then the factor.</param>
    /// <param name="parameter">Pass <c>negative</c> to reverse the sign of the factor. Other values leave it unchanged.</param>
    /// <returns>The scaled value, or zero when either of the first two entries is not a double.</returns>
    public object Convert(object[] values, object? parameter)
    {
        if (values[0] is not double completeValue)
        {
            return 0.0;
        }

        if (values[1] is not double factor)
        {
            return 0.0;
        }

        if (parameter is "negative")
        {
            factor = -factor;
        }

        return factor * completeValue;
    }
}
