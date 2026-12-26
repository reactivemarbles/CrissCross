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

/// <summary>Checks the color square's template and selection.</summary>
public sealed class SquareSliderTests
{
    /// <summary>The side length of the displayed control.</summary>
    private const double SideLength = 200D;

    /// <summary>The selection range on each axis.</summary>
    private const double Range = 100D;

    /// <summary>The selected horizontal coordinate.</summary>
    private const double SelectedX = 25D;

    /// <summary>The selected vertical coordinate.</summary>
    private const double SelectedY = 75D;

    /// <summary>The offset of the marker from its center.</summary>
    private const double MarkerRadius = 7D;

    /// <summary>The selected hue.</summary>
    private const double SelectedHue = 120D;

    /// <summary>The side length of a replacement bitmap.</summary>
    private const int BitmapSize = 4;

    /// <summary>The marker tracks the selected coordinates and the image tracks the bitmap.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_TracksSelectionAndBitmapChanges()
    {
        var finalValue = 0D;
        await WinUiThread.Run(async () =>
        {
            var slider = new SquareSlider { Width = SideLength, Height = SideLength, RangeX = Range, RangeY = Range };
            var changes = new List<string?>();
            slider.PropertyChanged += (_, args) => changes.Add(args.PropertyName);
            await TestWindow.Show(slider, async () =>
            {
                var image = TestWindow.Find<Image>(slider, "PART_Image")!;
                await Assert.That(image.Source).IsSameReferenceAs(slider.GradientBitmap);
                var surface = (Grid)VisualTreeHelper.GetParent(image);
                var canvas = (Canvas)surface.Children[1];
                var marker = (Grid)canvas.Children[0];
                var offset = (TranslateTransform)marker.RenderTransform;
                slider.HeadX = SelectedX;
                slider.HeadY = SelectedY;
                await Assert.That(offset.X).IsEqualTo((SideLength * SelectedX / Range) - MarkerRadius);
                await Assert.That(offset.Y).IsEqualTo(SideLength - (SideLength * SelectedY / Range) - MarkerRadius);
                slider.RangeX = 0D;
                await Assert.That(offset.X).IsEqualTo(-MarkerRadius);
                slider.RangeY = 0D;
                await Assert.That(offset.Y).IsEqualTo(SideLength - MarkerRadius);
                await Assert.That(changes.Contains(nameof(SquareSlider.RangeX))).IsTrue();
                await Assert.That(changes.Contains(nameof(SquareSlider.RangeY))).IsTrue();
                slider.GradientBitmap = null;
                await Assert.That(image.Source).IsNull();
                slider.Hue = SelectedHue;
                slider.PickerType = PickerType.HSL;
                var replacement = new WriteableBitmap(BitmapSize, BitmapSize);
                slider.GradientBitmap = replacement;
                await Assert.That(image.Source).IsSameReferenceAs(replacement);
                await Assert.That(changes.Contains(nameof(SquareSlider.GradientBitmap))).IsTrue();
                slider.Hue = 0D;
                slider.Hue = SelectedHue;
                await Assert.That(slider.PickerType).IsEqualTo(PickerType.HSL);
                finalValue = slider.Hue;
            });
        });

        await Assert.That(finalValue).IsEqualTo(SelectedHue);
    }
}
