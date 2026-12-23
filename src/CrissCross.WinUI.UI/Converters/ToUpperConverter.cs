// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Converts string values to upper case.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ToUpperConverter : IValueConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Converts a value.</summary>
    /// <param name="value">The value produced by the binding source.</param>
    /// <param name="targetType">The type of the binding target property.</param>
    /// <param name="parameter">The converter parameter to use.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>An upper-case invariant string, or <see langword="null"/> when the value is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object? Convert(object? value, Type targetType, object? parameter, string language) =>
        value?.ToString()?.ToUpperInvariant();

    /// <summary>Passes a converted value back without modification.</summary>
    /// <param name="value">The value produced by the binding target.</param>
    /// <param name="targetType">The type to convert to.</param>
    /// <param name="parameter">The converter parameter to use.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The original value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object? ConvertBack(object? value, Type targetType, object? parameter, string language) => value;
}
