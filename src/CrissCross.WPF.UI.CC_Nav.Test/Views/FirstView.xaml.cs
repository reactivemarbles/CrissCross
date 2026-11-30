// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.CC_Nav.Test.Views;

/// <summary>Represents the first page of the navigation test application. It has buttons that open the main page and the first page.</summary>
[System.Diagnostics.DebuggerDisplay("FirstView: {ToString(),nq}")]
public partial class FirstView
{
    /// <summary>Initializes a new instance of the <see cref="FirstView"/> class. It sets up activation when the view first loads.</summary>
    public FirstView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>
    /// Sets up activation the first time the view loads, then stops listening for the load event.
    /// On activation, the view gets its view model from the service locator if it has none.
    /// It binds the two buttons to the navigation commands until the view is deactivated.
    /// </summary>
    /// <param name="sender">The object that raised the load event. This method does not use it.</param>
    /// <param name="e">The data for the load event. This method does not use it.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<FirstViewModel>();
            _ = this.BindCommand(ViewModel, static vm => vm.GotoMain, static v => v.GotoMain).DisposeWith(d);
            _ = this.BindCommand(ViewModel, static vm => vm.GotoFirst, static v => v.GotoFirst).DisposeWith(d);
        });
    }
}
