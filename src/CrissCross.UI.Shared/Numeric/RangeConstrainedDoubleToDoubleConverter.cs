// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Data;
#else
using System.Windows.Data;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Converters;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Represents RangeConstrainedDoubleToDoubleConverter.</summary>
/// <seealso cref="DependencyObject" />
/// <seealso cref="IValueConverter" />
#if CRISSCROSS_WINUI
[DebuggerDisplay("RangeConstrainedDoubleToDoubleConverter: {Min}")]
#else
[ValueConversion(typeof(double), typeof(string))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
#if CRISSCROSS_WINUI
public sealed partial class RangeConstrainedDoubleToDoubleConverter : DependencyObject, IValueConverter
#else
public sealed class RangeConstrainedDoubleToDoubleConverter : DependencyObject, IValueConverter
#endif
{
    /// <summary>The minimum property.</summary>
    private static readonly DependencyProperty _minProperty = DependencyProperty.Register(
        nameof(Min),
        typeof(double),
        typeof(RangeConstrainedDoubleToDoubleConverter),
        new(0.0));

    /// <summary>The maximum property.</summary>
    private static readonly DependencyProperty _maxProperty = DependencyProperty.Register(
        nameof(Max),
        typeof(double),
        typeof(RangeConstrainedDoubleToDoubleConverter),
        new(1.0));

    /// <summary>Gets or sets determines the minimum of the parameters.</summary>
    /// <value>
    /// The minimum.
    /// </value>
    public double Min
    {
        get => (double)GetValue(_minProperty);
        set => SetValue(_minProperty, value);
    }

    /// <summary>Gets or sets determines the maximum of the parameters.</summary>
    /// <value>
    /// The maximum.
    /// </value>
    public double Max
    {
        get => (double)GetValue(_maxProperty);
        set => SetValue(_maxProperty, value);
    }

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif

#if CRISSCROSS_WINUI
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, string language) => value;
#else
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value;
#endif

#if CRISSCROSS_WINUI
    /// <inheritdoc />
    public object ConvertBack(object value, Type targetType, object parameter, string language) => ClampValue(value);
#else
    /// <inheritdoc />
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => ClampValue(value);
#endif

    /// <summary>Reads a numeric value and limits it to the configured range.</summary>
    /// <param name="value">The binding value from the target.</param>
    /// <returns>The clamped number or the platform's unset value if the text is invalid.</returns>
    private object ClampValue(object value)
    {
        ArgumentExceptionHelper.ThrowIfNull(value);

        return !double.TryParse(
            ((string)value).Replace(',', '.'),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out var result)
            ? DependencyProperty.UnsetValue
#if CRISSCROSS_WINUI
            : Math.Clamp(result, Min, Max);
#else
            : MathExtensions.Clamp(result, Min, Max);
#endif
    }
}
