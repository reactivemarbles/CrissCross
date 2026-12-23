// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Keeps the outer corner radii for the right part of a split control.</summary>
public sealed partial class RightSplitCornerRadiusConverter : IValueConverter
{
    /// <summary>Sets both left corner radii to zero.</summary>
    /// <param name="value">The corner radii of the whole control.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The radii with square left corners, or the original value if it is not a corner radius.</returns>
    public object Convert(object value, Type targetType, object parameter, string language) => value is not CornerRadius cornerRadius
        ? value
        : new CornerRadius(0, cornerRadius.TopRight, cornerRadius.BottomRight, 0);

    /// <summary>Leaves the full corner radii unchanged when the right part changes.</summary>
    /// <param name="value">The radii of the right part. They are ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        DependencyProperty.UnsetValue;
}
