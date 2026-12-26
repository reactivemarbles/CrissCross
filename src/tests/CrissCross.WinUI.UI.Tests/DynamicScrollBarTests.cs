// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks synchronization with the native scroll bar.</summary>
public sealed class DynamicScrollBarTests
{
    /// <summary>The InitialValue test value.</summary>
    private const double InitialValue = 40D;

    /// <summary>The InitialMaximum test value.</summary>
    private const double InitialMaximum = 200D;

    /// <summary>The UpdatedValue test value.</summary>
    private const double UpdatedValue = 100D;

    /// <summary>The InitialViewport test value.</summary>
    private const double InitialViewport = 50D;

    /// <summary>The LargeChange test value.</summary>
    private const double LargeChange = 25D;

    /// <summary>The UpdatedMaximum test value.</summary>
    private const double UpdatedMaximum = 300D;

    /// <summary>The SmallChange test value.</summary>
    private const double SmallChange = 2D;

    /// <summary>The UpdatedThumbValue test value.</summary>
    private const double UpdatedThumbValue = 150D;

    /// <summary>The UpdatedViewport test value.</summary>
    private const double UpdatedViewport = 75D;

    /// <summary>The UpdatedMinimum test value.</summary>
    private const double UpdatedMinimum = 20D;

    /// <summary>The InitialMinimum test value.</summary>
    private const double InitialMinimum = 10D;

    /// <summary>Range changes flow to the template and native thumb changes flow back.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NativeThumbAndRangeRemainSynchronized()
    {
        var synchronizedValue = 0D;
        await WinUiThread.Run(async () =>
        {
            var bar = new DynamicScrollBar
            {
                Maximum = InitialMaximum,
                Minimum = InitialMinimum,
                Value = InitialValue,
                SmallChange = SmallChange,
                LargeChange = LargeChange,
                ViewportSize = InitialViewport,
            };
            await TestWindow.Show(bar, async () =>
            {
                var part = await Assert.That(TestWindow.Find<ScrollBar>(bar, "PART_ScrollBar")).IsNotNull();
                await Assert.That(part.Minimum).IsEqualTo(InitialMinimum);
                await Assert.That(part.Maximum).IsEqualTo(InitialMaximum);
                await Assert.That(part.Value).IsEqualTo(InitialValue);
                await Assert.That(part.SmallChange).IsEqualTo(SmallChange);
                await Assert.That(part.LargeChange).IsEqualTo(LargeChange);
                await Assert.That(part.ViewportSize).IsEqualTo(InitialViewport);
                bar.Maximum = UpdatedMaximum;
                bar.Minimum = UpdatedMinimum;
                bar.ViewportSize = UpdatedViewport;
                bar.Value = UpdatedValue;
                await Assert.That(part.Maximum).IsEqualTo(UpdatedMaximum);
                await Assert.That(part.Minimum).IsEqualTo(UpdatedMinimum);
                await Assert.That(part.ViewportSize).IsEqualTo(UpdatedViewport);
                await Assert.That(part.Value).IsEqualTo(UpdatedValue);
                part.Value = UpdatedThumbValue;
                synchronizedValue = bar.Value;
            });
        });

        await Assert.That(synchronizedValue).IsEqualTo(UpdatedThumbValue);
    }

    /// <summary>Scrolling immediately activates the bar and a zero timeout immediately clears it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ScrollingControlsInteractionState()
    {
        var timeout = -1;
        await WinUiThread.Run(async () =>
        {
            var bar = new DynamicScrollBar { Timeout = 0, Orientation = Orientation.Horizontal };
            await TestWindow.Show(bar, async () =>
            {
                bar.IsScrolling = true;
                await Assert.That(bar.IsInteracted).IsTrue();
                bar.IsScrolling = false;
                await Assert.That(bar.IsInteracted).IsFalse();
                await Assert.That(bar.Orientation).IsEqualTo(Orientation.Horizontal);
                timeout = bar.Timeout;
            });
        });
        await Assert.That(timeout).IsEqualTo(0);
    }
}
