// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Identifies a typed WinUI page navigation target.</summary>
/// <typeparam name="TPage">The page type.</typeparam>
[DebuggerDisplay("PageNavigationRequest: {PageType}")]
public sealed class PageNavigationRequest<TPage>
    where TPage : class
{
    /// <summary>Gets the runtime page type.</summary>
    public Type PageType => typeof(TPage);
}
