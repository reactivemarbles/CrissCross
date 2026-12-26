// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Page = Microsoft.UI.Xaml.Controls.Page;
using UserControl = Microsoft.UI.Xaml.Controls.UserControl;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks navigation through a service and a live navigation tree.</summary>
public sealed class NavigationServiceTests
{
    /// <summary>Navigation before loading supplies the template with the pending page and applies its header.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_BeforeLoading_RetainsThePageAndAttachedHeader()
    {
        var selectedDestination = false;
        await WinUiThread.Run(async () =>
        {
            var page = new Page();
            NavigationView.SetHeaderContent(page, "Page heading");
            var context = new object();
            var view = new NavigationView();
            await Assert.That(view.ReplaceContent(typeof(Page))).IsFalse();
            var item = new NavigationViewItem("Destination", typeof(Page));
            _ = view.MenuItems.Add(item);
            view.SetPageService(new PageService(new TestPageProvider(page)));
            await Assert.That(view.ReplaceContent((Type?)null)).IsFalse();
            await Assert.That(view.Navigate(typeof(Page), context)).IsTrue();
            await Assert.That(item.Content).IsEqualTo("Page heading");
            await Assert.That(page.DataContext).IsEqualTo(context);
            await TestWindow.Show(view, async () =>
            {
                await Assert.That(await TestWindow.WaitUntil(() => page.IsLoaded)).IsTrue();
                selectedDestination = ReferenceEquals(view.SelectedItem, item);
                await Assert.That(view.ReplaceContent(typeof(Page))).IsTrue();
                await Assert.That(view.ReplaceContent(new Grid())).IsTrue();
            });
        });
        await Assert.That(selectedDestination).IsTrue();
    }

    /// <summary>Journal moves restore the selected destination and discard abandoned forward entries.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigation_RestoresSelectionAndBranchesTheJournal()
    {
        const string firstTag = "first";
        const int expectedBackRequests = 2;
        var backRequests = 0;
        var backRequestsBeforeClear = 0;
        await WinUiThread.Run(async () =>
        {
            var page = new Page();
            var service = new NavigationService(new TestPageProvider(page));
            var view = new NavigationView();
            var first = new NavigationViewItem("First", firstTag, typeof(Page));
            var second = new NavigationViewItem("Second", "second", typeof(UserControl));
            var third = new NavigationViewItem("Third", "third", typeof(Grid));
            _ = view.MenuItems.Add(first);
            _ = view.MenuItems.Add(second);
            _ = view.FooterMenuItems.Add(third);
            service.SetNavigationControl(view);
            view.BackRequested += (_, _) => backRequests++;
            await TestWindow.Show(view, async () =>
            {
                await Assert.That(service.GetNavigationControl()).IsEqualTo(view);
                await Assert.That(service.GoBack()).IsFalse();
                await Assert.That(service.GoForward()).IsFalse();
                await Assert.That(service.Navigate(firstTag)).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(first);
                await Assert.That(first.IsActive).IsTrue();
                await Assert.That(service.Navigate(firstTag)).IsFalse();
                await Assert.That(service.Navigate(typeof(UserControl))).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(second);
                await Assert.That(first.IsActive).IsFalse();
                await Assert.That(view.CanGoBack).IsTrue();
                await Assert.That(service.GoBack()).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(first);
                await Assert.That(view.CanGoForward).IsTrue();
                await Assert.That(service.GoForward()).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(second);
                await Assert.That(service.GoBack()).IsTrue();
                await Assert.That(service.Navigate("third", new())).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(third);
                await Assert.That(view.CanGoForward).IsFalse();
                backRequestsBeforeClear = backRequests;
                view.ClearJournal();
                await Assert.That(view.IsBackEnabled).IsFalse();
                await Assert.That(view.CanGoBack).IsFalse();
                await Assert.That(view.CanGoForward).IsFalse();
                await Assert.That(third.IsActive).IsTrue();
            });
        });
        await Assert.That(backRequestsBeforeClear).IsEqualTo(expectedBackRequests);
    }

    /// <summary>Hierarchy navigation preserves its root selection and restores the path on return.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NavigateWithHierarchy_RestoresTheActivePath()
    {
        var rootIsActive = false;
        await WinUiThread.Run(async () =>
        {
            var service = new NavigationService(new TestPageProvider(new Page()));
            var view = new NavigationView();
            var root = new NavigationViewItem("Root", typeof(Page));
            var child = new NavigationViewItem("Child", typeof(UserControl));
            var other = new NavigationViewItem("Other", typeof(Grid));
            _ = root.MenuItems.Add(child);
            _ = view.MenuItems.Add(root);
            _ = view.MenuItems.Add(other);
            service.SetNavigationControl(view);
            await TestWindow.Show(view, async () =>
            {
                await Assert.That(service.Navigate(typeof(Page), new())).IsTrue();
                await Assert.That(service.NavigateWithHierarchy(typeof(UserControl), new())).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(root);
                await Assert.That(root.IsActive).IsTrue();
                await Assert.That(child.IsActive).IsTrue();
                await Assert.That(service.Navigate(typeof(Grid))).IsTrue();
                await Assert.That(child.IsActive).IsFalse();
                await Assert.That(service.GoBack()).IsTrue();
                await Assert.That(view.SelectedItem).IsEqualTo(root);
                await Assert.That(child.IsActive).IsTrue();
                await Assert.That(other.IsActive).IsFalse();
                await Assert.That(service.NavigateWithHierarchy(typeof(Page))).IsTrue();
                await Assert.That(child.IsActive).IsFalse();
                rootIsActive = root.IsActive;
            });
        });
        await Assert.That(rootIsActive).IsTrue();
    }

