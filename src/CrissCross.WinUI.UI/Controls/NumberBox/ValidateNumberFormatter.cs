// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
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
    public string FormatInt(int? value) => Format(value);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string FormatUInt(uint? value) => Format(value);

    /// <inheritdoc />
    public double? ParseDouble(string? value) =>
        double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var number) ? number : null;

    /// <inheritdoc />
    public int? ParseInt(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out var number) ? number : null;

    /// <inheritdoc />
    public uint? ParseUInt(string? value) =>
        uint.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out var number) ? number : null;

    /// <summary>Formats a nullable number using the current culture's general numeric format.</summary>
    /// <typeparam name="T">The numeric value type.</typeparam>
    /// <param name="value">The value to format.</param>
    /// <returns>The formatted value, or an empty string.</returns>
    private static string Format<T>(T? value)
        where T : struct, IFormattable =>
        value?.ToString(FormatSpecifier, CultureInfo.CurrentCulture) ?? string.Empty;
}
