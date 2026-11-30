// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Scales an animation's final value by its current progress.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class AnimationFactorToValueConverter : IMultiValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Multiplies the full value by the animation factor.</summary>
    /// <param name="values">Two doubles in order: the full value, then the factor.</param>
    /// <param name="targetType">The target type supplied by WPF. The converter does not use it.</param>
    /// <param name="parameter">Pass <c>negative</c> to reverse the sign of the factor. Other values leave it unchanged.</param>
    /// <param name="culture">The binding culture. It does not affect this calculation.</param>
    /// <returns>The scaled value, or zero when either of the first two entries is not a double.</returns>
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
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

    /// <summary>Declines reverse conversion because a scaled value does not identify both original inputs.</summary>
    /// <param name="value">The target value supplied by WPF. The converter does not read it.</param>
    /// <param name="targetTypes">The requested source types, which do not affect the result.</param>
    /// <param name="parameter">The converter argument, which is ignored.</param>
    /// <param name="culture">The binding culture, which is ignored.</param>
    /// <returns>A single <see cref="Binding.DoNothing"/> marker to leave the source unchanged.</returns>
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        [Binding.DoNothing];
}
