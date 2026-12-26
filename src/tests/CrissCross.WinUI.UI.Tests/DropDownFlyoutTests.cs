// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using DropDownButton = CrissCross.Reactive.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using DropDownButton = CrissCross.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks native flyout lifetime and the presentation of drop-down content.</summary>
public sealed class DropDownFlyoutTests
{
    /// <summary>The owner width is the minimum content presenter width and native dismissal updates the button.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ContentFlyout_TracksOpeningAndNativeDismissal()
    {
        const double OwnerWidth = 320D;
        var completed = false;
        await WinUiThread.Run(async () =>
        {
            var content = new Microsoft.UI.Xaml.Controls.TextBlock { Text = "Commands" };
            var flyout = new Microsoft.UI.Xaml.Controls.Flyout { Content = content };
            var button = new DropDownButton { Width = OwnerWidth, Flyout = flyout };
            var didOpen = false;
            flyout.Opened += (_, _) => didOpen = true;
            await TestWindow.Show(button, async () =>
            {
                try
                {
                    button.IsDropDownOpen = true;
                    var opened = await TestWindow.WaitUntil(() => didOpen);
                    await Assert.That(opened).IsTrue();
                    var widthMatches = false;
                    foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(button.XamlRoot))
                    {
                        if (popup.Child is ContentControl presenter && ReferenceEquals(presenter.Content, content))
                        {
                            widthMatches = presenter.MinWidth >= button.ActualWidth;
                        }
                    }

                    await Assert.That(widthMatches).IsTrue();
                    flyout.Hide();
                    completed = await TestWindow.WaitUntil(() => !button.IsDropDownOpen && !flyout.IsOpen);
                }
                finally
                {
                    flyout.Hide();
                }
            });
        });

        await Assert.That(completed).IsTrue();
    }

    /// <summary>Replacing the attached flyout disconnects old events and supports a native menu presenter.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Attach_ReplacesHandlersAndOpensMenuItems()
    {
        const double OwnerWidth = 300D;
        var openedCount = 0;
        var closedCount = 0;
        var completed = false;
        await WinUiThread.Run(async () =>
        {
            var owner = new Microsoft.UI.Xaml.Controls.Button { Width = OwnerWidth };
            var old = new Microsoft.UI.Xaml.Controls.Flyout { Content = new Microsoft.UI.Xaml.Controls.TextBlock { Text = "Old" } };
            var menu = new MenuFlyout();
            var item = new MenuFlyoutItem { Text = "Save" };
            menu.Items.Add(item);
            var helper = new DropDownFlyout(owner, (_, _) => openedCount++, (_, _) => closedCount++);
            helper.Attach(old);
            helper.Attach(menu);
            await TestWindow.Show(owner, async () =>
            {
                try
                {
                    old.ShowAt(owner);
                    _ = await TestWindow.WaitUntil(() => old.IsOpen);
                    old.Hide();
                    _ = await TestWindow.WaitUntil(() => !old.IsOpen);
                    await Assert.That(openedCount).IsEqualTo(0);
                    await Assert.That(closedCount).IsEqualTo(0);
                    helper.SetIsOpen(true);
                    var opened = await TestWindow.WaitUntil(() => openedCount == 1);
                    await Assert.That(opened).IsTrue();
                    helper.SetIsOpen(true);
                    var widthMatches = false;
                    foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(owner.XamlRoot))
                    {
                        if (popup.Child is ItemsControl presenter && presenter.Items.Contains(item))
                        {
                            widthMatches = presenter.MinWidth >= owner.ActualWidth;
                        }
                    }

                    await Assert.That(widthMatches).IsTrue();
                    helper.SetIsOpen(false);
                    completed = await TestWindow.WaitUntil(() => closedCount == 1 && !menu.IsOpen);
                    helper.SetIsOpen(false);
                    helper.Attach(null);
                    helper.SetIsOpen(true);
                }
                finally
                {
                    helper.Attach(null);
                    old.Hide();
                    menu.Hide();
                }
            });
        });

        await Assert.That(completed).IsTrue();
        await Assert.That(openedCount).IsEqualTo(1);
        await Assert.That(closedCount).IsEqualTo(1);
    }

    /// <summary>An owner without a XAML root cannot open a native flyout and missing flyouts are harmless.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetIsOpen_RequiresAnAttachedFlyoutAndLoadedOwner()
    {
        var remainsClosed = await WinUiThread.Run(static () =>
        {
            var owner = new Microsoft.UI.Xaml.Controls.Button();
            var flyout = new Microsoft.UI.Xaml.Controls.Flyout();
            var helper = new DropDownFlyout(owner, static (_, _) => { }, static (_, _) => { });
            helper.SetIsOpen(true);
            helper.Attach(flyout);
            helper.SetIsOpen(false);
            helper.SetIsOpen(true);
            helper.Attach(new());
            helper.SetIsOpen(false);
            return !flyout.IsOpen;
        });

        await Assert.That(remainsClosed).IsTrue();
    }
}
