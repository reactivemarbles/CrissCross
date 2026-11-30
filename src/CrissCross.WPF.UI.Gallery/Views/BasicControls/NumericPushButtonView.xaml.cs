// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that shows a grid of <c>NumericPushButton</c> controls, including examples with non-default settings.</summary>
[System.Diagnostics.DebuggerDisplay("NumericPushButtonView: {BindingRoot}")]
public partial class NumericPushButtonView : IViewFor<NumericPushButtonViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(NumericPushButtonViewModel),
        typeof(NumericPushButtonView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="NumericPushButtonView"/> class.</summary>
    public NumericPushButtonView() => InitializeComponent();

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public NumericPushButtonViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public NumericPushButtonViewModel? ViewModel
    {
        get => (NumericPushButtonViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (NumericPushButtonViewModel?)value;
    }
}
