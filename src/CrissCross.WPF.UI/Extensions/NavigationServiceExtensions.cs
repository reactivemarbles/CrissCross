// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Configures the navigation pane through the navigation service.</summary>
public static class NavigationServiceExtensions
{
    /// <summary>Adds configuration for the navigation pane.</summary>
    /// <param name="navigationService">The service that locates the navigation control.</param>
    extension(INavigationService navigationService)
    {
        /// <summary>Sets the pane display mode if the service has a navigation control.</summary>
        /// <param name="paneDisplayMode">The mode that controls the layout of the navigation pane.</param>
        /// <returns>The same service for chaining, or <see langword="null"/> if the caller supplied no service.</returns>
        public INavigationService? SetPaneDisplayMode(NavigationViewPaneDisplayMode paneDisplayMode)
        {
            var navigationControl = navigationService?.GetNavigationControl();

            navigationControl?.PaneDisplayMode = paneDisplayMode;

            return navigationService;
        }
    }
}
