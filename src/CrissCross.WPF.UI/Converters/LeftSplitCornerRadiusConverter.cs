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

/// <summary>Keeps the outer corner radii for the left part of a split control.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class LeftSplitCornerRadiusConverter : IValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Sets both right corner radii to zero.</summary>
    /// <param name="value">The corner radii of the whole control.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>The radii with square right corners, or the original value if it is not a corner radius.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not CornerRadius cornerRadius
        ? value
        : new CornerRadius(cornerRadius.TopLeft, 0, 0, cornerRadius.BottomLeft);

    /// <summary>Leaves the full corner radii unchanged when the left part changes.</summary>
    /// <param name="value">The radii of the left part. They are ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
