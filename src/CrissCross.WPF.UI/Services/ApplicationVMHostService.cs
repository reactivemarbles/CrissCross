// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Hosting;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Managed host of the application.</summary>
/// <typeparam name="TWindow">The application Window.</typeparam>
/// <typeparam name="TViewModel">The TViewModel type.</typeparam>
/// <param name="serviceProvider">The service provider.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="ApplicationVMHostService{TWindow , TPage}" /> class.
/// </remarks>
/// <seealso cref="IHostedService" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class ApplicationVMHostService<TWindow, TViewModel>(IServiceProvider serviceProvider) : IHostedService
    where TWindow : NavigationWindow
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Stores the _navigationWindow value.</summary>
    private NavigationWindow? _navigationWindow;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Triggered when the application host is ready to start the service.</summary>
    /// <param name="cancellationToken">Indicates that the start process has been aborted.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task StartAsync(CancellationToken cancellationToken) => HandleActivationAsync();

    /// <summary>Triggered when the application host is performing a graceful shutdown.</summary>
    /// <param name="cancellationToken">Indicates that the shutdown process should no longer be graceful.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>Creates main window during activation.</summary>
    /// <returns>The result.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>(serviceProvider.GetService(typeof(NavigationWindow)) as NavigationWindow)</c> is <see langword="null"/>.</exception>
    private async Task HandleActivationAsync()
    {
        await Task.CompletedTask;

        var hasWindow = false;
        foreach (Window window in Application.Current.Windows)
        {
            if (window is not TWindow)
            {
                continue;
            }

            hasWindow = true;
            break;
        }

        if (!hasWindow)
        {
            _navigationWindow =
                (serviceProvider.GetService(typeof(NavigationWindow)) as NavigationWindow)
                ?? throw new InvalidOperationException("Navigation Window not registered.");

            _navigationWindow.Show();

            _navigationWindow.NavigateToView(new NavigationKeyRequest<TViewModel>());
        }

        await Task.CompletedTask;
    }
}
