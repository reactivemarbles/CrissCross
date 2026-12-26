// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using System.Windows.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents the container for an item in a NavigationView control.</summary>
public interface INavigationViewItem
{
    /// <summary>Gets the unique identifier used to find the item in navigation.</summary>
    string Id { get; }

    /// <summary>Gets or sets the content displayed for this menu item.</summary>
    object Content { get; set; }

    /// <summary>Gets or sets the optional icon displayed beside the item content.</summary>
    IconElement? Icon { get; set; }

    /// <summary>Gets this item's child menu items.</summary>
    IList MenuItems { get; }

    /// <summary>Gets or sets the source used to populate this item's child menu.</summary>
    object? MenuItemsSource { get; set; }

    /// <summary>Gets a value indicating whether this item is active in the navigation view.</summary>
    bool IsActive { get; }

    /// <summary>Gets a value indicating whether the child menu is expanded.</summary>
    bool IsExpanded { get; internal set; }

    /// <summary>Gets or sets the unique tag used to find and open this item's page.</summary>
    string TargetPageTag { get; set; }

    /// <summary>Gets or sets the destination page type, which should derive from <see cref="FrameworkElement"/>.</summary>
    Type? TargetPageType { get; set; }

    /// <summary>Gets or sets the target view model type. It takes precedence over the page type on a menu click.</summary>
    Type? TargetViewModelType { get; set; }

    /// <summary>
    /// Gets or sets an optional host name (navigation host) to target when using ViewModel-first navigation.
    /// Leave empty to use the first registered host.
    /// </summary>
    string? TargetHostName { get; set; }

    /// <summary>Gets or sets the information badge.</summary>
    /// <value>
    /// The information badge.
    /// </value>
    InfoBadge? InfoBadge { get; set; }

    /// <summary>Gets or sets whether the navigation cache reuses the page on later visits.</summary>
    NavigationCacheMode NavigationCacheMode { get; set; }

    /// <summary>Gets or sets the template used to display the menu item.</summary>
    ControlTemplate? Template { get; set; }

    /// <summary>Gets the parent navigation item, or null if there is none.</summary>
    INavigationViewItem? NavigationViewItemParent { get; internal set; }

    /// <summary>Gets or sets a value indicating whether this instance is menu element.</summary>
    /// <value>
    ///   <c>true</c> if this instance is menu element; otherwise, <c>false</c>.
    /// </value>
    internal bool IsMenuElement { get; set; }

    /// <summary>Marks the item as active for the navigation view.</summary>
    /// <param name="navigationView">The view that is activating the item.</param>
    void Activate(INavigationView navigationView);

    /// <summary>Clears the item's active state for the navigation view.</summary>
    /// <param name="navigationView">The view that is deactivating the item.</param>
    void Deactivate(INavigationView navigationView);
}
