// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the pane and the templates of <see cref="NavigationView"/>.</summary>
public sealed class NavigationViewTests
{
    /// <summary>The width of the open pane.</summary>
    private const double OpenLength = 320D;

    /// <summary>The width of the compact pane.</summary>
    private const double CompactLength = 40D;

    /// <summary>Only the side modes with a compact form use the compact width.</summary>
    /// <param name="mode">The display mode.</param>
    /// <param name="isPaneOpen">Whether the pane is open.</param>
    /// <param name="expected">The expected width.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(NavigationViewPaneDisplayMode.Left, true, OpenLength)]
    [Arguments(NavigationViewPaneDisplayMode.Left, false, CompactLength)]
    [Arguments(NavigationViewPaneDisplayMode.LeftMinimal, true, OpenLength)]
    [Arguments(NavigationViewPaneDisplayMode.LeftMinimal, false, CompactLength)]
    [Arguments(NavigationViewPaneDisplayMode.LeftFluent, true, OpenLength)]
    [Arguments(NavigationViewPaneDisplayMode.LeftFluent, false, OpenLength)]
    [Arguments(NavigationViewPaneDisplayMode.Top, true, double.NaN)]
    [Arguments(NavigationViewPaneDisplayMode.Bottom, false, double.NaN)]
    public async Task GetPaneWidth_FollowsTheModeAndTheState(NavigationViewPaneDisplayMode mode, bool isPaneOpen, double expected) =>
        await Assert.That(NavigationView.GetPaneWidth(mode, isPaneOpen, OpenLength, CompactLength)).IsEqualTo(expected);

    /// <summary>Every display mode has a template for the view and one for its items.</summary>
    /// <param name="mode">The display mode.</param>
    /// <param name="template">The key of the view template.</param>
    /// <param name="itemTemplate">The key of the item template.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(NavigationViewPaneDisplayMode.Left, "LeftNavigationViewTemplate", "LeftCompactNavigationViewItemTemplate")]
    [Arguments(NavigationViewPaneDisplayMode.LeftMinimal, "LeftNavigationViewTemplate", "LeftMinimalCompactNavigationViewItemTemplate")]
    [Arguments(NavigationViewPaneDisplayMode.LeftFluent, "LeftNavigationViewTemplate", "LeftFluentNavigationViewItemTemplate")]
    [Arguments(NavigationViewPaneDisplayMode.Top, "TopNavigationViewTemplate", "TopCompactNavigationViewItemTemplate")]
    [Arguments(NavigationViewPaneDisplayMode.Bottom, "BottomNavigationViewTemplate", "BottomCompactNavigationViewItemTemplate")]
    public async Task GetTemplateKeys_NamesTheTemplates(NavigationViewPaneDisplayMode mode, string template, string itemTemplate) =>
        await Assert.That(NavigationView.GetTemplateKeys(mode)).IsEqualTo((template, itemTemplate));

    /// <summary>An unknown display mode has no templates.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetTemplateKeys_WithAnUnknownMode_Throws() =>
        await Assert.That(static () => NavigationView.GetTemplateKeys((NavigationViewPaneDisplayMode)(-1))).Throws<ArgumentOutOfRangeException>();

    /// <summary>The top layout opens the child menu of an item that was expanded before the window appeared.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task IsExpanded_BeforeTheTopLayoutLoads_OpensTheMenu()
    {
        var isOpen = false;
        await WinUiThread.Run(async () =>
        {
            var view = CreateView(NavigationViewPaneDisplayMode.Top, out var parent, out _);
            parent.IsExpanded = true;
            await TestWindow.Show(view, async () => isOpen = await TestWindow.WaitUntil(() => CountPopups(view) == 1));
        });

        await Assert.That(isOpen).IsTrue();
    }

    /// <summary>An open child menu moves to the popup of the top layout and back to the pane.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PaneDisplayMode_WithAnOpenMenu_MovesTheMenu()
    {
        var isInPane = false;
        var isInPopup = false;
        var isBackInPane = false;
        await WinUiThread.Run(async () =>
        {
            var view = CreateView(NavigationViewPaneDisplayMode.Left, out var parent, out var child);
            await TestWindow.Show(view, async () =>
            {
                parent.IsExpanded = true;
                isInPane = await TestWindow.WaitUntil(() => child.ActualWidth > 0D);
                view.PaneDisplayMode = NavigationViewPaneDisplayMode.Top;
                parent.IsExpanded = true;
                isInPopup = await TestWindow.WaitUntil(() => CountPopups(view) == 1);
                view.PaneDisplayMode = NavigationViewPaneDisplayMode.Left;
                parent.IsExpanded = true;
                isBackInPane = await TestWindow.WaitUntil(() => CountPopups(view) == 0 && child.ActualWidth > 0D);
            });
        });

        await Assert.That(isInPane).IsTrue();
        await Assert.That(isInPopup).IsTrue();
        await Assert.That(isBackInPane).IsTrue();
    }

    /// <summary>Creates a view with one item that has a child.</summary>
    /// <param name="mode">The display mode.</param>
    /// <param name="parent">The item.</param>
    /// <param name="child">The child of the item.</param>
    /// <returns>The view.</returns>
    private static NavigationView CreateView(NavigationViewPaneDisplayMode mode, out NavigationViewItem parent, out NavigationViewItem child)
    {
        child = new() { Content = "Child" };
        parent = new() { Content = "Parent" };
        _ = parent.MenuItems.Add(child);
        var view = new NavigationView { PaneDisplayMode = mode, IsPaneOpen = true };
        _ = view.MenuItems.Add(parent);
        return view;
    }

    /// <summary>Counts the open popups in the window of an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The number of popups.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CountPopups(Microsoft.UI.Xaml.FrameworkElement element) =>
        Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(element.XamlRoot).Count;
}
