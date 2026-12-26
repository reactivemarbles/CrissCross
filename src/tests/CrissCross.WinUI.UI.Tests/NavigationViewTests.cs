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

    /// <summary>The main destination label.</summary>
    private const string MainLabel = "Main destination";

    /// <summary>The child destination label.</summary>
    private const string ChildLabel = "Child destination";

    /// <summary>The footer destination label.</summary>
    private const string FooterLabel = "Footer destination";

    /// <summary>The added destination label.</summary>
    private const string AddedLabel = "Added destination";

    /// <summary>The initial suggested labels.</summary>
    private static readonly object?[] InitialLabels = [ChildLabel, MainLabel, FooterLabel];

    /// <summary>The suggested labels after replacement.</summary>
    private static readonly object?[] ReplacedLabels = [ChildLabel, MainLabel, AddedLabel, FooterLabel];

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

    /// <summary>Search suggestions include destination labels in both menus and refresh after edits.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AutoSuggestBox_TracksDestinationLabelsAndReplacement()
    {
        object?[] initial = [];
        object?[] replaced = [];
        var detachedCount = 0;
        var removedCount = 0;
        await WinUiThread.Run(async () =>
        {
            var box = new AutoSuggestBox();
            var view = new NavigationView { AutoSuggestBox = box };
            var parent = new NavigationViewItem { Content = "Group" };
            _ = parent.MenuItems.Add(new NavigationViewItem(ChildLabel, typeof(Microsoft.UI.Xaml.Controls.Page)));
            _ = view.MenuItems.Add(parent);
            _ = view.MenuItems.Add(new NavigationViewItem(MainLabel, typeof(Microsoft.UI.Xaml.Controls.Page)));
            _ = view.MenuItems.Add(new NavigationViewItem(" ", typeof(Microsoft.UI.Xaml.Controls.Page)));
            _ = view.MenuItems.Add(new NavigationViewItem { Content = new Microsoft.UI.Xaml.Controls.TextBlock() });
            _ = view.FooterMenuItems.Add(new NavigationViewItem(FooterLabel, typeof(Microsoft.UI.Xaml.Controls.Page)));
            await TestWindow.Show(view, () =>
            {
                initial = new object?[box.OriginalItemsSource.Count];
                box.OriginalItemsSource.CopyTo(initial, 0);
                var replacement = new AutoSuggestBox();
                view.AutoSuggestBox = replacement;
                _ = view.MenuItems.Add(new NavigationViewItem(AddedLabel, typeof(Microsoft.UI.Xaml.Controls.Page)));
                replaced = new object?[replacement.OriginalItemsSource.Count];
                replacement.OriginalItemsSource.CopyTo(replaced, 0);
                detachedCount = box.OriginalItemsSource.Count;
                view.MenuItems.RemoveAt(1);
                removedCount = replacement.OriginalItemsSource.Count;
                view.AutoSuggestBox = null;
            });
        });

        await Assert.That(initial).IsEquivalentTo(InitialLabels);
        await Assert.That(replaced).IsEquivalentTo(ReplacedLabels);
        await Assert.That(detachedCount).IsEqualTo(initial.Length);
        await Assert.That(removedCount).IsEqualTo(initial.Length);
    }

    /// <summary>The compact search button copies its icon and opens the pane when invoked.</summary>
    /// <param name="iconKind">The kind of source icon.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    public async Task AutoSuggestBox_CompactButtonCopiesIconsAndOpensPane(int iconKind)
    {
        const double fontSize = 22D;
        const string glyph = "S";
        const int symbolIconKind = 2;
        var copied = false;
        var paneOpened = false;
        await WinUiThread.Run(async () =>
        {
            Microsoft.UI.Xaml.Controls.IconElement? source = iconKind switch
            {
                0 => new SymbolIcon(SymbolRegular.Home24, fontSize, true),
                1 => new Microsoft.UI.Xaml.Controls.FontIcon { Glyph = glyph, FontSize = fontSize },
                symbolIconKind => new Microsoft.UI.Xaml.Controls.SymbolIcon(Microsoft.UI.Xaml.Controls.Symbol.Find),
                _ => null,
            };
            var box = new AutoSuggestBox { Icon = source };
            var view = new NavigationView { IsPaneOpen = false, AutoSuggestBox = box };
            await TestWindow.Show(view, async () =>
            {
                var button = TestWindow.Find<Button>(view, "PART_AutoSuggestBoxSymbolButton")
                    ?? throw new InvalidOperationException("The compact search button was not created.");
                copied = !ReferenceEquals(source, button.Icon) && (iconKind switch
                {
                    0 => button.Icon is SymbolIcon { Symbol: SymbolRegular.Home24, FontSize: fontSize, Filled: true },
                    1 => button.Icon is Microsoft.UI.Xaml.Controls.FontIcon { Glyph: glyph, FontSize: fontSize },
                    symbolIconKind => button.Icon is Microsoft.UI.Xaml.Controls.SymbolIcon { Symbol: Microsoft.UI.Xaml.Controls.Symbol.Find },
                    _ => button.Icon is SymbolIcon { Symbol: SymbolRegular.Search24 },
                });
                var peer = new Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(button);
                ((Microsoft.UI.Xaml.Automation.Provider.IInvokeProvider)peer.GetPattern(Microsoft.UI.Xaml.Automation.Peers.PatternInterface.Invoke)).Invoke();
                paneOpened = await TestWindow.WaitUntil(() => view.IsPaneOpen);
            });
        });

        await Assert.That(copied).IsTrue();
        await Assert.That(paneOpened).IsTrue();
    }

    /// <summary>Choosing a closed list destination searches descendants before the footer.</summary>
    /// <param name="footer">Whether the destination is in the footer.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task AutoSuggestBox_ClosedListSelectionNavigatesToDestination(bool footer)
    {
        const string destinationLabel = "Search destination";
        var selected = false;
        var ignoredWhileOpen = false;
        await WinUiThread.Run(async () =>
        {
            var box = new AutoSuggestBox();
            using NavigationView view = new() { IsPaneOpen = true, AutoSuggestBox = box };
            view.SetPageService(new PageService(new TestPageProvider(new Microsoft.UI.Xaml.Controls.Page())));
            var destination = new NavigationViewItem(destinationLabel, typeof(Microsoft.UI.Xaml.Controls.Page));
            var group = new NavigationViewItem { Content = "Group" };
            _ = group.MenuItems.Add(destination);
            if (footer)
            {
                _ = view.MenuItems.Add(new NavigationViewItem { Content = "Other group" });
                _ = view.FooterMenuItems.Add(group);
            }
            else
            {
                _ = view.MenuItems.Add(group);
            }

            await TestWindow.Show(view, async () =>
            {
                box.ItemsSource = new object[] { new object(), destinationLabel };
                box.IsSuggestionListOpen = true;
                var list = await WaitForSearchSuggestions(box);

                list.SelectedIndex = 1;
                ignoredWhileOpen = view.SelectedItem is null;
                box.IsSuggestionListOpen = false;
                list.SelectedIndex = 0;
                list.SelectedIndex = 1;
                selected = await TestWindow.WaitUntil(() => destination.IsActive);
            });
        });

        await Assert.That(ignoredWhileOpen).IsTrue();
        await Assert.That(selected).IsTrue();
    }

    /// <summary>A search box receives title bar spacing only when it has no custom margin.</summary>
    /// <param name="customMargin">Whether the search box supplies its own margin.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task AutoSuggestBox_PreservesCustomTitleBarSpacing(bool customMargin)
    {
        const double customSpacing = 3D;
        const double titleBarSpacing = 8D;
        const double titleBarBottomSpacing = 16D;
        var applied = default(Microsoft.UI.Xaml.Thickness);
        var cleared = default(Microsoft.UI.Xaml.Thickness);
        await WinUiThread.Run(() =>
        {
            var margin = customMargin ? new Microsoft.UI.Xaml.Thickness(customSpacing) : default;
            var box = new AutoSuggestBox { Margin = margin };
            using NavigationView view = new() { TitleBar = new(), AutoSuggestBox = box };
            applied = box.Margin;
            view.TitleBar = null;
            cleared = box.Margin;
            view.AutoSuggestBox = null;
            return Task.CompletedTask;
        });

        await Assert.That(applied).IsEqualTo(customMargin
            ? new Microsoft.UI.Xaml.Thickness(customSpacing)
            : new Microsoft.UI.Xaml.Thickness(titleBarSpacing, titleBarSpacing, titleBarSpacing, titleBarBottomSpacing));
        await Assert.That(cleared).IsEqualTo(customMargin
            ? new Microsoft.UI.Xaml.Thickness(customSpacing)
            : default);
    }

    /// <summary>Page navigation selects the first menu item whose view model type matches the page context.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_PageWithViewModelContext_SelectsFirstMatchingDestination()
    {
        var duplicateActive = true;
        await WinUiThread.Run(async () =>
        {
            using NavigationView view = new();
            var page = new Microsoft.UI.Xaml.Controls.Page();
            var pageItem = new NavigationViewItem(nameof(Microsoft.UI.Xaml.Controls.Page), typeof(Microsoft.UI.Xaml.Controls.Page));
            var group = new NavigationViewItem { Content = "Category" };
            var match = new NavigationViewItem { Content = "Match", TargetViewModelType = typeof(string) };
            var duplicate = new NavigationViewItem { Content = "Duplicate", TargetViewModelType = typeof(string) };
            _ = group.MenuItems.Add(match);
            _ = view.MenuItems.Add(pageItem);
            _ = view.MenuItems.Add(group);
            _ = view.FooterMenuItems.Add(duplicate);
            view.SetPageService(new PageService(new TestPageProvider(page)));

            await TestWindow.Show(view, async () =>
            {
                await Assert.That(view.Navigate(typeof(Microsoft.UI.Xaml.Controls.Page), "context")).IsTrue();
                await Assert.That(await TestWindow.WaitUntil(() => ReferenceEquals(view.SelectedItem, match))).IsTrue();
                await Assert.That(match.IsActive).IsTrue();
                await Assert.That(pageItem.IsActive).IsFalse();
                duplicateActive = duplicate.IsActive;
            });
        });

        await Assert.That(duplicateActive).IsFalse();
    }

    /// <summary>Removing an item releases its tag and page type for a replacement while preserving journal navigation.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MenuItems_ReplaceDestination_ReleasesLookupsAndRetainsHistory()
    {
        const string DestinationTag = "destination";
        var previousItemActive = false;
        await WinUiThread.Run(async () =>
        {
            using NavigationView view = new();
            var first = new NavigationViewItem("First", DestinationTag, typeof(Microsoft.UI.Xaml.Controls.Page));
            var other = new NavigationViewItem("Other", typeof(Microsoft.UI.Xaml.Controls.Grid));
            var replacement = new NavigationViewItem("Replacement", DestinationTag, typeof(Microsoft.UI.Xaml.Controls.Page));
            _ = view.MenuItems.Add(first);
            _ = view.MenuItems.Add(other);
            view.SetPageService(new PageService(new TestPageProvider(new Microsoft.UI.Xaml.Controls.Page())));

            await TestWindow.Show(view, async () =>
            {
                await Assert.That(view.Navigate(DestinationTag)).IsTrue();
                await Assert.That(view.Navigate(typeof(Microsoft.UI.Xaml.Controls.Grid))).IsTrue();
                view.MenuItems.Remove(first);
                await Assert.That(view.Navigate(DestinationTag)).IsFalse();
                _ = view.MenuItems.Add(replacement);
                await Assert.That(view.Navigate(typeof(Microsoft.UI.Xaml.Controls.Page))).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(replacement);
                await Assert.That(view.GoBack()).IsTrue();
                await Assert.That(view.GoBack()).IsTrue();
                previousItemActive = first.IsActive;
            });
        });

        await Assert.That(previousItemActive).IsTrue();
    }

    /// <summary>An invoked item opens its page when it has no view model destination.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ItemClick_WithPageDestination_OpensPage()
    {
        var active = false;
        await WinUiThread.Run(async () =>
        {
            using NavigationView view = new();
            var item = new NavigationViewItem(nameof(Microsoft.UI.Xaml.Controls.Page), typeof(Microsoft.UI.Xaml.Controls.Page));
            _ = view.MenuItems.Add(item);
            view.SetPageService(new PageService(new TestPageProvider(new Microsoft.UI.Xaml.Controls.Page())));
            view.OnNavigationViewItemClick(item);
            await Assert.That(view.SelectedItem).IsEqualTo(item);
            active = item.IsActive;
        });

        await Assert.That(active).IsTrue();
    }

    /// <summary>Waits for the native suggestion list to be realized inside the popup.</summary>
    /// <param name="box">The search box that owns the popup.</param>
    /// <returns>The search suggestion list.</returns>
    /// <exception cref="InvalidOperationException">The popup did not realize a list with suggestions.</exception>
    private static async Task<Microsoft.UI.Xaml.Controls.ListView> WaitForSearchSuggestions(AutoSuggestBox box)
    {
        Microsoft.UI.Xaml.Controls.ListView? list = null;
        var ready = await TestWindow.WaitUntil(() =>
        {
            foreach (var popup in Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(box.XamlRoot))
            {
                if (popup.Child is not { } root)
                {
                    continue;
                }

                list = TestWindow.Find<Microsoft.UI.Xaml.Controls.ListView>(root, "PART_SuggestionsList");
                if (list?.Items.Count > 0)
                {
                    return true;
                }
            }

            return false;
        });
        return ready && list is not null ? list : throw new InvalidOperationException("The search suggestion list was not created.");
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