    /// <summary>Cancelled or unresolved destinations leave the active page and history intact.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_WhenCancelledOrUnresolved_PreservesTheCurrentDestination()
    {
        var navigated = 0;
        var navigatedBeforeUnresolved = 0;
        await WinUiThread.Run(async () =>
        {
            var page = new Page();
            var view = new NavigationView();
            var first = new NavigationViewItem("First", typeof(Page));
            var second = new NavigationViewItem("Second", typeof(UserControl));
            _ = view.MenuItems.Add(first);
            _ = view.MenuItems.Add(second);
            view.SetServiceProvider(new TestPageProvider(page));
            var cancel = false;
            view.Navigating += (_, args) => args.Cancel = cancel;
            view.Navigated += (_, _) => navigated++;
            await TestWindow.Show(view, async () =>
            {
                await Assert.That(view.Navigate(typeof(Page))).IsTrue();
                cancel = true;
                await Assert.That(view.Navigate(typeof(UserControl))).IsFalse();
                await Assert.That(view.Navigate("missing")).IsFalse();
                await Assert.That(view.SelectedItem).IsEqualTo(first);
                await Assert.That(first.IsActive).IsTrue();
                await Assert.That(second.IsActive).IsFalse();
                await Assert.That(view.CanGoBack).IsFalse();
                navigatedBeforeUnresolved = navigated;
                cancel = false;
                view.SetServiceProvider(new TestPageProvider(null));
                await Assert.That(() => view.Navigate(typeof(UserControl))).Throws<InvalidOperationException>();
                await Assert.That(view.SelectedItem).IsEqualTo(first);
                await Assert.That(view.CanGoBack).IsFalse();
            });
        });
        await Assert.That(navigatedBeforeUnresolved).IsEqualTo(1);
    }

    /// <summary>A page service installed after a provider supplies subsequent navigation and replacement content.</summary>
    /// <param name="attachFirst">Whether the control is attached before the page service.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task SetPageService_ReplacesThePreviouslyAttachedProvider(bool attachFirst)
    {
        object? originalDataContext = new();
        await WinUiThread.Run(async () =>
        {
            var original = new Page();
            var replacement = new Page();
            var service = new NavigationService(new TestPageProvider(original));
            var view = new NavigationView();
            if (attachFirst)
            {
                service.SetNavigationControl(view);
            }

            service.SetPageService(new PageService(new TestPageProvider(replacement)));
            if (!attachFirst)
            {
                service.SetNavigationControl(view);
            }

            await TestWindow.Show(view, async () =>
            {
                var context = new object();
                await Assert.That(service.Navigate(typeof(Page), context)).IsTrue();
                await Assert.That(replacement.DataContext).IsEqualTo(context);
                originalDataContext = original.DataContext;
                await Assert.That(view.ReplaceContent((Type?)null)).IsFalse();
                await Assert.That(view.ReplaceContent(typeof(Page))).IsTrue();
                var embedded = new Grid();
                await Assert.That(view.ReplaceContent(embedded, context)).IsTrue();
                await Assert.That(embedded.DataContext).IsEqualTo(context);
                await Assert.That(view.ReplaceContent(new Grid())).IsTrue();
            });
        });
        await Assert.That(originalDataContext).IsNull();
    }

    /// <summary>Every operation needing a navigation control diagnoses its absence.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigation_WithoutAnAttachedControl_Throws()
    {
        var service = new NavigationService(new TestPageProvider(null));
        await Assert.That(service.GetNavigationControl).Throws<ArgumentNullException>();
        await Assert.That(() => service.Navigate(typeof(Page))).Throws<ArgumentNullException>();
        await Assert.That(() => service.Navigate(typeof(Page), new())).Throws<ArgumentNullException>();
        await Assert.That(() => service.Navigate("page")).Throws<ArgumentNullException>();
        await Assert.That(() => service.Navigate("page", new())).Throws<ArgumentNullException>();
        await Assert.That(service.GoBack).Throws<ArgumentNullException>();
        await Assert.That(service.GoForward).Throws<ArgumentNullException>();
        await Assert.That(() => service.NavigateWithHierarchy(typeof(Page))).Throws<ArgumentNullException>();
        await Assert.That(() => service.NavigateWithHierarchy(typeof(Page), new())).Throws<ArgumentNullException>();
        await Assert.That(() => service.SetPageService(null!)).Throws<ArgumentNullException>();
    }
}
