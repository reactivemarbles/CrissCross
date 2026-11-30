// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Test.Models;
using CrissCross.WPF.UI.Test.ViewModels;
using CrissCross.WPF.UI.Test.Views;
using CrissCross.WPF.UI.Test.Views.Pages;
using ReactiveUI.Builder;

namespace CrissCross.WPF.UI.Test;

/// <summary>Runs the WPF demo. It sets up page navigation and remembers the main window's placement.</summary>
[System.Diagnostics.DebuggerDisplay("App: {_tracker}")]
public partial class App
{
    /// <summary>The host that registers demo pages, view models, and configuration.</summary>
    private static readonly IHost _host = Host.CreateDefaultBuilder()
        .ConfigureCrissCrossForPageNavigation(new PageNavigationRegistration<MainWindow, DashboardPage>())
        .ConfigureServices(
            static (context, services) =>
            {
                _ = services.AddSingleton<Tracker>();

                // Register Main window View Model.
                _ = services.AddSingleton<MainWindowViewModel>();

                // Views and ViewModels
                _ = services.AddSingleton<DashboardPage>().AddSingleton<DashboardViewModel>();
                _ = services.AddSingleton<DataPage>().AddSingleton<DataViewModel>();
                _ = services.AddSingleton<SettingsPage>().AddSingleton<SettingsViewModel>();
                _ = services.AddSingleton<LoginPage>().AddSingleton<LoginViewModel>();

                // Configuration
                _ = services.Configure<AppConfig>(context.Configuration.GetSection(nameof(AppConfig)));
            })
        .Build();

    /// <summary>The tracker that saves the placement and state of the main window when it closes.</summary>
    private readonly Tracker? _tracker;

    /// <summary>Initializes a new instance of the <see cref="App"/> class.</summary>
    /// <remarks>The app sets up ReactiveUI for WPF before it resolves the window tracker.</remarks>
    public App()
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
        _tracker = _host.Services.GetService<Tracker>();
    }

    /// <summary>Stops the demo host and releases its services when the app exits.</summary>
    /// <param name="e">The exit data passed to WPF after the host stops.</param>
    protected override async void OnExit(ExitEventArgs e)
    {
        await _host.StopAsync();

        _host.Dispose();
        base.OnExit(e);
    }

    /// <summary>Sets up window tracking when it is available. It then starts the demo host.</summary>
    /// <param name="sender">The app that raised the startup event.</param>
    /// <param name="e">The startup event data. This handler does not read it.</param>
    private async void OnStartup(object sender, StartupEventArgs e)
    {
        _tracker
            ?.Configure(new TrackingRequest<MainWindow>())
            .Id(
                static w => w.Name,
                $"[Width={SystemParameters.VirtualScreenWidth},Height{SystemParameters.VirtualScreenHeight}]")
            .Properties(static w => ValueTuple.Create(w.Height, w.Width, w.Left, w.Top, w.WindowState))
            .PersistOn(static w => nameof(w.Closing))
            .StopTrackingOn(static w => nameof(w.Closing));

        await _host.StartAsync();
    }
}
