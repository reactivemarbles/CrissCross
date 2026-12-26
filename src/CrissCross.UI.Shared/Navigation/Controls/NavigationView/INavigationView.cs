// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using System.Windows.Controls;
#endif
#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Animations;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Animations;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Animations;
#else
using CrissCross.WPF.UI.Animations;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays app content with a header and a menu for switching pages.</summary>
public interface INavigationView
{
    /// <summary>Occurs when the NavigationView pane is opened.</summary>
#if CRISSCROSS_WINUI
    event EventHandler<RoutedEventArgs>? PaneOpened;
#else
    event EventHandler<RoutedEventArgs> PaneOpened;
#endif

    /// <summary>Occurs when the NavigationView pane is closed.</summary>
#if CRISSCROSS_WINUI
    event EventHandler<RoutedEventArgs>? PaneClosed;
#else
    event EventHandler<RoutedEventArgs> PaneClosed;
#endif

    /// <summary>Occurs when the currently selected item changes.</summary>
#if CRISSCROSS_WINUI
    event EventHandler<RoutedEventArgs>? SelectionChanged;
#else
    event EventHandler<RoutedEventArgs> SelectionChanged;
#endif

    /// <summary>Occurs when an item in the menu receives an interaction such as a click or tap.</summary>
#if CRISSCROSS_WINUI
    event EventHandler<RoutedEventArgs>? ItemInvoked;
#else
    event EventHandler<RoutedEventArgs> ItemInvoked;
#endif

    /// <summary>Occurs when the back button receives an interaction such as a click or tap.</summary>
#if CRISSCROSS_WINUI
    event EventHandler<RoutedEventArgs>? BackRequested;
#else
    event EventHandler<RoutedEventArgs> BackRequested;
#endif

    /// <summary>Occurs before the view accepts a navigation request. Handlers can cancel it.</summary>
#if CRISSCROSS_WINUI
    event EventHandler<NavigatingCancelEventArgs>? Navigating;
#else
    event EventHandler<NavigatingCancelEventArgs> Navigating;
#endif

    /// <summary>Occurs when a navigation request is accepted.</summary>
#if CRISSCROSS_WINUI
    event EventHandler<NavigatedEventArgs>? Navigated;
#else
    event EventHandler<NavigatedEventArgs> Navigated;
#endif

    /// <summary>Gets or sets the header content.</summary>
    object? Header { get; set; }

    /// <summary>Gets or sets the <see cref="Header"/> visibility.</summary>
    Visibility HeaderVisibility { get; set; }

    /// <summary>Gets or sets a value indicating whether the header stays visible.</summary>
    bool AlwaysShowHeader { get; set; }

    /// <summary>Gets the collection of menu items displayed in the NavigationView.</summary>
    IList MenuItems { get; }

    /// <summary>Gets or sets an object source used to generate the content of the NavigationView menu.</summary>
    object? MenuItemsSource { get; set; }

    /// <summary>Gets the list of objects to be used as navigation items in the footer menu.</summary>
    IList FooterMenuItems { get; }

    /// <summary>Gets or sets the object that represents the navigation items to be used in the footer menu.</summary>
    object? FooterMenuItemsSource { get; set; }

    /// <summary>Gets the selected item.</summary>
    INavigationViewItem? SelectedItem { get; }

    /// <summary>Gets or sets content displayed over the main page.</summary>
    object? ContentOverlay { get; set; }

    /// <summary>Gets a value indicating whether the back button is enabled.</summary>
    bool IsBackEnabled { get; }

    /// <summary>Gets or sets when the back button is visible.</summary>
    /// <value>The visibility policy. The default is Auto, which follows the pane display mode.</value>
    NavigationViewBackButtonVisible IsBackButtonVisible { get; set; }

    /// <summary>Gets or sets a value indicating whether the pane toggle button is visible.</summary>
    bool IsPaneToggleVisible { get; set; }

    /// <summary>Gets or sets a value indicating whether the pane is expanded to its full width.</summary>
    bool IsPaneOpen { get; set; }

    /// <summary>Gets or sets a value indicating whether the navigation pane is shown.</summary>
    bool IsPaneVisible { get; set; }

    /// <summary>Gets or sets the width of the NavigationView pane when it's fully expanded.</summary>
    double OpenPaneLength { get; set; }

    /// <summary>Gets or sets the width of the NavigationView pane in its compact display mode.</summary>
    double CompactPaneLength { get; set; }

    /// <summary>Gets or sets the content for the pane header.</summary>
    object? PaneHeader { get; set; }

    /// <summary>Gets or sets the label adjacent to the menu icon when the NavigationView pane is open.</summary>
    string? PaneTitle { get; set; }

    /// <summary>Gets or sets the content for the pane footer.</summary>
    object? PaneFooter { get; set; }

    /// <summary>Gets or sets the layout of the navigation pane relative to the page.</summary>
    /// <remarks>This property uses CrissCross display modes, not the WinUI modes.</remarks>
    NavigationViewPaneDisplayMode PaneDisplayMode { get; set; }

    /// <summary>Gets or sets the title bar displayed by the navigation view.</summary>
    TitleBar? TitleBar { get; set; }

