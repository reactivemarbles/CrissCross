// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Navigates the attached view and uses a page service to resolve pages through dependency injection.</summary>
public interface INavigationService
{
    /// <summary>Navigates to the page with the specified type.</summary>
    /// <param name="pageType">The type of page to resolve through the page service.</param>
    /// <returns><see langword="true"/> if the view navigates to the page; otherwise, <see langword="false"/>.</returns>
    bool Navigate(Type pageType);

    /// <summary>Navigates to a page by type and supplies its data context.</summary>
    /// <param name="pageType">The type of page to resolve through the page service.</param>
    /// <param name="dataContext">The optional data context to pass to the page.</param>
    /// <returns><see langword="true"/> if the view navigates to the page; otherwise, <see langword="false"/>.</returns>
    bool Navigate(Type pageType, object? dataContext);

    /// <summary>Navigates to a page associated with an item ID or target tag.</summary>
    /// <param name="pageIdOrTargetTag">The ID or tag that identifies the navigation target.</param>
    /// <returns><see langword="true"/> if the view navigates to the target; otherwise, <see langword="false"/>.</returns>
    bool Navigate(string pageIdOrTargetTag);

    /// <summary>Navigates by item ID or target tag and supplies the page's data context.</summary>
    /// <param name="pageIdOrTargetTag">The ID or tag that identifies the navigation target.</param>
    /// <param name="dataContext">The optional data context to pass to the page.</param>
    /// <returns><see langword="true"/> if the view navigates to the target; otherwise, <see langword="false"/>.</returns>
    bool Navigate(string pageIdOrTargetTag, object? dataContext);

    /// <summary>Navigates to a page by type and adds it to the current breadcrumb trail.</summary>
    /// <param name="pageType">The type of page to open.</param>
    /// <returns><see langword="true"/> if the view navigates to the page; otherwise, <see langword="false"/>.</returns>
    bool NavigateWithHierarchy(Type pageType);

    /// <summary>Navigates by type with a data context and adds the page to the current breadcrumb trail.</summary>
    /// <param name="pageType">The type of page to open.</param>
    /// <param name="dataContext">The optional data context to pass to the page.</param>
    /// <returns><see langword="true"/> if the view navigates to the page; otherwise, <see langword="false"/>.</returns>
    bool NavigateWithHierarchy(Type pageType, object? dataContext);

    /// <summary>Gets the view that handles this service's navigation.</summary>
    /// <returns>The attached navigation view.</returns>
    INavigationView GetNavigationControl();

    /// <summary>Attaches a view to receive navigation requests.</summary>
    /// <param name="navigation">The control that handles navigation and owns its history.</param>
    void SetNavigationControl(INavigationView navigation);

    /// <summary>Sets the service that resolves pages for the navigation view.</summary>
    /// <param name="pageService">The service that supplies page instances.</param>
    void SetPageService(IPageService pageService);

    /// <summary>Navigates the NavigationView to the previous journal entry.</summary>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool GoBack();

    /// <summary>Navigates the NavigationView to the next journal entry.</summary>
    /// <returns><see langword="true"/> if the operation succeeds. <see langword="false"/> otherwise.</returns>
    bool GoForward();
}
