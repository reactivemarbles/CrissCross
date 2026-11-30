// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Formats and parses numbers using the current culture.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ValidateNumberFormatter : INumberFormatter, INumberParser
{
    /// <summary>The general numeric format specifier.</summary>
    private const string FormatSpecifier = "G";

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string FormatDouble(double? value) => Format(value);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string FormatInt(int? value) => FormatDouble(value);

    /// <inheritdoc />
    public string FormatUInt(uint? value) =>
        value is { } number ? Format<uint>(number) : string.Empty;

    /// <summary>Parses a floating-point number using the current culture.</summary>
    /// <param name="value">The text to parse. It may be null.</param>
    /// <returns>The parsed number, or zero if parsing fails.</returns>
    public double? ParseDouble(string? value)
    {
        _ = double.TryParse(value, out var d);

        return d;
    }

    /// <summary>Parses a signed integer using the current culture.</summary>
    /// <param name="value">The text to parse. It may be null.</param>
    /// <returns>The parsed integer, or zero if parsing fails.</returns>
    public int? ParseInt(string? value)
    {
        _ = int.TryParse(value, out var i);

        return i;
    }

    /// <summary>Parses an unsigned integer using the current culture.</summary>
    /// <param name="value">The text to parse. It may be null.</param>
    /// <returns>The parsed integer, or zero if parsing fails.</returns>
    public uint? ParseUInt(string? value)
    {
        _ = uint.TryParse(value, out var ui);

        return ui;
    }

    /// <summary>Formats a nullable number using the current culture's general numeric format.</summary>
    /// <typeparam name="T">The numeric value type.</typeparam>
    /// <param name="value">The value to format.</param>
    /// <returns>The formatted value, or an empty string.</returns>
    private static string Format<T>(T? value)
        where T : struct, IFormattable =>
        value?.ToString(FormatSpecifier, GetCurrentCultureConverter()) ?? string.Empty;

    /// <summary>Selects the culture used to display numbers.</summary>
    /// <returns>The current culture, which supplies its numeric separators.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CultureInfo GetCurrentCultureConverter() => CultureInfo.CurrentCulture;
}
