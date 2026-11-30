// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Page = System.Windows.Controls.Page;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Represents HostBuilderMixins.</summary>
public static class HostBuilderMixins
{
    /// <summary>Provides extension members.</summary>
    /// <param name="hostBuilder">The hostBuilder value.</param>
    extension(IHostBuilder hostBuilder)
    {
        /// <summary>Configures CrissSCross for Page Navigation.</summary>
        /// <typeparam name="TWindow">The type of the window.</typeparam>
        /// <typeparam name="TPage">The TPage type.</typeparam>
        /// <param name="registration">The typed navigation registration.</param>
        /// <returns>The same instance of the <see cref="IHostBuilder"/> for chaining.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IHostBuilder ConfigureCrissCrossForPageNavigation<TWindow, TPage>(
            PageNavigationRegistration<TWindow, TPage> registration)
            where TWindow : Window, INavigationWindow
            where TPage : Page =>
            hostBuilder
                .ConfigureAppConfiguration(static c => c.SetBasePath(Path.GetDirectoryName(AppContext.BaseDirectory)!))
                .ConfigureServices(static services =>
                    services
                        .AddHostedService<ApplicationHostService<TWindow, TPage>>() // App Host
                        .AddSingleton<IPageService, PageService>() // Page resolver service
                        .AddSingleton<IThemeService, ThemeService>() // Theme manipulation
                        .AddSingleton<ITaskBarService, TaskBarService>() // TaskBar manipulation
                        .AddSingleton<INavigationService, NavigationService>() // Window-independent navigation
                        .AddSingleton<INavigationWindow, TWindow>());

        /// <summary>Configures the criss cross for view model navigation.</summary>
        /// <typeparam name="TWindow">The type of the window.</typeparam>
        /// <typeparam name="TViewModel">The TViewModel type.</typeparam>
        /// <param name="registration">The typed navigation registration.</param>
        /// <returns>The same instance of the <see cref="IHostBuilder"/> for chaining.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IHostBuilder ConfigureCrissCrossForViewModelNavigation<TWindow, TViewModel>(
            ViewModelNavigationRegistration<TWindow, TViewModel> registration)
            where TWindow : NavigationWindow
            where TViewModel : class, IRxObject, new() =>
            hostBuilder
                .ConfigureAppConfiguration(static c => c.SetBasePath(Path.GetDirectoryName(AppContext.BaseDirectory)!))
                .ConfigureServices(static services =>
                    services
                        .AddHostedService<ApplicationVMHostService<TWindow, TViewModel>>() // App Host
                        .AddSingleton<IThemeService, ThemeService>() // Theme manipulation
                        .AddSingleton<ITaskBarService, TaskBarService>() // TaskBar manipulation
                        .AddSingleton<NavigationWindow, TWindow>());
    }
}
