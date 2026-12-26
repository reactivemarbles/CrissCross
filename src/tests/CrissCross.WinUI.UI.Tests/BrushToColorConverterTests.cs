// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the colors of <see cref="BrushToColorConverter"/>.</summary>
public sealed class BrushToColorConverterTests
{
    /// <summary>A color passes through.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_KeepsAColor()
    {
        var color = Color.FromArgb(byte.MaxValue, 1, 0, 0);

        await Assert.That(new BrushToColorConverter().Convert(color, typeof(Color), string.Empty, string.Empty)).IsEqualTo(color);
    }

    /// <summary>A solid brush gives its color, and other input gives red.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_ReadsABrush()
    {
        var color = Color.FromArgb(byte.MaxValue, 1, 0, 0);
        var (converted, fallback) = await WinUiThread.Run(() =>
        {
            var converter = new BrushToColorConverter();
            return (
                converter.Convert(new SolidColorBrush(color), typeof(Color), string.Empty, string.Empty),
                converter.Convert(string.Empty, typeof(Color), string.Empty, string.Empty));
        });

        await Assert.That(converted).IsEqualTo(color);
        await Assert.That(fallback).IsEqualTo(Colors.Red);
    }
}
