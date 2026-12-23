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

/// <summary>Checks the brushes of <see cref="ColorToSolidColorBrushConverter"/>.</summary>
public sealed class ColorToSolidColorBrushConverterTests
{
    /// <summary>The brush has the color.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_CreatesABrush()
    {
        var color = Color.FromArgb(0, 1, byte.MaxValue, 0);
        var result = await WinUiThread.Run(() =>
            ((SolidColorBrush)new ColorToSolidColorBrushConverter().Convert(color, typeof(Brush), string.Empty, string.Empty)).Color);

        await Assert.That(result).IsEqualTo(color);
    }

    /// <summary>The way back leaves the value as it is.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_KeepsTheValue()
    {
        var value = new object();

        await Assert.That(new ColorToSolidColorBrushConverter().ConvertBack(value, typeof(Color), string.Empty, string.Empty)).IsSameReferenceAs(value);
    }
}
