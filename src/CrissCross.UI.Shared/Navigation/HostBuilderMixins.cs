// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using System.Diagnostics.CodeAnalysis;
#endif
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
#if CRISSCROSS_WINUI
using Page = Microsoft.UI.Xaml.Controls.Page;
#else
using Page = System.Windows.Controls.Page;
using Window = System.Windows.Window;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Registers CrissCross UI navigation services with a .NET host.</summary>
public static class HostBuilderMixins
{
    /// <summary>Adds host configuration for page or view model navigation.</summary>
    /// <param name="hostBuilder">The builder that receives the configuration and service registrations.</param>
    extension(IHostBuilder hostBuilder)
    {
        /// <summary>Registers the hosted application, navigation window, page resolver, and shared UI services.</summary>
        /// <typeparam name="TWindow">The window that hosts the navigation control.</typeparam>
        /// <typeparam name="TPage">The page the hosted application opens first.</typeparam>
        /// <param name="registration">The registration marker that supplies the window and page types.</param>
        /// <returns>The same instance of the <see cref="IHostBuilder"/> for chaining.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IHostBuilder ConfigureCrissCrossForPageNavigation<
#if CRISSCROSS_WINUI
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
            TWindow,
            TPage>(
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

        /// <summary>Registers the hosted application, view model navigation window, and shared UI services.</summary>
        /// <typeparam name="TWindow">The CrissCross navigation window type.</typeparam>
        /// <typeparam name="TViewModel">The initial reactive view model type, which must have a public parameterless constructor.</typeparam>
        /// <param name="registration">The registration marker that supplies the window and view model types.</param>
        /// <returns>The same instance of the <see cref="IHostBuilder"/> for chaining.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IHostBuilder ConfigureCrissCrossForViewModelNavigation<
#if CRISSCROSS_WINUI
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
            TWindow,
            TViewModel>(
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
