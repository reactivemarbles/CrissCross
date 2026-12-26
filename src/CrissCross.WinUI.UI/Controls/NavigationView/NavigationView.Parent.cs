// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Links the items to the view that shows them.</summary>
public partial class NavigationView
{
    /// <summary>Gets the view that shows an item.</summary>
    /// <param name="navigationItem">The navigation item.</param>
    /// <returns>The view with the item in a menu, the closest view above the item, or null.</returns>
    internal static NavigationView? GetNavigationParent(NavigationViewItem navigationItem)
    {
        if (navigationItem.ParentView is { } parentView)
        {
            return parentView;
        }

        DependencyObject? current = navigationItem;
        while (current is not null and not NavigationView)
        {
            current = VisualTreeHelper.GetParent(current);
        }

        return (NavigationView?)current;
    }
}
