// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Gallery.ViewModels;
using ReactiveUI;
using Splat;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Shows WPF controls for common tasks such as filtering data and showing alerts.</summary>
[System.Diagnostics.DebuggerDisplay("ControlCatalogView: {BindingRoot}")]
public partial class ControlCatalogView : IViewFor<ControlCatalogViewModel>
{
    /// <summary>Identifies the dependency property for <see cref="ViewModel"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ControlCatalogViewModel),
        typeof(ControlCatalogView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ControlCatalogView"/> class.</summary>
    /// <remarks>The catalog uses the view model from the application's service locator. It shows a sample snackbar each time the view activates.</remarks>
    public ControlCatalogView()
    {
        InitializeComponent();
        ViewModel = AppLocator.Current.GetService<ControlCatalogViewModel>()!;
        DataContext = ViewModel;
        _ = this.WhenActivated((CompositeDisposable _) => ShowSnackbar());
    }

    /// <summary>Gets the view model that supplies the catalog bindings, or null when none is assigned.</summary>
    public ControlCatalogViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public ControlCatalogViewModel? ViewModel
    {
        get => (ControlCatalogViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ControlCatalogViewModel?)value;
    }

    /// <summary>Shows a sample snackbar in the catalog's presenter. It appears at once and times out after one minute.</summary>
    private void ShowSnackbar()
    {
        var snackbar = new Snackbar(CatalogSnackbarPresenter) { Title = "Snackbar", Content = "Reactive composition active.", Timeout = TimeSpan.FromMinutes(1) };

        snackbar.Show(immediately: true);
    }
}
