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

/// <summary>Converts an <see cref="Microsoft.UI.Xaml.Controls.IconSourceElement"/> to an <see cref="IconElement"/>.</summary>
public partial class IconSourceElementConverter : IValueConverter
{
    /// <summary>Converts a value to an <see cref="IconElement" />.</summary>
    /// <param name="_">Unused dependency object required by the coercion callback signature.</param>
    /// <param name="baseValue">The value supplied to the dependency property.</param>
    /// <returns>An icon created from the source, or the original value if it is not an icon source element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static object ConvertToIconElement(DependencyObject _, object baseValue) => ConvertToIconElement(baseValue);

    /// <summary>Converts a value to an <see cref="IconElement"/>.</summary>
    /// <param name="value">The bound value to check for an icon source element.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>A new icon created from the source, or the original value if it is not an icon source element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, string language) =>
        ConvertToIconElement(value);

    /// <summary>Leaves the icon source unchanged when the target changes.</summary>
    /// <param name="value">The target icon. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        DependencyProperty.UnsetValue;

    /// <summary>Creates an icon from an icon source element.</summary>
    /// <param name="value">The value supplied to the icon property.</param>
    /// <returns>The generated icon, or the original value if it is not an icon source element.</returns>
    /// <exception cref="ArgumentException">The icon source element has no source.</exception>
    private static object ConvertToIconElement(object value)
    {
        if (value is not Microsoft.UI.Xaml.Controls.IconSourceElement iconSourceElement)
        {
            return value;
        }

        if (iconSourceElement.IconSource is null)
        {
            throw new ArgumentException(nameof(iconSourceElement.IconSource));
        }

        return iconSourceElement.IconSource.CreateIconElement();
    }
}
