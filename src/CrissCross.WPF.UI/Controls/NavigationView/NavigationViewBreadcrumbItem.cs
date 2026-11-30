// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Captures a navigation item's label and identifier for display in the breadcrumb trail.</summary>
/// <param name="item">The navigation item to copy into the trail.</param>
internal sealed class NavigationViewBreadcrumbItem(INavigationViewItem item)
{
    /// <summary>Gets the item content captured for the breadcrumb label.</summary>
    internal object Content { get; } = item.Content;

    /// <summary>Gets the item identifier captured for navigation from the breadcrumb.</summary>
    internal string PageId { get; } = item.Id;
}
