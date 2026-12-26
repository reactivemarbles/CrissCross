// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the gauge background of <see cref="BackgroundColorConverter"/>.</summary>
public sealed class BackgroundColorConverterTests
{
    /// <summary>A solid brush becomes a gradient with its color at the edge, and a gradient stays as it is.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_AddsAGradientToASolidBrush()
    {
        var color = Color.FromArgb(byte.MaxValue, 1, 0, 0);
        var (edge, isKept) = await WinUiThread.Run(() =>
        {
            var converter = new BackgroundColorConverter();
            var gradient = (RadialGradientBrush)converter.Convert(new SolidColorBrush(color), typeof(Brush), string.Empty, string.Empty);
            var kept = converter.Convert(gradient, typeof(Brush), string.Empty, string.Empty);
            return (gradient.GradientStops.MaxBy(static stop => stop.Offset)!.Color, ReferenceEquals(gradient, kept));
        });

        await Assert.That(edge).IsEqualTo(color);
        await Assert.That(isKept).IsTrue();
    }

    /// <summary>The way back leaves the value as it is.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_KeepsTheValue()
    {
        var value = new object();

        await Assert.That(new BackgroundColorConverter().ConvertBack(value, typeof(Brush), string.Empty, string.Empty)).IsSameReferenceAs(value);
    }
}
