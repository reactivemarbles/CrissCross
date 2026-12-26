// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Hosts view model navigation in a window that has a view model of its own.</summary>
/// <typeparam name="TViewModel">The type of the view model.</typeparam>
/// <seealso cref="FluentNavigationWindow" />
/// <seealso cref="IViewFor&lt;TViewModel&gt;" />
[DebuggerDisplay("{GetType().Name,nq}: {BindingRoot}")]
public class FluentNavigationWindow<TViewModel> : FluentNavigationWindow, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Gets the view model for bindings.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <summary>Gets or sets the view model. It is also the data context of the window's content.</summary>
    /// <remarks>If none is set, the first activation gets one from the service locator or creates it.</remarks>
    public TViewModel? ViewModel
    {
        get => Chrome.DataContext as TViewModel;
        set => Chrome.DataContext = value;
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }

    /// <inheritdoc/>
    protected override void OnActivated() => ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new();
}
