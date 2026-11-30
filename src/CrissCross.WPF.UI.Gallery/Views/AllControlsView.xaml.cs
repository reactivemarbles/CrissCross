// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;
using Splat;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that lists all controls as buttons and lets the user filter the list by text.</summary>
[System.Diagnostics.DebuggerDisplay("AllControlsView: {BindingRoot}")]
public partial class AllControlsView : IViewFor<AllControlsViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(AllControlsViewModel),
        typeof(AllControlsView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="AllControlsView"/> class.
    /// It gets the view model from the service locator and also uses it as the data context.</summary>
    public AllControlsView()
    {
        InitializeComponent();
        ViewModel = AppLocator.Current.GetService<AllControlsViewModel>()!;
        DataContext = ViewModel;
    }

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public AllControlsViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public AllControlsViewModel? ViewModel
    {
        get => (AllControlsViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (AllControlsViewModel?)value;
    }
}
