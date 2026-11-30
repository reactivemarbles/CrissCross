// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;

namespace CrissCross.WPF.UI.Test.Helpers;

/// <summary>Converts between an application theme and the selected state of its option in a WPF binding.</summary>
/// <seealso cref="IValueConverter" />
public class EnumToBooleanConverter : IValueConverter
{
    /// <summary>Checks whether the current application theme matches the option's theme.</summary>
    /// <param name="value">The current theme. It must be a defined application theme.</param>
    /// <param name="targetType">The binding target type. The converter does not use it.</param>
    /// <param name="parameter">The option's theme as text, such as <c>Light</c>. Theme names are case-sensitive.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>A Boolean that is true when the themes match and false otherwise.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="value"/> is not a defined theme, or <paramref name="parameter"/> is not text the theme parser accepts.
    /// </exception>
    /// <exception cref="OverflowException">A numeric <paramref name="parameter"/> falls outside the theme type's range.</exception>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter is not string enumString)
        {
            throw new ArgumentException("ExceptionEnumToBooleanConverterParameterMustBeAnEnumName");
        }

        if (!Enum.IsDefined(typeof(CrissCross.WPF.UI.Appearance.ApplicationTheme), value))
        {
            throw new ArgumentException("ExceptionEnumToBooleanConverterValueMustBeAnEnum");
        }

        var enumValue = Enum.Parse<CrissCross.WPF.UI.Appearance.ApplicationTheme>(enumString);

        return enumValue.Equals(value);
    }

    /// <summary>Gets the theme for the option without checking whether the option is selected.</summary>
    /// <param name="value">The selected state sent by the binding. The converter does not use it.</param>
    /// <param name="targetType">The binding source type. The converter does not use it.</param>
    /// <param name="parameter">The theme to parse as text, such as <c>Dark</c>. Theme names are case-sensitive.</param>
    /// <param name="culture">The binding culture. It does not affect parsing.</param>
    /// <returns>The application theme parsed from <paramref name="parameter"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="parameter"/> is not text the theme parser accepts.</exception>
    /// <exception cref="OverflowException">A numeric <paramref name="parameter"/> falls outside the theme type's range.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter is not string enumString)
        {
            throw new ArgumentException("ExceptionEnumToBooleanConverterParameterMustBeAnEnumName");
        }

        return Enum.Parse<CrissCross.WPF.UI.Appearance.ApplicationTheme>(enumString);
    }
}
