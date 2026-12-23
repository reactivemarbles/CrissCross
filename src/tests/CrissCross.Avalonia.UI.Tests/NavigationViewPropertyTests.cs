// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using CsCheck;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the navigation view shows its menu, follows clicks and keeps its history.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationViewPropertyTests
{
    /// <summary>The number of menu items used by the history test.</summary>
    private const int MenuSize = 4;

    /// <summary>The number that stands for going back.</summary>
    private const int BackMove = -2;

    /// <summary>The most moves in one history.</summary>
    private const int MostMoves = 30;

    /// <summary>The name of the back button.</summary>
    private const string BackButton = "PART_BackButton";

    /// <summary>Checks any mix of navigating, going back and going forward matches a browser-style history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task History_BehavesLikeABrowser() =>
        await Assert.That(static () => Gen.Int[BackMove, MenuSize - 1].Array[0, MostMoves].Sample(
            static moves =>
            {
                Type[] pages = [typeof(TextBlock), typeof(Border), typeof(Canvas), typeof(Panel)];
                var view = new NavigationView();
                foreach (var page in pages)
                {
                    _ = view.MenuItems.Add(new NavigationViewItem(page.Name, page, () => Activator.CreateInstance(page)));
                }

                List<int> history = [];
                var position = -1;
                return Array.TrueForAll(moves, move =>
                {
                    var moved = move switch
                    {
                        BackMove => view.GoBack(),
                        -1 => view.GoForward(),
                        _ => view.Navigate(pages[move]),
                    };
                    var expected = Move(history, ref position, move);
                    return moved == expected
                        && view.CanGoBack == position > 0
                        && view.IsBackEnabled == view.CanGoBack
                        && view.CanGoForward == position < history.Count - 1
                        && view.Content?.GetType() == (position < 0 ? null : pages[history[position]])
                        && ReferenceEquals(view.SelectedItem, position < 0 ? null : view.MenuItems[history[position]])
                        && CountActive(view) == Math.Min(history.Count, 1);
                });
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks menu items are shown, and clicking one opens its page and marks it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClickedItem_OpensItsPage()
    {
        var home = CreateItem("Home");
        var settings = CreateItem("Settings");
        var view = new NavigationView();
        _ = view.MenuItems.Add(home);
        _ = view.FooterMenuItems.Add(settings);
        List<string> events = [];
        view.ItemInvoked += (_, _) => events.Add("invoked");
        view.SelectionChanged += (_, _) => events.Add("selected");
        view.Navigated += (_, _) => events.Add("navigated");
        using var host = new ControlHost(view);
        await Assert.That(host.Find<Button>(BackButton).IsVisible).IsFalse();

        host.Click(home);
        await Assert.That(events.SequenceEqual(["invoked", "navigated", "selected"])).IsTrue();
        await Assert.That(home.IsActive).IsTrue();
        await Assert.That(host.Find<global::Avalonia.Controls.Presenters.ContentPresenter>("PART_NavigationViewContentPresenter").Content).IsSameReferenceAs(view.Content);

        host.Click(settings);
        await Assert.That(view.SelectedItem).IsSameReferenceAs(settings);
        await Assert.That(home.IsActive).IsFalse();

        Dispatcher.UIThread.RunJobs();
        host.Click(host.Find<Button>(BackButton));
        await Assert.That(view.SelectedItem).IsSameReferenceAs(home);

        view.ClearJournal();
        await Assert.That(view.IsBackEnabled).IsFalse();
    }

    /// <summary>Checks clicking an item with children opens and closes them, and a child added later can be used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParentItem_ShowsItsChildren()
    {
        var parent = new NavigationViewItem { Content = "Reports" };
        var child = CreateItem("Monthly");
        var view = new NavigationView();
        _ = view.MenuItems.Add(parent);
        _ = parent.MenuItems.Add(child);
        using var host = new ControlHost(view);

        host.Click(parent);
        Dispatcher.UIThread.RunJobs();
        await Assert.That(parent.IsExpanded).IsTrue();
        await Assert.That(view.Content).IsNull();

        host.Click(child);
        await Assert.That(view.SelectedItem).IsSameReferenceAs(child);
        await Assert.That(child.NavigationViewItemParent).IsSameReferenceAs(parent);

        parent.RaiseEvent(new(Button.ClickEvent));
        await Assert.That(parent.IsExpanded).IsFalse();

        view.IsPaneOpen = false;
        await Assert.That(view.NavigateWithHierarchy(typeof(TextBlock))).IsFalse();
    }

    /// <summary>Checks the toggle button switches between the open and the compact pane.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToggleButton_ChangesThePaneWidth()
    {
        List<string> events = [];
        var view = new NavigationView();
        view.PaneClosed += (_, _) => events.Add("closed");
        view.PaneOpened += (_, _) => events.Add("opened");
        using var host = new ControlHost(view);
        var pane = host.Find<global::Avalonia.Controls.Border>("PaneBorder");
        var toggle = host.Find<Button>("PART_ToggleButton");
        await Assert.That(pane.Bounds.Width).IsEqualTo(view.OpenPaneLength);

        host.Click(toggle);
        Dispatcher.UIThread.RunJobs();
        await Assert.That(pane.Bounds.Width).IsEqualTo(view.CompactPaneLength);

        toggle.RaiseEvent(new(Button.ClickEvent));
        await Assert.That(events.SequenceEqual(["closed", "opened"])).IsTrue();
    }

    /// <summary>Checks a handler can stop a navigation, which then leaves everything as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelledNavigation_ChangesNothing()
    {
        var item = CreateItem("Home");
        item.TargetPageTag = "home";
        var view = new NavigationView();
        _ = view.MenuItems.Add(item);
        view.Navigating += static (_, e) => e.Cancel = true;

        await Assert.That(view.Navigate("home")).IsFalse();
        await Assert.That(view.Navigate("missing")).IsFalse();
        await Assert.That(view.Content).IsNull();
        await Assert.That(view.SelectedItem).IsNull();
        await Assert.That(view.GoBack()).IsFalse();
        await Assert.That(view.GoForward()).IsFalse();
    }

    /// <summary>Checks menu sources fill the menu, whether they hold several items, one item or none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuSources_FillTheMenu()
    {
        var first = CreateItem("First");
        var second = CreateItem("Second");
        var view = new NavigationView { MenuItemsSource = new[] { first, second }, FooterMenuItemsSource = "About" };
        var parent = new NavigationViewItem { MenuItemsSource = new object[] { new NavigationViewItemSeparator(), CreateItem("Child") } };

        await Assert.That(view.MenuItems.Count).IsEqualTo("12".Length);
        await Assert.That(view.FooterMenuItems[0]).IsEqualTo("About");
        await Assert.That(parent.HasMenuItems).IsTrue();

        view.MenuItemsSource = null;
        await Assert.That(view.MenuItems.Count).IsEqualTo(0);
    }

    /// <summary>Checks pages come from the service provider, then the page service, and a page nobody can create is an error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pages_ComeFromTheConfiguredService()
    {
        var context = new object();
        var view = new NavigationView();
        await Assert.That(() => view.Navigate(typeof(Border))).Throws<InvalidOperationException>();
        await Assert.That(view.ReplaceContent((Type?)null)).IsFalse();
        await Assert.That(view.ReplaceContent(typeof(Border))).IsFalse();

        view.SetPageService(new PageSource());
        await Assert.That(view.Navigate(typeof(TextBlock), context)).IsTrue();
        await Assert.That(((Control)view.Content!).DataContext).IsSameReferenceAs(context);
        await Assert.That(view.SelectedItem).IsNull();
        await Assert.That(view.ReplaceContent(typeof(Canvas))).IsTrue();
        await Assert.That(view.Content).IsTypeOf<Canvas>();
        await Assert.That(() => view.Navigate(typeof(string))).Throws<InvalidOperationException>();

        view.SetServiceProvider(new PageSource());
        await Assert.That(view.ReplaceContent(typeof(Panel))).IsTrue();
        await Assert.That(view.Navigate(typeof(Panel))).IsTrue();
        await Assert.That(() => view.Navigate(typeof(int))).Throws<InvalidOperationException>();

        var replacement = new TextBlock();
        await Assert.That(view.ReplaceContent(replacement)).IsTrue();
        await Assert.That(view.Content).IsSameReferenceAs(replacement);
    }

    /// <summary>Checks a page is created once when caching is on, until the history is cleared, and every time when it is off.</summary>
    /// <param name="mode">The cache mode.</param>
    /// <param name="created">How many pages three visits should create, with the history cleared before the last.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(NavigationCacheMode.Disabled, 3)]
    [Arguments(NavigationCacheMode.Enabled, 2)]
    public async Task CachedPage_IsCreatedOnce(NavigationCacheMode mode, int created)
    {
        var count = 0;
        var view = new NavigationView();
        var cached = new NavigationViewItem("Cached", typeof(Border), () =>
        {
            count++;
            return new Border();
        }) { NavigationCacheMode = mode };
        _ = view.MenuItems.Add(cached);
        _ = view.MenuItems.Add(new NavigationViewItem("Other", typeof(TextBlock), static () => new TextBlock()));
        _ = view.MenuItems.Add(new NavigationViewItem("Broken", typeof(Canvas), static () => null));

        _ = view.Navigate(typeof(Border));
        _ = view.Navigate(typeof(TextBlock));
        _ = view.Navigate(typeof(Border));
        _ = view.Navigate(typeof(TextBlock));
        view.ClearJournal();
        _ = view.Navigate(typeof(Border));

        await Assert.That(count).IsEqualTo(created);
        await Assert.That(() => view.Navigate(typeof(Canvas))).Throws<ArgumentNullException>();
    }

    /// <summary>Applies a move to a plain list of visited pages.</summary>
    /// <param name="history">The visited pages.</param>
    /// <param name="position">The position of the page that is shown.</param>
    /// <param name="move">A page number, -1 to go forward or -2 to go back.</param>
    /// <returns>Whether the move changes the page.</returns>
    private static bool Move(List<int> history, ref int position, int move)
    {
        if (move < 0)
        {
            var next = position + (move == -1 ? 1 : -1);
            if (next < 0 || next >= history.Count)
            {
                return false;
            }

            position = next;
            return true;
        }

        if (position >= 0 && history[position] == move)
        {
            return false;
        }

        history.RemoveRange(position + 1, history.Count - position - 1);
        history.Add(move);
        position++;
        return true;
    }

    /// <summary>Counts the menu items marked as active.</summary>
    /// <param name="view">The navigation view.</param>
    /// <returns>The number of active items.</returns>
    private static int CountActive(NavigationView view)
    {
        var count = 0;
        foreach (var item in view.MenuItems)
        {
            count += item is NavigationViewItem { IsActive: true } ? 1 : 0;
        }

        return count;
    }

    /// <summary>Creates an item with a page of its own.</summary>
    /// <param name="name">The item's text.</param>
    /// <returns>The item.</returns>
    private static NavigationViewItem CreateItem(string name) => new(name, typeof(TextBlock), () => new TextBlock { Text = name });

    /// <summary>Creates any control, and nothing for other types.</summary>
    private sealed class PageSource : IPageService, IServiceProvider
    {
        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetService(typeof(T)) as T;

        /// <inheritdoc/>
        public Control? GetPage(Type pageType) => GetService(pageType) as Control;

        /// <inheritdoc/>
        public object? GetService(Type serviceType) => serviceType.IsAssignableTo(typeof(Control)) ? Activator.CreateInstance(serviceType) : null;
    }
}
