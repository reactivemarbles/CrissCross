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

/// <summary>A NavigationUserControl with a strongly-typed ViewModel, wired for ReactiveUI activation.</summary>
/// <typeparam name="TViewModel">The view model type.</typeparam>
[DebuggerDisplay("NavigationUserControl: {ViewModel}")]
public partial class NavigationUserControl<TViewModel> : NavigationUserControl, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>The view model dependency property.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(TViewModel),
        typeof(NavigationUserControl<TViewModel>),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="NavigationUserControl{TViewModel}"/> class.</summary>
    public NavigationUserControl() =>
        this.WhenActivated(
            (ActivationDisposable _) => ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new());

    /// <summary>Gets the binding root view model.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TViewModel? ViewModel
    {
        get => (TViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }
}
