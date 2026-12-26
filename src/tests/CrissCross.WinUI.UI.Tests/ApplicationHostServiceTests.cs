// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using NavigationViewContract = CrissCross.Reactive.WinUI.UI.Controls.INavigationView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigationViewContract = CrissCross.WinUI.UI.Controls.INavigationView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks hosted page-window activation and service resolution.</summary>
public sealed class ApplicationHostServiceTests
{
    /// <summary>An existing native window avoids resolving a navigation contract.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task StartAsync_WithExistingWindow_SkipsResolution() =>
        await Assert.That(static async () => await WinUiThread.Run(static async () =>
        {
            var window = new Window();
            UiApplication.Current.RegisterWindow(window);
            try
            {
                await using var provider = new ServiceCollection().BuildServiceProvider();
                var service = new ApplicationHostService<Window, Page>(provider);
                await service.StartAsync(CancellationToken.None);
                await service.StopAsync(CancellationToken.None);
            }
            finally
            {
                window.Close();
            }
        })).ThrowsNothing();

    /// <summary>A missing registration faults the returned task without throwing from the call.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task StartAsync_WithoutRegistration_ReturnsFaultedTask() =>
        await Assert.That(static async () => await WinUiThread.Run(static async () =>
        {
            await using var provider = new ServiceCollection().BuildServiceProvider();
            var service = new ApplicationHostService<Window, Page>(provider);
            var startup = service.StartAsync(CancellationToken.None);
            await Assert.That(startup.IsFaulted).IsTrue();
            await Assert.That(async () => await startup).Throws<InvalidOperationException>();
        })).ThrowsNothing();

    /// <summary>The registered navigation contract is shown before its initial page is requested.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task StartAsync_ResolvesAndShowsRegisteredNavigation() =>
        await Assert.That(static async () => await WinUiThread.Run(static async () =>
        {
            var navigation = new Navigation();
            await using var provider = new ServiceCollection().AddSingleton<INavigationWindow>(navigation).BuildServiceProvider();
            var service = new ApplicationHostService<Window, Page>(provider);
            await service.StartAsync(CancellationToken.None);
            await service.StopAsync(CancellationToken.None);
            await Assert.That(navigation.PageType).IsEqualTo(typeof(Page));
            await Assert.That(navigation.WasShownBeforeNavigation).IsTrue();
            await Assert.That(navigation.WasClosed).IsFalse();
        })).ThrowsNothing();

    /// <summary>Records the navigation contract without deriving a native SDK class.</summary>
    private sealed class Navigation : INavigationWindow
    {
        /// <summary>Whether showing was requested.</summary>
        private bool _shown;

        /// <summary>Gets the requested page.</summary>
        public Type? PageType { get; private set; }

        /// <summary>Gets whether showing preceded navigation.</summary>
        public bool WasShownBeforeNavigation { get; private set; }

        /// <summary>Gets whether shutdown requested closing.</summary>
        public bool WasClosed { get; private set; }

        /// <inheritdoc/>
        public NavigationViewContract GetNavigation() => throw new InvalidOperationException("No navigation control is needed.");

        /// <inheritdoc/>
        public bool Navigate(Type pageType)
        {
            PageType = pageType;
            WasShownBeforeNavigation = _shown;
            return true;
        }

        /// <inheritdoc/>
        public void SetServiceProvider(IServiceProvider serviceProvider) => throw new InvalidOperationException("The host does not configure page resolution.");

        /// <inheritdoc/>
        public void SetPageService(IPageService pageService) => throw new InvalidOperationException("The host does not configure page resolution.");

        /// <inheritdoc/>
        public void ShowWindow() => _shown = true;

        /// <inheritdoc/>
        public void CloseWindow() => WasClosed = true;
    }
}
