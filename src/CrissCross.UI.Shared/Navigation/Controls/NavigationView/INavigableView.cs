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

/// <summary>Exposes the view model for a view that can be reached through navigation.</summary>
/// <typeparam name="T">The type of view model that the view exposes.</typeparam>
public interface INavigableView<out T>
{
    /// <summary>Gets the view model that supplies the view's state or actions.</summary>
    T ViewModel { get; }
}
