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

/// <summary>Converts an <see cref="IconSourceElement"/> to an <see cref="IconElement"/>.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class IconSourceElementConverter : IValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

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
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns>A new icon created from the source, or the original value if it is not an icon source element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        ConvertToIconElement(value);

    /// <summary>Leaves the icon source unchanged when the target changes.</summary>
    /// <param name="value">The target icon. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;

    /// <summary>Creates an icon from an icon source element.</summary>
    /// <param name="value">The value supplied to the icon property.</param>
    /// <returns>The generated icon, or the original value if it is not an icon source element.</returns>
    /// <exception cref="ArgumentException">The icon source element has no source.</exception>
    private static object ConvertToIconElement(object value)
    {
        if (value is not IconSourceElement iconSourceElement)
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
