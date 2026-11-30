// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Shows the standard WPF and CrissCross password boxes side by side.</summary>
[System.Diagnostics.DebuggerDisplay("PasswordBoxView: {BindingRoot}")]
public partial class PasswordBoxView : IViewFor<PasswordBoxViewModel>
{
    /// <summary>Identifies the dependency property for <see cref="ViewModel"/>. It defaults to null.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(PasswordBoxViewModel),
        typeof(PasswordBoxView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="PasswordBoxView"/> class.</summary>
    public PasswordBoxView() => InitializeComponent();

    /// <summary>Gets the view model that supplies data for bindings, or null when none is assigned.</summary>
    public PasswordBoxViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public PasswordBoxViewModel? ViewModel
    {
        get => (PasswordBoxViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (PasswordBoxViewModel?)value;
    }
}