    /// <summary>Gets or sets the search box that suggests destinations in the navigation view.</summary>
    AutoSuggestBox? AutoSuggestBox { get; set; }

    /// <summary>Gets or sets the breadcrumb bar displayed in the header.</summary>
    BreadcrumbBar? BreadcrumbBar { get; set; }

    /// <summary>Gets or sets the template shared by menu and footer items.</summary>
    ControlTemplate? ItemTemplate { get; set; }

    /// <summary>Gets or sets the page transition duration in milliseconds.</summary>
    int TransitionDuration { get; set; }

    /// <summary>Gets or sets the animation used when switching pages.</summary>
    Transition Transition { get; set; }

    /// <summary>Gets or sets the space around the navigation frame in device-independent pixels.</summary>
    Thickness FrameMargin { get; set; }

    /// <summary>Gets a value indicating whether the journal contains an earlier entry.</summary>
    bool CanGoBack { get; }

    /// <summary>Gets a value indicating whether there is at least one entry in forward navigation history.</summary>
    bool CanGoForward { get; }

    /// <summary>Navigates to a page by type without supplying a data context.</summary>
    /// <param name="pageType">The type of page to open.</param>
    /// <returns>True if the request was accepted; otherwise, false.</returns>
    bool Navigate(Type pageType);

    /// <summary>Navigates to a page by type and can attach a data context.</summary>
    /// <param name="pageType">The type of page to open.</param>
    /// <param name="dataContext">The context to set on the page if it is a framework element. Pass null to leave it unchanged.</param>
    /// <returns>True if the request was accepted; otherwise, false.</returns>
    bool Navigate(Type pageType, object? dataContext);

    /// <summary>Navigates to a menu destination by identifier or tag.</summary>
    /// <param name="pageIdOrTargetTag">The identifier or target tag of the destination item.</param>
    /// <returns>True if the item was found and navigation was accepted; otherwise, false.</returns>
    bool Navigate(string pageIdOrTargetTag);

    /// <summary>Navigates to a menu destination by identifier or tag and can attach a data context.</summary>
    /// <param name="pageIdOrTargetTag">The identifier or target tag of the destination item.</param>
    /// <param name="dataContext">The context to set on the page if it is a framework element. Pass null to leave it unchanged.</param>
    /// <returns>True if the item was found and navigation was accepted; otherwise, false.</returns>
    bool Navigate(string pageIdOrTargetTag, object? dataContext);

    /// <summary>Navigates to a page and adds it to the current breadcrumb trail.</summary>
    /// <param name="pageType">The type of page to open.</param>
    /// <returns>True if the request was accepted; otherwise, false.</returns>
    bool NavigateWithHierarchy(Type pageType);

    /// <summary>Navigates to a page with a data context and adds it to the current breadcrumb trail.</summary>
    /// <param name="pageType">The type of page to open.</param>
    /// <param name="dataContext">The context to set on the page if it is a framework element. Pass null to leave it unchanged.</param>
    /// <returns>True if the request was accepted; otherwise, false.</returns>
    bool NavigateWithHierarchy(Type pageType, object? dataContext);

    /// <summary>Resolves a page through a registered service and displays it without recording a navigation.</summary>
    /// <param name="pageTypeToEmbed">The type to request from the service provider or page service.</param>
    /// <returns>True if the request was passed to a service; false if no type or service was supplied.</returns>
    bool ReplaceContent(Type pageTypeToEmbed);

    /// <summary>Displays a supplied element without recording a navigation or changing its data context.</summary>
    /// <param name="pageInstanceToEmbed">The element to display in the frame.</param>
    /// <returns>True after the content is set.</returns>
    bool ReplaceContent(UIElement pageInstanceToEmbed);

    /// <summary>Displays a supplied element without recording a navigation.</summary>
    /// <param name="pageInstanceToEmbed">The element to display in the frame.</param>
    /// <param name="dataContext">The context to set if the element supports one. Pass null to leave it unchanged.</param>
    /// <returns>True after the content is set.</returns>
    bool ReplaceContent(UIElement pageInstanceToEmbed, object? dataContext);

    /// <summary>Navigates the NavigationView to the next journal entry.</summary>
    /// <returns><see langword="true"/> if successfully navigated forward, otherwise <see langword="false"/>.</returns>
    /// <remarks>Moving forward does not raise <see cref="BackRequested"/>.</remarks>
    bool GoForward();

    /// <summary>Navigates the NavigationView to the previous journal entry.</summary>
    /// <returns><see langword="true"/> if successfully navigated backward, otherwise <see langword="false"/>.</returns>
    bool GoBack();

    /// <summary>Clears the NavigationView history.</summary>
    void ClearJournal();

    /// <summary>Sets the service that creates pages when there is no service provider.</summary>
    /// <param name="pageService">The service to ask for a page of the requested type.</param>
    void SetPageService(IPageService pageService);

    /// <summary>Sets the service provider used to resolve pages before trying other creation options.</summary>
    /// <param name="serviceProvider">The provider that resolves the requested page types.</param>
    void SetServiceProvider(IServiceProvider serviceProvider);
}
