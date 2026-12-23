// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Highlights matching menu items after navigation through a CrissCross host.</summary>
public partial class NavigationView : IUseHostedNavigation, IDisposable
{
    /// <summary>Prevents multiple calls from disposing the navigation resources twice.</summary>
    private int _disposed;

    /// <summary>Disconnects the view from its search box and breadcrumb bar.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Marks the view disposed and releases managed navigation resources when requested.</summary>
    /// <param name="disposing">True to release managed resources; otherwise, false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        DisconnectSearchBox();
        DisconnectBreadcrumbBar();
    }

    /// <summary>Walks a menu branch starting at the supplied item.</summary>
    /// <param name="item">The root of the branch.</param>
    /// <returns>The root and its navigation descendants in depth-first order.</returns>
    private static IEnumerable<INavigationViewItem> EnumerateWithChildren(INavigationViewItem item)
    {
        yield return item;
        if (item.MenuItems is null)
        {
            yield break;
        }

        foreach (var candidate in item.MenuItems)
        {
            if (candidate is not INavigationViewItem child)
            {
                continue;
            }

            foreach (var d in EnumerateWithChildren(child))
            {
                yield return d;
            }
        }
    }

    /// <summary>Opens the view of an item's view model in a navigation host and selects the item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>True if the host received the request; false if the item has no view model or no host can show it.</returns>
    private bool TryNavigateToViewModel(NavigationViewItem item)
    {
        if (item.TargetViewModelType is not { } viewModelType)
        {
            return false;
        }

        try
        {
            if (AppLocator.Current.GetService(viewModelType) is not IRxObject)
            {
                return false;
            }

            RuntimeTypeNavigation.NavigateTo(this, viewModelType, new() { HostName = item.TargetHostName ?? string.Empty });
        }
        catch (Exception exception) when (exception is InvalidOperationException or KeyNotFoundException)
        {
            Debug.WriteLine(exception);
            return false;
        }

        SelectOnly(item);
        return true;
    }

    /// <summary>Selects the item of the page's view model after the page had time to set its data context.</summary>
    /// <param name="page">The page.</param>
    private void QueueViewModelSelection(object page)
    {
        if (page is not FrameworkElement element || !HasAnyViewModelTargets())
        {
            return;
        }

        _ = DispatcherQueue.TryEnqueue(
            DispatcherQueuePriority.Low,
            () =>
            {
                if (Volatile.Read(ref _disposed) != 0 || element.DataContext is not { } viewModel)
                {
                    return;
                }

                ActivateItemForViewModel(viewModel.GetType());
            });
    }

    /// <summary>Activates the first item targeting the exact type and clears other active items.</summary>
    /// <param name="viewModelType">The runtime view model type to match.</param>
    private void ActivateItemForViewModel(Type viewModelType)
    {
        foreach (var item in EnumerateAllItems())
        {
            if (item is not NavigationViewItem navigationViewItem || navigationViewItem.TargetViewModelType != viewModelType)
            {
                continue;
            }

            SelectOnly(item);
            return;
        }
    }

    /// <summary>Makes one item the active and selected item.</summary>
    /// <param name="match">The item.</param>
    private void SelectOnly(INavigationViewItem match)
    {
        DeactivateMenuItems(MenuItems);
        DeactivateMenuItems(FooterMenuItems);
        match.Activate(this);
        if (SelectedItem == match)
        {
            return;
        }

        SelectedItem = match;
        OnSelectionChanged();
    }

    /// <summary>Checks both menus and their children for view model destinations.</summary>
    /// <returns>True if any navigation item specifies a target view model type; otherwise, false.</returns>
    private bool HasAnyViewModelTargets()
    {
        foreach (var item in EnumerateAllItems())
        {
            if (item is NavigationViewItem { TargetViewModelType: not null })
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Walks both menu trees.</summary>
    /// <returns>All main and footer navigation items, including descendants, with the main menu first.</returns>
    private IEnumerable<INavigationViewItem> EnumerateAllItems()
    {
        foreach (var candidate in MenuItems)
        {
            if (candidate is not INavigationViewItem item)
            {
                continue;
            }

            foreach (var x in EnumerateWithChildren(item))
            {
                yield return x;
            }
        }

        foreach (var candidate in FooterMenuItems)
        {
            if (candidate is not INavigationViewItem item)
            {
                continue;
            }

            foreach (var x in EnumerateWithChildren(item))
            {
                yield return x;
            }
        }
    }
}
