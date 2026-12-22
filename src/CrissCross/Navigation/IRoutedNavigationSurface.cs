// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>The part of a navigation host that depends on its UI framework.</summary>
/// <remarks><see cref="RoutedNavigationEngine"/> decides when to navigate and calls this to change the screen.</remarks>
public interface IRoutedNavigationSurface
{
    /// <summary>Gets a value indicating whether a view is on screen.</summary>
    bool HasContent { get; }

    /// <summary>Puts a view on screen.</summary>
    /// <param name="view">The view, with its view model already set.</param>
    /// <param name="navigationType">Whether the navigation went forward or back.</param>
    void Show(IViewFor view, NavigationType navigationType);

    /// <summary>Records whether the history holds an earlier entry.</summary>
    /// <param name="hasPreviousEntry">Whether there is an entry to go back to.</param>
    void UpdateBackState(bool hasPreviousEntry);

    /// <summary>Finds the view model for a back navigation.</summary>
    /// <param name="viewModelType">The type recorded in the history.</param>
    /// <param name="recorded">The instance that was shown, or <see langword="null"/> if the entry was added by other code.</param>
    /// <returns>The view model to show, or <see langword="null"/> to refuse the request.</returns>
    IRxObject? ResolveBackViewModel(Type? viewModelType, IRxObject? recorded);

    /// <summary>Finds the view for a back navigation.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="recorded">The view that was shown, or <see langword="null"/> if the entry was added by other code.</param>
    /// <returns>The view to show, or <see langword="null"/> to refuse the request.</returns>
    IViewFor? ResolveBackView(IRxObject viewModel, IViewFor? recorded);
}
