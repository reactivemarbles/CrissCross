// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that shows <c>AppBarButton</c> icon and glyph examples, with a theme switcher to preview them.</summary>
[System.Diagnostics.DebuggerDisplay("AppBarButtonView: {BindingRoot}")]
public partial class AppBarButtonView : IViewFor<AppBarButtonViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(AppBarButtonViewModel),
        typeof(AppBarButtonView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="AppBarButtonView"/> class.</summary>
    public AppBarButtonView() => InitializeComponent();

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public AppBarButtonViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public AppBarButtonViewModel? ViewModel
    {
        get => (AppBarButtonViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (AppBarButtonViewModel?)value;
    }
}
