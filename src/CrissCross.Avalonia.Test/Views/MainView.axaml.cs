// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using ReactiveUI;
using ReactiveUI.Avalonia;
using ReactiveUI.Binding;
using Splat;

namespace CrissCross.Avalonia.Test.Views;

/// <summary>The view of the main test page, with buttons that run the navigation commands of <see cref="MainViewModel"/>.</summary>
/// <seealso cref="UserControl" />
[System.Diagnostics.DebuggerDisplay("MainView: {ToString(),nq}")]
public partial class MainView : ReactiveUserControl<MainViewModel>
{
    /// <summary>Initializes a new instance of the <see cref="MainView"/> class.</summary>
    public MainView() => InitializeComponent();

    /// <summary>Creates the view and sets up the bindings that run when it becomes active.</summary>
    /// <returns>The new view, ready to use.</returns>
    internal static MainView Create()
    {
        var view = new MainView();
        view.InitializeActivation();
        return view;
    }

    /// <summary>Binds the buttons to the view model commands each time the view becomes active. It gets the view model from the service locator if none is set.</summary>
    private void InitializeActivation() =>
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<MainViewModel>();
            _ = this.BindCommand(ViewModel, static vm => vm.GotoFirst, static v => v.GotoFirst).DisposeWith(d);
            _ = this.BindCommand(ViewModel, static vm => vm.GotoMain, static v => v.GotoSecond).DisposeWith(d);
        });
}
