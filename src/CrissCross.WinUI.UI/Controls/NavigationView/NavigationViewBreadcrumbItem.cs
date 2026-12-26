// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Captures a navigation item's label and identifier for display in the breadcrumb trail.</summary>
/// <param name="item">The navigation item to copy into the trail.</param>
internal sealed class NavigationViewBreadcrumbItem(INavigationViewItem item)
{
    /// <summary>Gets the item identifier captured for navigation from the breadcrumb.</summary>
    internal string PageId { get; } = item.Id;

    /// <summary>Gets the item label. The breadcrumb template shows this text.</summary>
    /// <returns>The text of the item content, or an empty string if it has none.</returns>
    public override string ToString() => item.Content?.ToString() ?? string.Empty;
}
