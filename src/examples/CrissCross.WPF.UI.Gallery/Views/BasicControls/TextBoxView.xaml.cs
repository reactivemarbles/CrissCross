// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Compares the standard WPF text box with a CrissCross text box that displays an icon.</summary>
[System.Diagnostics.DebuggerDisplay("TextBoxView: {BindingRoot}")]
public partial class TextBoxView : IViewFor<TextBoxViewModel>
{
    /// <summary>Identifies the dependency property for <see cref="ViewModel"/>. It defaults to null.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(TextBoxViewModel),
        typeof(TextBoxView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="TextBoxView"/> class.</summary>
    public TextBoxView() => InitializeComponent();

    /// <summary>Gets the view model that supplies data for bindings, or null when none is assigned.</summary>
    public TextBoxViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TextBoxViewModel? ViewModel
    {
        get => (TextBoxViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TextBoxViewModel?)value;
    }
}
