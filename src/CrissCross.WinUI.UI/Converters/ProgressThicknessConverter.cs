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

/// <summary>Scales a progress indicator's thickness to one eighth of its height.</summary>
public sealed partial class ProgressThicknessConverter : IValueConverter
{
    /// <summary>Provides the fallback progress indicator thickness.</summary>
    private const double DefaultThickness = 12D;

    /// <summary>Provides the height divisor used to calculate progress indicator thickness.</summary>
    private const double HeightDivisor = 8D;

    /// <summary>Calculates the thickness from the supplied height.</summary>
    /// <param name="value">The height as a double, in device-independent pixels.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>One eighth of the height, or 12 if the source is not a double.</returns>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        // TODO: It's too hardcoded, we should define better formula.
        return value is double height ? height / HeightDivisor : DefaultThickness;
    }

    /// <summary>Leaves the source height unchanged when thickness changes.</summary>
    /// <param name="value">The target thickness. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        DependencyProperty.UnsetValue;
}
