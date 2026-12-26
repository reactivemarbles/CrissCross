// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Hosting;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Opens the navigation window and displays the initial view for a view model at host startup.</summary>
/// <typeparam name="TWindow">The window type to look for before opening a new window.</typeparam>
/// <typeparam name="TViewModel">The view model type used to select the initial view.</typeparam>
/// <param name="serviceProvider">The provider that supplies the registered navigation window.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="ApplicationVMHostService{TWindow,TViewModel}"/> class.
/// </remarks>
/// <seealso cref="IHostedService" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class ApplicationVMHostService<TWindow, TViewModel>(IServiceProvider serviceProvider) : IHostedService
    where TWindow : NavigationWindow
    where TViewModel : class, IRxObject, new()
{
    /// <summary>The navigation window opened by the service, if any.</summary>
    private NavigationWindow? _navigationWindow;

    /// <summary>Gets the debugger display for the activated window.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"ApplicationVMHostService: {_navigationWindow}";

    /// <summary>Opens the initial view if the application does not already have a window of the requested type.</summary>
    /// <param name="cancellationToken">The host startup token. This implementation does not use it.</param>
    /// <returns>A task that completes after checking for the window and requesting navigation if needed.</returns>
    /// <exception cref="InvalidOperationException">No navigation window is registered when one is needed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task StartAsync(CancellationToken cancellationToken) => ApplicationWindowActivation.StartAsync<TWindow, NavigationWindow>(serviceProvider, ActivateWindow);

    /// <summary>Completes shutdown without closing the navigation window.</summary>
    /// <param name="cancellationToken">The host shutdown token. This implementation does not use it.</param>
    /// <returns>A completed task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>Names, activates and navigates the resolved window.</summary>
    /// <param name="window">The resolved navigation window.</param>
    private void ActivateWindow(NavigationWindow window)
    {
        _navigationWindow = window;
        UiApplication.Current.RegisterWindow(window);

        // A named window is ready for requests before its first activation.
        if (string.IsNullOrWhiteSpace(window.HostName))
        {
            window.HostName = typeof(TWindow).Name;
        }

        window.Activate();
        window.NavigateToView(new NavigationKeyRequest<TViewModel>());
    }
}
