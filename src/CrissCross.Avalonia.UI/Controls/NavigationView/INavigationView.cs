// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Animations;
#else
using CrissCross.Avalonia.UI.Animations;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a container that enables navigation of app content. It has a header, a view for the main
/// content, and a menu pane for navigation commands.</summary>
public interface INavigationView
{
    /// <summary>Occurs when the NavigationView pane is opened.</summary>
    event EventHandler<RoutedEventArgs>? PaneOpened;

    /// <summary>Occurs when the NavigationView pane is closed.</summary>
    event EventHandler<RoutedEventArgs>? PaneClosed;

    /// <summary>Occurs when the currently selected item changes.</summary>
    event EventHandler<RoutedEventArgs>? SelectionChanged;

    /// <summary>Occurs when an item in the menu receives an interaction such as a click or tap.</summary>
    event EventHandler<RoutedEventArgs>? ItemInvoked;

    /// <summary>
    /// Occurs when back navigation is requested, such as by a click or tap on the back button.
    /// <see cref="NavigationView"/> also raises it when code calls <see cref="GoBack"/> and there is history to go back to.
    /// </summary>
    event EventHandler<RoutedEventArgs>? BackRequested;

    /// <summary>Occurs when a new navigation is requested. A handler can cancel the navigation.</summary>
    event EventHandler<NavigatingCancelEventArgs>? Navigating;

    /// <summary>
    /// Occurs when a navigation to a page has been accepted.
    /// <see cref="NavigationView"/> raises it just before it shows the new page.
    /// </summary>
    event EventHandler<NavigatedEventArgs>? Navigated;

    /// <summary>Gets or sets the header content.</summary>
    object? Header { get; set; }

    /// <summary>Gets or sets a value indicating whether the <see cref="Header"/> is visible. <see cref="NavigationView"/> defaults to true.</summary>
    bool HeaderVisibility { get; set; }

    /// <summary>Gets or sets a value indicating whether the header is always visible. <see cref="NavigationView"/> defaults to false.</summary>
    bool AlwaysShowHeader { get; set; }

    /// <summary>Gets the collection of menu items displayed in the NavigationView.</summary>
    IList MenuItems { get; }

    /// <summary>Gets or sets an object source used to generate the content of the NavigationView menu.</summary>
    object? MenuItemsSource { get; set; }

    /// <summary>Gets the list of objects to be used as navigation items in the footer menu.</summary>
    IList FooterMenuItems { get; }

    /// <summary>Gets or sets the object that represents the navigation items to be used in the footer menu.</summary>
    object? FooterMenuItemsSource { get; set; }

    /// <summary>Gets the selected navigation item, or null if no item is selected.</summary>
    INavigationViewItem? SelectedItem { get; }

    /// <summary>Gets or sets the overlay content, which is extra content for the control template to show over the page area.</summary>
    object? ContentOverlay { get; set; }

    /// <summary>Gets a value indicating whether the back button is enabled.</summary>
    bool IsBackEnabled { get; }

    /// <summary>
    /// Gets or sets a value that indicates whether the back button is visible or not.
    /// Default value is "Auto", which indicates that button visibility depends on the DisplayMode setting of the
    /// NavigationView.
    /// </summary>
    NavigationViewBackButtonVisible IsBackButtonVisible { get; set; }

