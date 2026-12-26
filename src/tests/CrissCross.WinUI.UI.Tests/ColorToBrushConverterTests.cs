// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the brushes of <see cref="ColorToBrushConverter"/>.</summary>
public sealed class ColorToBrushConverterTests
{
    /// <summary>A color survives the way through a brush, with its opacity.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Color_SurvivesTheBrush()
    {
        var color = Color.FromArgb(0, 1, byte.MaxValue, 0);
        var result = await WinUiThread.Run(() =>
        {
            var converter = new ColorToBrushConverter();
            var brush = converter.Convert(color, typeof(Brush), string.Empty, string.Empty);
            return converter.ConvertBack(brush, typeof(Color), string.Empty, string.Empty);
        });

        await Assert.That(result).IsEqualTo(color);
    }
}
