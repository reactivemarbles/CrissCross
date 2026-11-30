// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that shows the WPF <c>Image</c> control and the CrissCross <c>Image</c> and <c>GifImage</c> controls.</summary>
[System.Diagnostics.DebuggerDisplay("ImageView: {BindingRoot}")]
public partial class ImageView : IViewFor<ImageViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ImageViewModel),
        typeof(ImageView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ImageView"/> class.</summary>
    public ImageView() => InitializeComponent();

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public ImageViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public ImageViewModel? ViewModel
    {
        get => (ImageViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ImageViewModel?)value;
    }
}
