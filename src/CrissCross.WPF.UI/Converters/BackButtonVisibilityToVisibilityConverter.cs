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

/// <summary>Converts a navigation back-button setting to a visibility value for a binding.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class BackButtonVisibilityToVisibilityConverter : IValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Collapses the button for unsupported input or an explicit collapsed setting.</summary>
    /// <param name="value">The back-button visibility setting.</param>
    /// <param name="targetType">The expected binding target type. The converter does not use it.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="culture">The binding culture. Visibility does not depend on it.</param>
    /// <returns>Collapsed for an invalid input or a collapsed setting; visible for all other settings.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not NavigationViewBackButtonVisible backButtonVisibility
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
    /// <param name="culture">The binding culture. The converter does not use it.</param>
    /// <returns><see cref="Binding.DoNothing"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