    /// <summary>Gets or sets a value indicating whether the button that opens and closes the pane is visible. <see cref="NavigationView"/> defaults to true.</summary>
    bool IsPaneToggleVisible { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the NavigationView pane is expanded to its full width.
    /// <see cref="NavigationView"/> defaults to true.
    /// </summary>
    bool IsPaneOpen { get; set; }

    /// <summary>Gets or sets a value indicating whether the pane is shown. <see cref="NavigationView"/> defaults to true.</summary>
    bool IsPaneVisible { get; set; }

    /// <summary>Gets or sets the width of the NavigationView pane when it is fully expanded. <see cref="NavigationView"/> defaults to 320.</summary>
    double OpenPaneLength { get; set; }

    /// <summary>Gets or sets the width of the NavigationView pane in its compact display mode. <see cref="NavigationView"/> defaults to 48.</summary>
    double CompactPaneLength { get; set; }

    /// <summary>Gets or sets the content for the pane header.</summary>
    object? PaneHeader { get; set; }

    /// <summary>Gets or sets the label adjacent to the menu icon when the NavigationView pane is open.</summary>
    string? PaneTitle { get; set; }

    /// <summary>Gets or sets the content for the pane footer.</summary>
    object? PaneFooter { get; set; }

    /// <summary>
    /// Gets or sets a value that specifies how the pane and content areas of a NavigationView are being shown.
    /// <para>It is not the same PaneDisplayMode as in WinUi.</para>
    /// </summary>
    NavigationViewPaneDisplayMode PaneDisplayMode { get; set; }

    /// <summary>Gets or sets a title bar to display in the NavigationView, or null for none.</summary>
    TitleBar? TitleBar { get; set; }

    /// <summary>Gets or sets an auto-suggest box to display in the NavigationView, or null for none.</summary>
    AutoSuggestBox? AutoSuggestBox { get; set; }

    /// <summary>Gets or sets the breadcrumb bar that is in the <see cref="Header"/>, or null for none.</summary>
    BreadcrumbBar? BreadcrumbBar { get; set; }

    /// <summary>Gets or sets the control template for the items in <see cref="MenuItems"/> and <see cref="FooterMenuItems"/>.</summary>
    IControlTemplate? ItemTemplate { get; set; }

    /// <summary>Gets or sets how long the page transition lasts, in milliseconds. <see cref="NavigationView"/> defaults to 200.</summary>
    int TransitionDuration { get; set; }

    /// <summary>Gets or sets the kind of animation used between pages. <see cref="NavigationView"/> defaults to fade in with slide.</summary>
    Transition Transition { get; set; }

    /// <summary>Gets or sets the margin around the frame, which is the area of the <see cref="INavigationView"/> that shows pages.</summary>
    Thickness FrameMargin { get; set; }

    /// <summary>Gets a value indicating whether there is at least one entry in back navigation history.</summary>
    bool CanGoBack { get; }

    /// <summary>Gets a value indicating whether there is at least one entry in forward navigation history.</summary>
    bool CanGoForward { get; }

    /// <summary>Navigates to the page of the given type before returning.</summary>
    /// <param name="pageType">The type of the page to show.</param>
    /// <returns><see langword="true"/> if the navigation happened; otherwise <see langword="false"/>.</returns>
    bool Navigate(Type pageType);

    /// <summary>Navigates to the page of the given type before returning, and gives the page a data context.</summary>
    /// <param name="pageType">The type of the page to show.</param>
    /// <param name="dataContext">The data context for the page. Null leaves the page's data context unchanged.</param>
    /// <returns><see langword="true"/> if the navigation happened; otherwise <see langword="false"/>.</returns>
    bool Navigate(Type pageType, object? dataContext);

    /// <summary>Navigates to the page of a menu item, found by its ID or target page tag, before returning.</summary>
    /// <param name="pageIdOrTargetTag">The ID or target page tag of a menu item.</param>
    /// <returns><see langword="true"/> if the navigation happened; <see langword="false"/> if it did not, such as when no item matches.</returns>
    bool Navigate(string pageIdOrTargetTag);

    /// <summary>Navigates to the page of a menu item, found by its ID or target page tag, and gives the page a data context.</summary>
    /// <param name="pageIdOrTargetTag">The ID or target page tag of a menu item.</param>
    /// <param name="dataContext">The data context for the page. Null leaves the page's data context unchanged.</param>
    /// <returns><see langword="true"/> if the navigation happened; <see langword="false"/> if it did not, such as when no item matches.</returns>
    bool Navigate(string pageIdOrTargetTag, object? dataContext);

    /// <summary>Navigates to a page as part of a page hierarchy. <see cref="NavigationView"/> treats this the same as <c>Navigate</c>.</summary>
    /// <param name="pageType">The type of the page to show.</param>
    /// <returns><see langword="true"/> if the navigation happened; otherwise <see langword="false"/>.</returns>
    bool NavigateWithHierarchy(Type pageType);

    /// <summary>
    /// Navigates to a page as part of a page hierarchy, and gives the page a data context.
    /// <see cref="NavigationView"/> treats this the same as <c>Navigate</c>.
    /// </summary>
    /// <param name="pageType">The type of the page to show.</param>
    /// <param name="dataContext">The data context for the page. Null leaves the page's data context unchanged.</param>
    /// <returns><see langword="true"/> if the navigation happened; otherwise <see langword="false"/>.</returns>
    bool NavigateWithHierarchy(Type pageType, object? dataContext);

    /// <summary>
    /// Replaces the shown content with a page of the given type.
    /// <see cref="NavigationView"/> does this without adding a history entry or raising navigation events.
    /// </summary>
    /// <param name="pageTypeToEmbed">The type of the page to create and show.</param>
    /// <returns><see langword="true"/> if the content was replaced; <see langword="false"/> if there is no way to get the page.</returns>
    bool ReplaceContent(Type pageTypeToEmbed);

    /// <summary>
    /// Replaces the shown content with the given control.
    /// <see cref="NavigationView"/> does this without adding a history entry or raising navigation events.
    /// </summary>
    /// <param name="pageInstanceToEmbed">The control to show.</param>
    /// <returns><see langword="true"/> if the content was replaced; otherwise <see langword="false"/>.</returns>
    bool ReplaceContent(Control pageInstanceToEmbed);

    /// <summary>
    /// Replaces the shown content with the given control, and gives the control a data context.
    /// <see cref="NavigationView"/> does this without adding a history entry or raising navigation events.
    /// </summary>
    /// <param name="pageInstanceToEmbed">The control to show.</param>
    /// <param name="dataContext">The data context for the control. Null leaves its data context unchanged.</param>
    /// <returns><see langword="true"/> if the content was replaced; otherwise <see langword="false"/>.</returns>
    bool ReplaceContent(Control pageInstanceToEmbed, object? dataContext);

    /// <summary>Navigates the NavigationView to the next journal entry.</summary>
    /// <returns><see langword="true"/> if successfully navigated forward, otherwise <see langword="false"/>.</returns>
    /// <remarks>
    /// The journal is the navigation history. There is intentionally no event that reports a forward request.
    /// <see cref="BackRequested"/> relates only to back navigation.
    /// </remarks>
    bool GoForward();

    /// <summary>Navigates the NavigationView to the previous journal entry.</summary>
    /// <returns><see langword="true"/> if successfully navigated backward, otherwise <see langword="false"/>.</returns>
    bool GoBack();

    /// <summary>Clears the NavigationView history. <see cref="NavigationView"/> also clears its page cache.</summary>
    void ClearJournal();

    /// <summary>Sets the page service, which supplies page instances for navigation.</summary>
    /// <param name="pageService">The page service. <see cref="NavigationView"/> uses it only when no service provider is set.</param>
    void SetPageService(IPageService pageService);

    /// <summary>Sets the service provider that supplies page instances for navigation.</summary>
    /// <param name="serviceProvider">The service provider. <see cref="NavigationView"/> uses it in preference to the page service.</param>
    void SetServiceProvider(IServiceProvider serviceProvider);
}
