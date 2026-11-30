// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.Test.Views;

/// <summary>The first test view, with buttons that run the navigation commands.</summary>
[System.Diagnostics.DebuggerDisplay("FirstView: {ToString(),nq}")]
public partial class FirstView
{
    /// <summary>Initializes a new instance of the <see cref="FirstView"/> class.</summary>
    public FirstView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>Binds the buttons to the view model commands when the view first loads.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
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
