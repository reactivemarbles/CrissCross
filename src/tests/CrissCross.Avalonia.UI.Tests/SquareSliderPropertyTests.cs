// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using CsCheck;
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a square slider keeps both values in range and follows the pointer.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class SquareSliderPropertyTests
{
    /// <summary>The largest value tried.</summary>
    private const double Largest = 1_000;

    /// <summary>The largest rounding difference allowed.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>Checks a value ends up in its range, and is only changed when it was outside.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_StayInRange() =>
        await Assert.That(static () => Gen.Double[-Largest, Largest].Array[3].Sample(
            static numbers =>
            {
                var (value, minimum, maximum) = (numbers[0], Math.Min(numbers[1], numbers[^1]), Math.Max(numbers[1], numbers[^1]));
                var slider = new SquareSlider { ValueX = value, ValueY = value, MinimumX = minimum, MaximumX = maximum, MinimumY = minimum, MaximumY = maximum };
                var fraction = SquareSlider.GetFraction(slider.ValueX, minimum, maximum);
                return Exactly.Same(slider.ValueX, Math.Clamp(value, minimum, maximum))
                    && Exactly.Same(slider.ValueY, slider.ValueX)
                    && fraction is >= 0 and <= 1
                    && Math.Abs(minimum + (fraction * (maximum - minimum)) - slider.ValueX) < Tolerance;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a range the wrong way round and a missing number give the minimum.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusableRange_GivesTheMinimum()
    {
        await Assert.That(SquareSlider.Limit(0, 1, -1)).IsEqualTo(1);
        await Assert.That(SquareSlider.Limit(double.NaN, -1, 1)).IsEqualTo(-1);
        await Assert.That(SquareSlider.GetFraction(1, 1, 1)).IsEqualTo(0);
    }

    /// <summary>Checks pressing and dragging moves the thumb and both values, with the vertical value growing upwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dragging_MovesTheThumb()
    {
        const double quarter = 0.25;
        const double half = 0.5;
        const double far = 1_000;
        var slider = new SquareSlider();
        using var host = new ControlHost(slider);
        var canvas = host.Find<Canvas>("PART_Canvas");
        var thumb = host.Find<Border>("PART_Thumb");
        var start = host.GetPosition(canvas, canvas.Bounds.Width * quarter, canvas.Bounds.Height * quarter);

        host.Window.MouseMove(start);
        await Assert.That(slider.ValueX).IsNotEqualTo(quarter);

        host.Window.MouseDown(start, MouseButton.Left);
        await Assert.That(slider.ValueX).IsEqualTo(quarter).Within(Tolerance);
        await Assert.That(slider.ValueY).IsEqualTo(1 - quarter).Within(Tolerance);
        await Assert.That(Canvas.GetLeft(thumb)).IsEqualTo((canvas.Bounds.Width * quarter) - (slider.ThumbSize * half)).Within(Tolerance);

        host.Window.MouseMove(host.GetPosition(canvas, far, far), RawInputModifiers.LeftMouseButton);
        await Assert.That(slider.ValueX).IsEqualTo(slider.MaximumX);
        await Assert.That(slider.ValueY).IsEqualTo(slider.MinimumY);

        host.Window.MouseUp(start, MouseButton.Left);
        host.Window.MouseMove(start);
        await Assert.That(slider.ValueX).IsEqualTo(slider.MaximumX);

        slider.ThumbSize = 0;
        await Assert.That(Canvas.GetLeft(thumb)).IsEqualTo(canvas.Bounds.Width);
    }
}
