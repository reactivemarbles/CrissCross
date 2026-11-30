// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Hosts a navigation view in a window and controls how it resolves pages.</summary>
public interface INavigationWindow
{
    /// <summary>Gets the navigation control hosted in the window.</summary>
    /// <returns>The view that changes the active page.</returns>
    INavigationView GetNavigation();

    /// <summary>Navigates to a page by type.</summary>
    /// <param name="pageType">The type of page to resolve through the configured page service.</param>
    /// <returns><see langword="true"/> if the view navigates to the page; otherwise, <see langword="false"/>.</returns>
    bool Navigate(Type pageType);

    /// <summary>Sets the dependency injection provider for the navigation view.</summary>
    /// <param name="serviceProvider">The provider that resolves registered page instances.</param>
    void SetServiceProvider(IServiceProvider serviceProvider);

    /// <summary>Sets the page service used by the navigation view.</summary>
    /// <param name="pageService">The service that supplies page instances.</param>
    void SetPageService(IPageService pageService);

    /// <summary>Shows the navigation window.</summary>
    void ShowWindow();

    /// <summary>Closes the navigation window.</summary>
    void CloseWindow();
}
