// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.CC_Nav.Test.Views;
using Splat;

namespace CrissCross.WPF.UI.CC_Nav.Test;

/// <summary>
/// Represents the view model for the main window of the navigation test application.
/// Creating it registers the page view models and their views.
/// </summary>
/// <seealso cref="RxObject" />
public class MainWindowViewModel : RxObject
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// It creates one <see cref="MainViewModel"/> and one <see cref="FirstViewModel"/>, and requests the setup of their commands.
    /// It registers both instances and a view factory for each with the application service locator.
    /// It then signals that dependency registration is complete.
    /// </summary>
    public MainWindowViewModel()
    {
        var mainViewModel = new MainViewModel();
        mainViewModel.InitializeCommands();
        AppLocator.CurrentMutable.RegisterConstant(mainViewModel);
        AppLocator.CurrentMutable.Register<IViewFor<MainViewModel>>(static () => new MainView());

        var firstViewModel = new FirstViewModel();
        firstViewModel.InitializeCommands();
        AppLocator.CurrentMutable.RegisterConstant(firstViewModel);
        AppLocator.CurrentMutable.Register<IViewFor<FirstViewModel>>(static () => new FirstView());

        AppLocator.CurrentMutable.SetupComplete();
    }
}
