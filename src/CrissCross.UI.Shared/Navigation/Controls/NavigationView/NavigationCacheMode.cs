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

/// <summary>Controls whether the navigation cache keeps a page for later visits.</summary>
public enum NavigationCacheMode
{
    /// <summary>The page is never cached and a new instance of the page is created on each visit.</summary>
    Disabled = 0,

    /// <summary>Keeps the page and uses the same instance on later visits.</summary>
    Enabled = 1,

    /// <summary>Requests that the page stay in the cache. The current cache treats this as enabled.</summary>
    Required = 2,
}
