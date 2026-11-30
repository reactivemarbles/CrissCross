// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Lets a routed view model respond before and after navigation.</summary>
/// <seealso cref="IReactiveObject" />
/// <seealso cref="IUseHostedNavigation" />
public interface INotifiyRoutableViewModel : IReactiveObject, IUseHostedNavigation
{
    /// <summary>Gets the view model identifier used in navigation notifications.</summary>
    new string? Name { get; }

    /// <summary>Handles navigation away from this view model.</summary>
    /// <param name="e">The completed navigation, including its source and destination.</param>
    void WhenNavigatedFrom(IViewModelNavigationEventArgs e);

    /// <summary>Handles navigation to this view model.</summary>
    /// <param name="e">The completed navigation, including its source and destination.</param>
    /// <param name="disposables">The collection for resources tied to the active view.</param>
    void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables);

    /// <summary>Handles a pending navigation request before the host applies it.</summary>
    /// <param name="e">The pending request, which the handler can cancel.</param>
    void WhenNavigating(IViewModelNavigatingEventArgs e);
}
