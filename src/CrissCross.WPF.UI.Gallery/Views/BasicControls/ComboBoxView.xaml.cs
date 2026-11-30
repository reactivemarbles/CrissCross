// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that compares editable WPF and CrissCross <c>ComboBox</c> controls with text search turned on.</summary>
[System.Diagnostics.DebuggerDisplay("ComboBoxView: {BindingRoot}")]
public partial class ComboBoxView : IViewFor<ComboBoxViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ComboBoxViewModel),
        typeof(ComboBoxView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ComboBoxView"/> class.</summary>
    public ComboBoxView() => InitializeComponent();

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public ComboBoxViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public ComboBoxViewModel? ViewModel
    {
        get => (ComboBoxViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ComboBoxViewModel?)value;
    }
}
