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

/// <summary>Converts a navigation back-button setting to a visibility value for a binding.</summary>
public sealed partial class BackButtonVisibilityToVisibilityConverter : IValueConverter
{
    /// <summary>Collapses the button for unsupported input or an explicit collapsed setting.</summary>
    /// <param name="value">The back-button visibility setting.</param>
    /// <param name="targetType">The expected binding target type. The converter does not use it.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. Visibility does not depend on it.</param>
    /// <returns>Collapsed for an invalid input or a collapsed setting; visible for all other settings.</returns>
    public object Convert(object value, Type targetType, object parameter, string language) => value is not NavigationViewBackButtonVisible backButtonVisibility
        ? Visibility.Collapsed
        : backButtonVisibility switch
            {
                NavigationViewBackButtonVisible.Collapsed => Visibility.Collapsed,
                _ => (object)Visibility.Visible,
            };

    /// <summary>Leaves the back-button setting unchanged when the target changes.</summary>
    /// <param name="value">The target visibility. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        DependencyProperty.UnsetValue;
}
