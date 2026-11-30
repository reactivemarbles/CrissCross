// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Converts regular or filled Fluent symbol values to WPF symbol icons.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class IconElementConverter : TypeConverter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Checks whether the converter supports the source type.</summary>
    /// <param name="context">The WPF conversion context. The check does not use it.</param>
    /// <param name="sourceType">The type of the value to convert.</param>
    /// <returns>True for <see cref="SymbolRegular"/> or <see cref="SymbolFilled"/>. Otherwise, false.</returns>
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) => sourceType == typeof(SymbolRegular) || sourceType == typeof(SymbolFilled);

    /// <summary>Reports that the converter does not support conversion from an icon to another type.</summary>
    /// <param name="context">The WPF conversion context. The check does not use it.</param>
    /// <param name="destinationType">The requested destination type.</param>
    /// <returns>Always false.</returns>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType) => false;

    /// <summary>Creates a symbol icon in the same regular or filled style as the source.</summary>
    /// <param name="context">The WPF conversion context. The conversion does not use it.</param>
    /// <param name="culture">The caller's culture. It does not affect the symbol.</param>
    /// <param name="value">A regular or filled symbol value.</param>
    /// <returns>A new <see cref="SymbolIcon"/>, or null if the value is null or has an unsupported type.</returns>
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object? value) =>
        value switch
        {
            SymbolRegular symbolRegular => new SymbolIcon(symbolRegular),
            SymbolFilled symbolFilled => new SymbolIcon(symbolFilled.Swap(), SymbolIcon.DefaultFontSize, true),
            _ => null,
        };

    /// <summary>Rejects conversion from an icon to another type.</summary>
    /// <param name="context">The WPF conversion context. The converter does not use it.</param>
    /// <param name="culture">The caller's culture. The converter does not use it.</param>
    /// <param name="value">The value identified in the conversion error.</param>
    /// <param name="destinationType">The requested destination type.</param>
    /// <returns>This method never returns a value.</returns>
    /// <exception cref="NotSupportedException">The converter only creates icons and cannot convert them to another type.</exception>
    public override object ConvertTo(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object? value,
        Type destinationType) => throw GetConvertFromException(value);
}
