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
}
