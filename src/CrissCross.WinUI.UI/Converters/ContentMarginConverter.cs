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

/// <summary>Gives content a margin only when there is something to show.</summary>
[DebuggerDisplay("ContentMarginConverter")]
public sealed partial class ContentMarginConverter : IValueConverter
{
    /// <summary>Gets the margin of the content.</summary>
    /// <param name="value">The content.</param>
    /// <param name="targetType">The unused target property type.</param>
    /// <param name="parameter">The margin for content that is not empty.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The margin, or zero for missing content and empty text.</returns>
    public object Convert(object? value, Type targetType, object? parameter, string language) =>
        value is null or "" || parameter is not Thickness margin ? default(Thickness) : margin;

    /// <summary>Leaves the content unchanged when the margin changes.</summary>
    /// <param name="value">The margin. It is ignored.</param>
    /// <param name="targetType">The unused source property type.</param>
    /// <param name="parameter">The unused converter argument.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns><see cref="DependencyProperty.UnsetValue"/> to skip the source update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        DependencyProperty.UnsetValue;
}
