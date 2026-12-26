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

/// <summary>Checks live realization and scrolling of wrapped items.</summary>
public sealed class VirtualizingWrapPanelTests
{
    /// <summary>The ItemCount test value.</summary>
    private const int ItemCount = 200;

    /// <summary>The TargetItemIndex test value.</summary>
    private const int TargetItemIndex = 160;

    /// <summary>The ItemHeight test value.</summary>
    private const double ItemHeight = 50D;

    /// <summary>The ItemWidth test value.</summary>
    private const double ItemWidth = 100D;

    /// <summary>The LastItemIndex test value.</summary>
    private const int LastItemIndex = 199;

    /// <summary>Line, wheel and page commands follow the active axis in both scroll units.</summary>
    /// <param name="horizontal">Whether columns advance horizontally.</param>
    /// <param name="pixel">Whether commands use pixel distances.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task ScrollCommandsFollowOrientationAndUnit(bool horizontal, bool pixel)
    {
        var released = false;
        await WinUiThread.Run(async () =>
        {
            var items = new int[ItemCount];
            var panel = new VirtualizingWrapPanel
            {
                ItemsSource = items,
                Orientation = horizontal ? Orientation.Horizontal : Orientation.Vertical,
                ItemSize = new(ItemWidth, ItemHeight),
                ScrollUnit = pixel ? ScrollUnit.Pixel : ScrollUnit.Item,
                CacheLength = 0D,
                ItemTemplate = (DataTemplate)XamlReader.Load(
                    "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'><Border Width='100' Height='50'/></DataTemplate>"),
            };
            var owner = new ScrollViewer
            {
                Content = panel,
                HorizontalScrollMode = horizontal ? ScrollMode.Enabled : ScrollMode.Disabled,
                VerticalScrollMode = horizontal ? ScrollMode.Disabled : ScrollMode.Enabled,
                HorizontalScrollBarVisibility = horizontal ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = horizontal ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto,
            };
            await TestWindow.Show(owner, async () =>
            {
                await Assert.That(await TestWindow.WaitUntil(() => horizontal
                    ? panel.ExtentWidth > panel.ViewportWidth
                    : panel.ExtentHeight > panel.ViewportHeight)).IsTrue();
                panel.ScrollOwner = owner;
                await Assert.That(panel.CanHorizontallyScroll).IsEqualTo(horizontal);
                await Assert.That(panel.CanVerticallyScroll).IsEqualTo(!horizontal);
                await Assert.That(panel.MakeVisible(null, default).Width).IsEqualTo(0D);
                var first = await Assert.That(panel.TryGetElement(0)).IsNotNull();
                var visible = panel.MakeVisible(first, new(0D, 0D, ItemWidth, ItemHeight));
                await Assert.That(visible.Width).IsEqualTo(ItemWidth);
                await Assert.That(visible.Height).IsEqualTo(ItemHeight);
                await VerifyScrollCommands(panel, owner, horizontal);

                panel.BringIndexIntoView(TargetItemIndex);
                await Assert.That(await TestWindow.WaitUntil(() => panel.TryGetElement(TargetItemIndex) is not null)).IsTrue();
                panel.IsVirtualizing = false;
                panel.UpdateLayout();
                await Assert.That(await TestWindow.WaitUntil(() => panel.TryGetElement(0) is not null && panel.TryGetElement(LastItemIndex) is not null)).IsTrue();
                owner.Content = null;
                released = await TestWindow.WaitUntil(() => panel.ScrollOwner is null);
            });
        });
        await Assert.That(released).IsTrue();
    }

