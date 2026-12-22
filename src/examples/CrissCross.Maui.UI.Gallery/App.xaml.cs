// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Maui.UI;
using ReactiveUI.Builder;
using ReactiveUI.Primitives.Concurrency;

namespace CrissCross.Maui.UI.Gallery;

/// <summary>Hosts the self-contained MAUI control gallery.</summary>
public partial class App : Application
{
    /// <summary>Initializes a new instance of the <see cref="App"/> class.</summary>
    public App()
    {
        InitializeComponent();
        _ = Resources.UseCrissCrossMauiUiResources();
    }

    /// <inheritdoc />
    protected override Window CreateWindow(IActivationState? activationState)
    {
        _ = activationState;
        _ = RxAppBuilder.CreateReactiveUIBuilder()
            .WithMainThreadScheduler(MauiDispatcherSequencer.For(Dispatcher))
            .BuildApp();
        return new(new GalleryPage());
    }
}
