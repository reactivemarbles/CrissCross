// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
#else
namespace CrissCross.WinUI.UI.Controls.Gauges.Converters;
#endif

/// <summary>Formats a number with a fixed number of decimal places.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class DecimalConverter : IValueConverter
{
    /// <summary>The largest number of decimal places that a format accepts.</summary>
    private const int MaximumDecimals = 99;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Formats a number for the current culture.</summary>
    /// <param name="value">The number.</param>
    /// <param name="targetType">The type of the binding target property. The converter does not use it.</param>
    /// <param name="parameter">The number of decimal places, as a number or as text. The default is zero.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The text, or zero if the value is not a number.</returns>
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is double number ? Format(number, GetDecimals(parameter), CultureInfo.CurrentCulture) : "0";

    /// <summary>Passes the value back unchanged.</summary>
    /// <param name="value">The value that is produced by the binding target.</param>
    /// <param name="targetType">The type to convert to.</param>
    /// <param name="parameter">The converter parameter to use.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>The value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) => value;

    /// <summary>Formats a number.</summary>
    /// <param name="value">The number.</param>
    /// <param name="decimals">The number of decimal places. A count below zero stands for none.</param>
    /// <param name="culture">The culture that supplies the decimal separator.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Format(double value, int decimals, CultureInfo culture) =>
        value.ToString($"F{Math.Clamp(decimals, 0, MaximumDecimals).ToString(CultureInfo.InvariantCulture)}", culture);

    /// <summary>Reads the number of decimal places from a converter parameter.</summary>
    /// <param name="parameter">The parameter.</param>
    /// <returns>The number, or zero if the parameter does not hold one.</returns>
    private static int GetDecimals(object? parameter) => parameter switch
    {
        int number => number,
        string text when int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) => number,
        _ => 0,
    };
}
