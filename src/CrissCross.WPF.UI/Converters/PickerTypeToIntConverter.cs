// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Converts between a picker type and its integer value.</summary>
[ValueConversion(typeof(PickerType), typeof(int))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class PickerTypeToIntConverter : IValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Reads the integer value of the picker type.</summary>
    /// <param name="value">The boxed picker type or its underlying integer.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>The corresponding integer without any range check.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => (int)value;

    /// <summary>Converts the integer back to a picker type.</summary>
    /// <param name="value">The boxed integer or picker type to cast.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>The picker type. Values outside the named members are not rejected.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        (PickerType)value;
}
