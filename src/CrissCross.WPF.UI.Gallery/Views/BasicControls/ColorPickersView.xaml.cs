// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that shows the color picker controls and the <c>HexColorTextBox</c> control.</summary>
[System.Diagnostics.DebuggerDisplay("ColorPickersView: {BindingRoot}")]
public partial class ColorPickersView : IViewFor<ColorPickersViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ColorPickersViewModel),
        typeof(ColorPickersView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ColorPickersView"/> class.</summary>
    public ColorPickersView() => InitializeComponent();

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public ColorPickersViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public ColorPickersViewModel? ViewModel
    {
        get => (ColorPickersViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ColorPickersViewModel?)value;
    }
}
