// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Removes the inside edge from the right part of a split control.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class RightSplitThicknessConverter : IValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Sets the left edge thickness to zero and keeps the other edges.</summary>
    /// <param name="value">The original thickness of the four edges.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>The adjusted thickness, or the original value if it is not a thickness.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not Thickness thickness
        ? value
        : new Thickness(0, thickness.Top, thickness.Right, thickness.Bottom);

    /// <summary>Leaves the full edge thickness unchanged when the right part changes.</summary>
    /// <param name="value">The thickness of the right part. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
