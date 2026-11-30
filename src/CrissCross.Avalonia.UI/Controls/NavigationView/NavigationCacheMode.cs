// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Specifies caching characteristics for a page involved in a navigation.</summary>
public enum NavigationCacheMode
{
    /// <summary>The page is never cached and a new instance of the page is created on each visit.</summary>
    Disabled = 0,

    /// <summary>
    /// The page is cached. <see cref="NavigationView"/> caches pages only when it creates them with the page factory of the item,
    /// because no service provider or page service is set.
    /// </summary>
    Enabled = 1,

    /// <summary>The page must be cached. <see cref="NavigationView"/> treats this value the same way as <see cref="Enabled"/>.</summary>
    Required = 2,
}
