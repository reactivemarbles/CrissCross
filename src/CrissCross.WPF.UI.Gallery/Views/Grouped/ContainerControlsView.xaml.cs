// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Container controls grouped page.</summary>
[System.Diagnostics.DebuggerDisplay("ContainerControlsView: {BindingRoot}")]
public partial class ContainerControlsView : IViewFor<ContainerControlsViewModel>
{
    /// <summary>The view model dependency property.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ContainerControlsViewModel),
        typeof(ContainerControlsView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ContainerControlsView"/> class.</summary>
    public ContainerControlsView() => InitializeComponent();

    /// <summary>Gets the binding root view model.</summary>
    public ContainerControlsViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public ContainerControlsViewModel? ViewModel
    {
        get => (ContainerControlsViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ContainerControlsViewModel?)value;
    }
}
