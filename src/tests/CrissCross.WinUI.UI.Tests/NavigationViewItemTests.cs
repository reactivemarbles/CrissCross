// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how menu items activate their parents and release navigation links.</summary>
public sealed class NavigationViewItemTests
{
    /// <summary>The configured identifier used in these control tests.</summary>
    private const string ChildHeader = "Child";

    /// <summary>The configured identifier used in these control tests.</summary>
    private const string ParentHeader = "Parent";

    /// <summary>A symbol and supplied child collection are retained by the convenience constructor.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructor_WithSymbolAndChildren_InitializesMenu()
    {
        var initialized = false;
        await WinUiThread.Run(() =>
        {
            using var child = new NavigationViewItem { Content = ChildHeader };
            using var item = new NavigationViewItem(ParentHeader, SymbolRegular.Home24, typeof(Microsoft.UI.Xaml.Controls.Page), new[] { child });
            initialized = item.Content is ParentHeader
                && item.Icon is SymbolIcon { Symbol: SymbolRegular.Home24 }
                && item.TargetPageType == typeof(Microsoft.UI.Xaml.Controls.Page)
                && item.HasMenuItems
                && ReferenceEquals(child.NavigationViewItemParent, item);
            return Task.CompletedTask;
        });

        await Assert.That(initialized).IsTrue();
    }

    /// <summary>A compact pane activates parent items while a full pane expands their child menu.</summary>
    /// <param name="open">Whether the pane is open.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Activate_UpdatesTheParentAndFluentIcon(bool open)
    {
        var activeAfterNullView = true;
        await WinUiThread.Run(async () =>
        {
            var icon = new SymbolIcon();
            using var parent = new NavigationViewItem { Content = ParentHeader };
            using var child = new NavigationViewItem { Content = ChildHeader, Icon = icon };
            _ = parent.MenuItems.Add(child);
            var view = new NavigationView { IsPaneOpen = open, PaneDisplayMode = NavigationViewPaneDisplayMode.LeftFluent };
            _ = view.MenuItems.Add(parent);
            await TestWindow.Show(view, async () =>
            {
                child.Activate(view);
                await Assert.That(child.IsActive).IsTrue();
                await Assert.That(parent.IsActive).IsEqualTo(!open);
                await Assert.That(parent.IsExpanded).IsEqualTo(open);
                await Assert.That(icon.Filled).IsTrue();
                child.Deactivate(view);
                await Assert.That(child.IsActive).IsFalse();
                await Assert.That(parent.IsActive).IsFalse();
                await Assert.That(icon.Filled).IsFalse();
                child.Activate(null!);
                child.Deactivate(null!);
                activeAfterNullView = child.IsActive;
            });
        });

        await Assert.That(activeAfterNullView).IsFalse();
    }

    /// <summary>Replacing a child source updates parent links and clearing it removes the child-menu flag.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MenuItemsSource_UpdatesChildrenAndDisposeReleasesParentLinks()
    {
        var hasParentAfterDispose = true;
        var hasViewAfterDispose = true;
        await WinUiThread.Run(async () =>
        {
            using var parent = new NavigationViewItem { Content = ParentHeader };
            var child = new NavigationViewItem { Content = ChildHeader };
            using (child)
            {
                parent.MenuItemsSource = new[] { child };
                await Assert.That(parent.HasMenuItems).IsTrue();
                await Assert.That(child.NavigationViewItemParent).IsEqualTo(parent);
                var view = new NavigationView();
                _ = view.MenuItems.Add(parent);
                await TestWindow.Show(view, async () =>
                {
                    await Assert.That(NavigationView.GetNavigationParent(child)).IsEqualTo(view);
                    parent.MenuItemsSource = null;
                    await Assert.That(parent.HasMenuItems).IsFalse();
                    await Assert.That(parent.MenuItems.Count).IsEqualTo(0);
                });
            }

            hasParentAfterDispose = child.NavigationViewItemParent is not null;
            hasViewAfterDispose = child.ParentView is not null;
        });

        await Assert.That(hasParentAfterDispose).IsFalse();
        await Assert.That(hasViewAfterDispose).IsFalse();
    }
}
