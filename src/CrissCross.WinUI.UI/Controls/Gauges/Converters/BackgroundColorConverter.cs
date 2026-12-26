// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
#else
namespace CrissCross.WinUI.UI.Controls.Gauges.Converters;
#endif

/// <summary>Turns a background color into a gradient that is gray in the center. Other brushes stay as they are.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class BackgroundColorConverter : IValueConverter
{
    /// <summary>Provides the foreground gradient stop offset.</summary>
    private const double ForegroundGradientStopOffset = 0.982;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Converts a value.</summary>
    /// <param name="value">The value produced by the binding source.</param>
    /// <param name="targetType">The type of the binding target property.</param>
    /// <param name="parameter">The converter parameter to use.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>A converted value. If the method returns null, the valid null value is used.</returns>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is Brush brush and not SolidColorBrush)
        {
            return brush;
        }

        var color = value is SolidColorBrush solid ? solid.Color : Colors.Transparent;
        var gradient = new RadialGradientBrush();
        gradient.GradientStops.Add(new() { Offset = ForegroundGradientStopOffset, Color = color });
        gradient.GradientStops.Add(new() { Color = Color.FromArgb(0xFF, 0xAF, 0xB2, 0xB0) });
        return gradient;
    }

    /// <summary>Converts a value.</summary>
    /// <param name="value">The value that is produced by the binding target.</param>
    /// <param name="targetType">The type to convert to.</param>
    /// <param name="parameter">The converter parameter to use.</param>
    /// <param name="language">The binding language. The converter does not use it.</param>
    /// <returns>A converted value. If the method returns null, the valid null value is used.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) => value;
}
