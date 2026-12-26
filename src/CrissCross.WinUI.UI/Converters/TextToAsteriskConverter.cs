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

/// <summary>Displays asterisks instead of the source text in a one-way binding.</summary>
public sealed partial class TextToAsteriskConverter : IValueConverter
{
    /// <summary>Replaces each UTF-16 code unit of the source's string form with an asterisk.</summary>
    /// <param name="value">The source object whose string form supplies the length.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not pass it to the source.</param>
    /// <returns>The mask, or an empty string when the source or its string form is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, string language) =>
        new string('*', value?.ToString()?.Length ?? 0);

    /// <summary>Leaves the source unchanged when the masked text changes.</summary>
    /// <param name="value">The target text. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        DependencyProperty.UnsetValue;
}
