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

/// <summary>Displays a tree whose root items follow the active view model.</summary>
/// <remarks>Each item shows the view that is registered for its <see cref="ReactiveTreeItem.ViewModel"/>.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ReactiveTreeView : TreeView, IViewFor<ReactiveTreeViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ReactiveTreeViewModel),
        typeof(ReactiveTreeView),
        new(null, static (d, e) => ((ReactiveTreeView)d).ItemsSource = (e.NewValue as ReactiveTreeViewModel)?.Children.Items));

    /// <summary>Initializes static members of the <see cref="ReactiveTreeView"/> class.</summary>
    static ReactiveTreeView() =>
        AppLocator.CurrentMutable.Register<IViewFor<ReactiveTreeViewModel>>(static () => new ReactiveTreeView());

    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeView"/> class with an empty view model.</summary>
    public ReactiveTreeView()
    {
        DefaultStyleKey = typeof(ReactiveTreeView);
        BorderThickness = new(0);
        ViewModel = new();
    }

    /// <summary>Gets or sets the view model for this tree view.</summary>
    public ReactiveTreeViewModel? ViewModel
    {
        get => (ReactiveTreeViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <summary>Gets the model available to reactive bindings, or null when none is assigned.</summary>
    public ReactiveTreeViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ReactiveTreeViewModel?)value;
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {ViewModel?.Children.Count ?? 0} root items";
}
