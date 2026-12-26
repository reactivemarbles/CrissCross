// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Resolves a startup window only when the application does not already own one of the requested type.</summary>
internal static class ApplicationWindowActivation
{
    /// <summary>Resolves and activates a missing window, preserving task-based error reporting.</summary>
    /// <typeparam name="TWindow">The native window type to find.</typeparam>
    /// <typeparam name="TNavigation">The registered navigation contract.</typeparam>
    /// <param name="serviceProvider">The provider of the navigation contract.</param>
    /// <param name="activate">The activation behavior for the resolved window.</param>
    /// <returns>The completion of startup activation.</returns>
    /// <exception cref="InvalidOperationException">The navigation contract is not registered.</exception>
    internal static async Task StartAsync<TWindow, TNavigation>(IServiceProvider serviceProvider, Action<TNavigation> activate)
        where TWindow : Window
        where TNavigation : class
    {
        foreach (var window in UiApplication.Current.Windows)
        {
            if (window is TWindow)
            {
                return;
            }
        }

        var navigationWindow = serviceProvider.GetService(typeof(TNavigation)) as TNavigation
            ?? throw new InvalidOperationException("Navigation Window not registered.");
        activate(navigationWindow);

        await Task.CompletedTask;
    }
}
