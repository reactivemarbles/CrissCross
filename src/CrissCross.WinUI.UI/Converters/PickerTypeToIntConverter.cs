// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Converts between a picker type and its integer value.</summary>
public sealed partial class PickerTypeToIntConverter : IValueConverter
{
    /// <summary>Reads the integer value of the picker type.</summary>
    /// <param name="value">The boxed picker type or its underlying integer.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The corresponding integer without any range check.</returns>
    public object Convert(object value, Type targetType, object parameter, string language) => (int)value;

    /// <summary>Converts the integer back to a picker type.</summary>
    /// <param name="value">The boxed integer or picker type to cast.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The picker type. Values outside the named members are not rejected.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        (PickerType)value;
}
