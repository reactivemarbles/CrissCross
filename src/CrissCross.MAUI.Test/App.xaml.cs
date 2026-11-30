// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Maui.UI;
using ReactiveUI.Builder;
using Splat;

namespace CrissCross.MAUI.Test;

/// <summary>The .NET Multi-platform App UI (MAUI) test application for CrissCross.</summary>
/// <seealso cref="Application" />
public partial class App : Application
{
    /// <summary>Initializes a new instance of the <see cref="App"/> class.</summary>
    /// <remarks>
    /// The constructor loads the application resources, builds ReactiveUI with the MAUI dispatcher as the main thread scheduler,
    /// and registers the test view models and their views.
    /// </remarks>
    public App()
    {
        InitializeComponent();
        _ = Resources.UseCrissCrossMauiUiResources();
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithMainThreadScheduler(new MauiDispatcherSequencer(Dispatcher)).BuildApp();
        AppLocator.CurrentMutable.RegisterConstant<MainViewModel>(new());
        AppLocator.CurrentMutable.Register<IViewFor<MainViewModel>>(static () => new MainView());

        AppLocator.CurrentMutable.RegisterConstant<FirstViewModel>(new());
        AppLocator.CurrentMutable.Register<IViewFor<FirstViewModel>>(static () => new FirstView());
        AppLocator.CurrentMutable.RegisterConstant<ControlsGalleryViewModel>(new());
        AppLocator.CurrentMutable.Register<IViewFor<ControlsGalleryViewModel>>(static () => new ControlsGalleryView());
    }

    /// <inheritdoc/>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        _ = activationState;
        return new(new AppShell());
    }
}
