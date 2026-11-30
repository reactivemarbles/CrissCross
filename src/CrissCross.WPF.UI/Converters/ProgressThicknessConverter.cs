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

/// <summary>Scales a progress indicator's thickness to one eighth of its height.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class ProgressThicknessConverter : IValueConverter
{
    /// <summary>Provides the fallback progress indicator thickness.</summary>
    private const double DefaultThickness = 12D;

    /// <summary>Provides the height divisor used to calculate progress indicator thickness.</summary>
    private const double HeightDivisor = 8D;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Calculates the thickness from the supplied height.</summary>
    /// <param name="value">The height as a double, in device-independent pixels.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>One eighth of the height, or 12 if the source is not a double.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // TODO: It's too hardcoded, we should define better formula.
        return value is double height ? height / HeightDivisor : DefaultThickness;
    }

    /// <summary>Leaves the source height unchanged when thickness changes.</summary>
    /// <param name="value">The target thickness. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
