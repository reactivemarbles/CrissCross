// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where a <see cref="PassiveScrollViewer"/> sends wheel input.</summary>
public sealed class PassiveScrollViewerTests
{
    /// <summary>The ContentWidth test value.</summary>
    private const double ContentWidth = 1600D;

    /// <summary>The NegativeOffset test value.</summary>
    private const double NegativeOffset = -10D;

    /// <summary>The ContentHeight test value.</summary>
    private const double ContentHeight = 1800D;

    /// <summary>The OffsetTolerance test value.</summary>
    private const double OffsetTolerance = 0.01D;

    /// <summary>The parent gets the input when the viewer cannot scroll, or at an edge when spilling is on.</summary>
    /// <param name="isScrollingDisabled">Whether scrolling is off.</param>
    /// <param name="scrollableHeight">The largest offset.</param>
    /// <param name="verticalOffset">The current offset.</param>
    /// <param name="wheelDelta">The wheel movement.</param>
    /// <param name="isSpillEnabled">Whether input at an edge continues to the parent.</param>
    /// <param name="expected">Whether the parent gets the input.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, 500D, 100D, 120, false, true)]
    [Arguments(false, 0D, 0D, 120, false, true)]
    [Arguments(false, 500D, 0D, 120, true, true)]
    [Arguments(false, 500D, 0D, 120, false, false)]
    [Arguments(false, 500D, 0D, -120, true, false)]
    [Arguments(false, 500D, 500D, -120, true, true)]
    [Arguments(false, 500D, 500D, -120, false, false)]
    [Arguments(false, 500D, 500D, 120, true, false)]
    [Arguments(false, 500D, 100D, 120, true, false)]
    [Arguments(false, 500D, 100D, -120, true, false)]
    [Arguments(false, 500D, 0D, 0, true, false)]
    public async Task ShouldPassWheelToParent_DependsOnTheEdge(
        bool isScrollingDisabled,
        double scrollableHeight,
        double verticalOffset,
        int wheelDelta,
        bool isSpillEnabled,
        bool expected) =>
        await Assert.That(PassiveScrollViewer.ShouldPassWheelToParent(
            isScrollingDisabled,
            scrollableHeight,
            verticalOffset,
            wheelDelta,
            isSpillEnabled)).IsEqualTo(expected);

    /// <summary>Settings and scroll metrics stay synchronized with the native viewer.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NativeViewerReportsMetricsAndAppliesSettings()
    {
        var scrollChangesObserved = false;
        await WinUiThread.Run(async () =>
        {
            var viewer = new PassiveScrollViewer
            {
                Content = new Microsoft.UI.Xaml.Controls.Border { Width = ContentWidth, Height = ContentHeight },
                HorizontalScrollBarVisibility = ScrollBarVisibility.Visible,
                VerticalScrollBarVisibility = ScrollBarVisibility.Visible,
            };
            var changes = 0;
            viewer.ScrollChanged += (_, _) => changes++;
            await TestWindow.Show(viewer, async () =>
            {
                var part = await Assert.That(TestWindow.Find<ScrollViewer>(viewer, "PART_ScrollViewer")).IsNotNull();
                await Assert.That(await TestWindow.WaitUntil(() => viewer.ScrollableHeight > 0D && viewer.ScrollableWidth > 0D)).IsTrue();
                await Assert.That(viewer.ExtentHeight).IsEqualTo(part.ExtentHeight);
                await Assert.That(viewer.ExtentWidth).IsEqualTo(part.ExtentWidth);
                await Assert.That(viewer.ViewportHeight).IsEqualTo(part.ViewportHeight);
                await Assert.That(viewer.ViewportWidth).IsEqualTo(part.ViewportWidth);
                viewer.IsScrollSpillEnabled = false;
                viewer.VerticalScrollMode = ScrollMode.Enabled;
                viewer.HorizontalScrollMode = ScrollMode.Enabled;
                await Assert.That(part.IsVerticalScrollChainingEnabled).IsFalse();
                await Assert.That(part.IsHorizontalScrollChainingEnabled).IsFalse();
                await Assert.That(part.VerticalScrollMode).IsEqualTo(ScrollMode.Enabled);
                await Assert.That(part.HorizontalScrollMode).IsEqualTo(ScrollMode.Enabled);
                await VerifyScrollCommands(viewer);
                viewer.ScrollToBottom();
                viewer.ScrollToRightEnd();
                await Assert.That(await TestWindow.WaitUntil(() =>
                    Math.Abs(viewer.VerticalOffset - viewer.ScrollableHeight) < OffsetTolerance
                    && Math.Abs(viewer.HorizontalOffset - viewer.ScrollableWidth) < OffsetTolerance)).IsTrue();
                viewer.ScrollToTop();
                viewer.ScrollToLeftEnd();
                await Assert.That(await TestWindow.WaitUntil(() => Math.Abs(viewer.VerticalOffset) < OffsetTolerance && Math.Abs(viewer.HorizontalOffset) < OffsetTolerance)).IsTrue();
                viewer.ScrollToVerticalOffset(double.NaN);
                viewer.ScrollToHorizontalOffset(NegativeOffset);
                await Assert.That(await TestWindow.WaitUntil(() => Math.Abs(viewer.VerticalOffset) < OffsetTolerance && Math.Abs(viewer.HorizontalOffset) < OffsetTolerance)).IsTrue();
                scrollChangesObserved = changes > 0;
                await Assert.That(viewer.ComputedVerticalScrollBarVisibility).IsEqualTo(part.ComputedVerticalScrollBarVisibility);
                await Assert.That(viewer.ComputedHorizontalScrollBarVisibility).IsEqualTo(part.ComputedHorizontalScrollBarVisibility);
            });
        });
        await Assert.That(scrollChangesObserved).IsTrue();
    }

    /// <summary>Checks the viewer's paired scroll commands.</summary>
    /// <param name="viewer">The viewer under test.</param>
    /// <returns>The completion of the checks.</returns>
    private static async Task VerifyScrollCommands(PassiveScrollViewer viewer)
    {
        viewer.ScrollToEnd();
        await Assert.That(await TestWindow.WaitUntil(() =>
            Math.Abs(viewer.VerticalOffset - viewer.ScrollableHeight) < OffsetTolerance
            && Math.Abs(viewer.HorizontalOffset - viewer.ScrollableWidth) < OffsetTolerance)).IsTrue();
        viewer.ScrollToHome();
        await Assert.That(await TestWindow.WaitUntil(() => Math.Abs(viewer.VerticalOffset) < OffsetTolerance && Math.Abs(viewer.HorizontalOffset) < OffsetTolerance)).IsTrue();
        viewer.LineDown();
        viewer.LineRight();
        await Assert.That(await TestWindow.WaitUntil(() => viewer.VerticalOffset > 0D && viewer.HorizontalOffset > 0D)).IsTrue();
        viewer.LineUp();
        viewer.LineLeft();
        await Assert.That(await TestWindow.WaitUntil(() => Math.Abs(viewer.VerticalOffset) < OffsetTolerance && Math.Abs(viewer.HorizontalOffset) < OffsetTolerance)).IsTrue();
        viewer.PageDown();
        viewer.PageRight();
        await Assert.That(await TestWindow.WaitUntil(() => viewer.VerticalOffset > 0D && viewer.HorizontalOffset > 0D)).IsTrue();
        viewer.PageUp();
        viewer.PageLeft();
        await Assert.That(await TestWindow.WaitUntil(() => Math.Abs(viewer.VerticalOffset) < OffsetTolerance && Math.Abs(viewer.HorizontalOffset) < OffsetTolerance)).IsTrue();
    }
}
