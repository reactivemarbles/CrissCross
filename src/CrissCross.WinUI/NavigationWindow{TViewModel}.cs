// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using ReactiveUI.Binding;
using Splat;

namespace CrissCross.WinUI;

/// <summary>A navigation window with a strongly typed ReactiveUI view model.</summary>
/// <typeparam name="TViewModel">The type of the window's view model.</typeparam>
[DebuggerDisplay("NavigationWindow: {BindingRoot}")]
public class NavigationWindow<TViewModel> : NavigationWindow, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Gets the window view model used as the binding root.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TViewModel? ViewModel
    {
        get => NavigationFrame.DataContext as TViewModel;
        set => NavigationFrame.DataContext = value;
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
