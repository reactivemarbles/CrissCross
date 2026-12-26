// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides the shared navigation behavior.</summary>
public partial class NavigationView
{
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