    /// <summary>Fixed size items wrap into rows and an item can be brought into view.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WrappedItemsFollowScrollPositionAndSourceChanges()
    {
        var ownerReleased = false;
        await WinUiThread.Run(async () =>
        {
            var items = new System.Collections.ObjectModel.ObservableCollection<int>();
            for (var index = 0; index < ItemCount; index++)
            {
                items.Add(index);
            }

            var panel = new VirtualizingWrapPanel
            {
                ItemsSource = items,
                ItemSize = new(ItemWidth, ItemHeight),
                SpacingMode = SpacingMode.None,
                CacheLength = 0D,
                ItemTemplate = (DataTemplate)XamlReader.Load(
                    "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>"
                    + "<Border Width='100' Height='50'><TextBlock Text='{Binding}'/></Border>"
                    + "</DataTemplate>"),
            };
            var owner = new ScrollViewer
            {
                Content = panel,
                VerticalScrollMode = ScrollMode.Enabled,
                HorizontalScrollMode = ScrollMode.Disabled,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            };
            await TestWindow.Show(owner, async () =>
            {
                await Assert.That(panel.ScrollOwner).IsSameReferenceAs(owner);
                await Assert.That(panel.CanVerticallyScroll).IsTrue();
                await Assert.That(panel.CanHorizontallyScroll).IsFalse();
                await Assert.That(await TestWindow.WaitUntil(() => panel.ExtentHeight > panel.ViewportHeight)).IsTrue();
                await Assert.That(panel.TryGetElement(0)).IsNotNull();
                await Assert.That(panel.TryGetElement(LastItemIndex)).IsNull();
                panel.BringIndexIntoView(TargetItemIndex);
                await Assert.That(await TestWindow.WaitUntil(() => panel.VerticalOffset > 0D && panel.TryGetElement(TargetItemIndex) is not null)).IsTrue();
                panel.ScrollUnit = ScrollUnit.Pixel;
                panel.SetVerticalOffset(0D);
                await Assert.That(await TestWindow.WaitUntil(() => panel.VerticalOffset == 0D)).IsTrue();
                panel.LineDown();
                await Assert.That(await TestWindow.WaitUntil(() => panel.VerticalOffset > 0D)).IsTrue();
                var extent = panel.ExtentHeight;
                items.Clear();
                panel.UpdateLayout();
                await Assert.That(await TestWindow.WaitUntil(() => panel.ExtentHeight < extent)).IsTrue();
                await Assert.That(() => panel.BringIndexIntoView(0)).Throws<ArgumentOutOfRangeException>();
                owner.Content = null;
                ownerReleased = await TestWindow.WaitUntil(() => panel.ScrollOwner is null);
            });
        });
        await Assert.That(ownerReleased).IsTrue();
    }

    /// <summary>Checks the forward and backward scroll commands.</summary>
    /// <param name="panel">The panel under test.</param>
    /// <param name="owner">The panel's scroll owner.</param>
    /// <param name="horizontal">Whether the scroll axis is horizontal.</param>
    /// <returns>The completion of the checks.</returns>
    private static async Task VerifyScrollCommands(VirtualizingWrapPanel panel, ScrollViewer owner, bool horizontal)
    {
        Action[] forward = horizontal
            ? [panel.LineRight, panel.MouseWheelRight, panel.MouseWheelDown, panel.PageRight]
            : [panel.LineDown, panel.MouseWheelDown, panel.PageDown];
        Action[] backward = horizontal
            ? [panel.LineLeft, panel.MouseWheelLeft, panel.MouseWheelUp, panel.PageLeft]
            : [panel.LineUp, panel.MouseWheelUp, panel.PageUp];
        for (var index = 0; index < forward.Length; index++)
        {
            panel.SetHorizontalOffset(0D);
            panel.SetVerticalOffset(0D);
            await Assert.That(await TestWindow.WaitUntil(() => owner.HorizontalOffset == 0D && owner.VerticalOffset == 0D)).IsTrue();
            forward[index]();
            await Assert.That(await TestWindow.WaitUntil(() => horizontal ? owner.HorizontalOffset > 0D : owner.VerticalOffset > 0D)).IsTrue();
            backward[index]();
            await Assert.That(await TestWindow.WaitUntil(() => horizontal ? owner.HorizontalOffset == 0D : owner.VerticalOffset == 0D)).IsTrue();
        }
    }
}
