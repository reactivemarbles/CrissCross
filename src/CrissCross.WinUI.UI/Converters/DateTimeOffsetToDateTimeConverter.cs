// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Converts offset-aware dates for WinUI calendar controls.</summary>
public sealed partial class DateTimeOffsetToDateTimeConverter : IValueConverter
{
    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, string language) =>
        value switch
        {
            DateTimeOffset date => date.LocalDateTime,
            null => null,
            _ => DependencyProperty.UnsetValue,
        };

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, string language) =>
        value switch
        {
            DateTime date => new DateTimeOffset(date),
            null => null,
            _ => DependencyProperty.UnsetValue,
        };
}
