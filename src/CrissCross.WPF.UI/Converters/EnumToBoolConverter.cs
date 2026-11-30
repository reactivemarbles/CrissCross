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

/// <summary>Checks whether a bound enum value matches the value in the converter parameter.</summary>
/// <typeparam name="TEnum">The enum type that both values must use.</typeparam>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class EnumToBoolConverter<TEnum> : IValueConverter
    where TEnum : Enum
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Compares the source enum value with the expected enum value.</summary>
    /// <param name="value">The source enum value.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The enum value the source must match.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>True if the two enum values are equal; otherwise, false.</returns>
    /// <exception cref="ArgumentException"><paramref name="value"/> or <paramref name="parameter"/> is not the expected enum type.</exception>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not TEnum valueEnum)
        {
            throw new ArgumentException($"{nameof(value)} is not type: {typeof(TEnum)}");
        }

        if (parameter is not TEnum parameterEnum)
        {
            throw new ArgumentException($"{nameof(parameter)} is not type: {typeof(TEnum)}");
        }

        return EqualityComparer<TEnum>.Default.Equals(valueEnum, parameterEnum);
    }

    /// <summary>Leaves the source enum value unchanged when the target changes.</summary>
    /// <param name="value">The target Boolean. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused expected enum value.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
