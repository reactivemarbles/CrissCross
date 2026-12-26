// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Extensions.DependencyInjection;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks hosted view-model window activation and service resolution.</summary>
public sealed class ApplicationVMHostServiceTests
{
    /// <summary>An existing window avoids resolving the navigation window service.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task StartAsync_WithExistingWindow_SkipsResolution() =>
        await Assert.That(static async () => await WinUiThread.Run(static async () =>
        {
            using var window = new NavigationWindow();
            UiApplication.Current.RegisterWindow(window);
            try
            {
                await using var provider = new ServiceCollection().BuildServiceProvider();
                var service = new ApplicationVMHostService<NavigationWindow, InitialModel>(provider);
                await service.StartAsync(CancellationToken.None);
                await service.StopAsync(CancellationToken.None);
            }
            finally
            {
                window.Close();
            }
        })).ThrowsNothing();

    /// <summary>A missing navigation registration faults startup before opening a window.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task StartAsync_WithoutRegistration_ReturnsFaultedTask() =>
        await Assert.That(static async () => await WinUiThread.Run(static async () =>
        {
            await using var provider = new ServiceCollection().BuildServiceProvider();
            var service = new ApplicationVMHostService<NavigationWindow, InitialModel>(provider);
            var startup = service.StartAsync(CancellationToken.None);
            await Assert.That(startup.IsFaulted).IsTrue();
            await Assert.That(async () => await startup).Throws<InvalidOperationException>();
        })).ThrowsNothing();

    /// <summary>The resolved window is registered and named before initial model resolution can fail.</summary>
    /// <param name="hostName">The preconfigured name, or an empty name for the default.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("configured-host")]
    public async Task StartAsync_RegistersWindowBeforeResolvingInitialModel(string hostName) =>
        await Assert.That(async () => await WinUiThread.Run(async () =>
        {
            using var window = new NavigationWindow();
            if (hostName.Length > 0)
            {
                window.HostName = hostName;
            }

            await using var provider = new ServiceCollection().AddSingleton(window).BuildServiceProvider();
            var service = new ApplicationVMHostService<NavigationWindow, InitialModel>(provider);
            try
            {
                var startup = service.StartAsync(CancellationToken.None);
                await Assert.That(startup.IsFaulted).IsTrue();
                await Assert.That(async () => await startup).Throws<InvalidOperationException>();
                await Assert.That(UiApplication.Current.Windows).Contains(window);
                await Assert.That(window.HostName).IsEqualTo(hostName.Length == 0 ? nameof(NavigationWindow) : hostName);
                await service.StartAsync(CancellationToken.None);
                await service.StopAsync(CancellationToken.None);
                await Assert.That(UiApplication.Current.Windows).Contains(window);
            }
            finally
            {
                window.Close();
            }
        })).ThrowsNothing();

    /// <summary>A deliberately unregistered model used to observe initial navigation failures.</summary>
    private sealed class InitialModel : RxObject
    {
    }
}
