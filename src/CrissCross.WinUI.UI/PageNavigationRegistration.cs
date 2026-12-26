// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Identifies the window and initial page used by hosted page navigation.</summary>
/// <typeparam name="TWindow">The window type.</typeparam>
/// <typeparam name="TPage">The initial page type.</typeparam>
[DebuggerDisplay("PageNavigationRegistration: {WindowType}")]
public sealed class PageNavigationRegistration<TWindow, TPage>
{
    /// <summary>Gets the window type.</summary>
    public Type WindowType => typeof(TWindow);

    /// <summary>Gets the initial page type.</summary>
    public Type PageType => typeof(TPage);
}
