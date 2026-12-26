// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the hue slider's template and selected angle.</summary>
public sealed class HueSliderTests
{
    /// <summary>The selected angle in degrees.</summary>
    private const double SelectedHue = 135D;

    /// <summary>The wheel step in degrees.</summary>
    private const double WheelStep = 5D;

    /// <summary>The expected dimension of the generated ring.</summary>
    private const int RingDimension = 520;

    /// <summary>The position of the marker grid in the ring template.</summary>
    private const int MarkerIndex = 3;

    /// <summary>The selected hue rotates the marker and the template displays the generated ring.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_DisplaysRingAndTracksSelectedHue()
    {
        var finalValue = 0D;
        await WinUiThread.Run(async () =>
        {
            var slider = new HueSlider { Value = SelectedHue, SmallChange = WheelStep };
            await TestWindow.Show(slider, async () =>
            {
                var ring = TestWindow.Find<Image>(slider, "PART_Ring")!;
                await Assert.That(ring.Source).IsTypeOf<WriteableBitmap>();
                var bitmap = (WriteableBitmap)ring.Source;
                await Assert.That(bitmap.PixelWidth).IsEqualTo(RingDimension);
                await Assert.That(bitmap.PixelHeight).IsEqualTo(RingDimension);
                var grid = (Grid)VisualTreeHelper.GetParent(ring);
                var marker = (Grid)grid.Children[MarkerIndex];
                var rotation = (RotateTransform)((TransformGroup)marker.RenderTransform).Children[0];
                await Assert.That(rotation.Angle).IsEqualTo(SelectedHue);
                await Assert.That(slider.SmallChange).IsEqualTo(WheelStep);
                slider.Value = 0D;
                await Assert.That(rotation.Angle).IsEqualTo(0D);
                slider.Value = SelectedHue;
                finalValue = rotation.Angle;
            });
        });

        await Assert.That(finalValue).IsEqualTo(SelectedHue);
    }
}
