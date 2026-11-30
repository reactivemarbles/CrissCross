// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;
using ReactiveUI;
using Splat;
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Shows the gallery welcome page and sample code for setting up a CrissCross WPF app.</summary>
[System.Diagnostics.DebuggerDisplay("MainView: {BindingRoot}")]
public partial class MainView : IViewFor<MainViewModel>
{
    /// <summary>Identifies the dependency property for <see cref="ViewModel"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(MainViewModel),
        typeof(MainView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="MainView"/> class.</summary>
    /// <remarks>The welcome page takes its initial view model from the application's service locator.</remarks>
    public MainView()
    {
        InitializeComponent();
        ViewModel = AppLocator.Current.GetService<MainViewModel>()!;
        Loaded += OnLoaded;
    }

    /// <summary>Gets the view model that supplies the setup snippets, or null when none is assigned.</summary>
    public MainViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public MainViewModel? ViewModel
    {
        get => (MainViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (MainViewModel?)value;
    }

    /// <summary>Registers activation bindings for the sample code on first load.</summary>
    /// <param name="sender">The view that raised the loaded event.</param>
    /// <param name="e">The data sent with the loaded event.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        _ = this.WhenActivated(d =>
        {
            // Bind the view model
            _ = this.Bind(ViewModel, static vm => vm.AppXamlSetup, static v => v.AppXamlSetup.Text).DisposeWith(d);
            _ = this.Bind(ViewModel, static vm => vm.MainWindowXamlSetup, static v => v.MainWindowXamlSetup.Text).DisposeWith(d);
            _ = this.Bind(ViewModel, static vm => vm.MainWindowXamlCsSetup, static v => v.MainWindowXamlCsSetup.Text).DisposeWith(d);
        });
    }
}
