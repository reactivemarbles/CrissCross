// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Animations;
#else
using CrissCross.WinUI.UI.Animations;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Defines the properties of the view.</summary>
public partial class NavigationView
{
    /// <summary>Property for <see cref="EnableDebugMessages"/>.</summary>
    public static readonly DependencyProperty EnableDebugMessagesProperty = DependencyProperty.Register(
        nameof(EnableDebugMessages),
        typeof(bool),
        typeof(NavigationView),
        new(false));

    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(NavigationView),
        new(null));

    /// <summary>Property for <see cref="HeaderVisibility"/>.</summary>
    public static readonly DependencyProperty HeaderVisibilityProperty = DependencyProperty.Register(
        nameof(HeaderVisibility),
        typeof(Visibility),
        typeof(NavigationView),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="AlwaysShowHeader"/>.</summary>
    public static readonly DependencyProperty AlwaysShowHeaderProperty = DependencyProperty.Register(
        nameof(AlwaysShowHeader),
        typeof(bool),
        typeof(NavigationView),
        new(false));

    /// <summary>Identifies the <see cref="MenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty MenuItemsProperty = DependencyProperty.Register(
        nameof(MenuItems),
        typeof(object),
        typeof(NavigationView),
        new(null));

    /// <summary>Identifies the <see cref="FooterMenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty FooterMenuItemsProperty = DependencyProperty.Register(
        nameof(FooterMenuItems),
        typeof(object),
        typeof(NavigationView),
        new(null));

    /// <summary>Property for <see cref="MenuItemsSource"/>.</summary>
    public static readonly DependencyProperty MenuItemsSourceProperty = DependencyProperty.Register(
        nameof(MenuItemsSource),
        typeof(object),
        typeof(NavigationView),
        new(null, OnMenuItemsSourceChanged));

    /// <summary>Property for <see cref="FooterMenuItemsSource"/>.</summary>
    public static readonly DependencyProperty FooterMenuItemsSourceProperty = DependencyProperty.Register(
        nameof(FooterMenuItemsSource),
        typeof(object),
        typeof(NavigationView),
        new(null, OnFooterMenuItemsSourceChanged));

    /// <summary>Property for <see cref="ContentOverlay"/>.</summary>
    public static readonly DependencyProperty ContentOverlayProperty = DependencyProperty.Register(
        nameof(ContentOverlay),
        typeof(object),
        typeof(NavigationView),
        new(null));

    /// <summary>Property for <see cref="IsBackEnabled"/>.</summary>
    public static readonly DependencyProperty IsBackEnabledProperty = DependencyProperty.Register(
        nameof(IsBackEnabled),
        typeof(bool),
        typeof(NavigationView),
        new(false));

    /// <summary>Property for <see cref="IsBackButtonVisible"/>.</summary>
    public static readonly DependencyProperty IsBackButtonVisibleProperty = DependencyProperty.Register(
        nameof(IsBackButtonVisible),
        typeof(NavigationViewBackButtonVisible),
        typeof(NavigationView),
        new(NavigationViewBackButtonVisible.Auto));

    /// <summary>Property for <see cref="IsPaneToggleVisible"/>.</summary>
    public static readonly DependencyProperty IsPaneToggleVisibleProperty = DependencyProperty.Register(
        nameof(IsPaneToggleVisible),
        typeof(bool),
        typeof(NavigationView),
        new(true, static (d, _) => ((NavigationView)d).UpdateToggleButton()));

    /// <summary>Property for <see cref="IsPaneOpen"/>.</summary>
    public static readonly DependencyProperty IsPaneOpenProperty = DependencyProperty.Register(
        nameof(IsPaneOpen),
        typeof(bool),
        typeof(NavigationView),
        new(true, IsPaneOpenChangedCallback));

    /// <summary>Property for <see cref="IsPaneVisible"/>.</summary>
    public static readonly DependencyProperty IsPaneVisibleProperty = DependencyProperty.Register(
        nameof(IsPaneVisible),
        typeof(bool),
        typeof(NavigationView),
        new(false));

    /// <summary>Property for <see cref="OpenPaneLength"/>.</summary>
    public static readonly DependencyProperty OpenPaneLengthProperty = DependencyProperty.Register(
        nameof(OpenPaneLength),
        typeof(double),
        typeof(NavigationView),
        new(0D, static (d, _) => ((NavigationView)d).UpdatePaneWidth(false)));

    /// <summary>Property for <see cref="CompactPaneLength"/>.</summary>
    public static readonly DependencyProperty CompactPaneLengthProperty = DependencyProperty.Register(
        nameof(CompactPaneLength),
        typeof(double),
        typeof(NavigationView),
        new(0D, static (d, _) => ((NavigationView)d).UpdatePaneWidth(false)));

    /// <summary>Property for <see cref="PaneHeader"/>.</summary>
    public static readonly DependencyProperty PaneHeaderProperty = DependencyProperty.Register(
        nameof(PaneHeader),
        typeof(object),
        typeof(NavigationView),
        new(null));

    /// <summary>Property for <see cref="PaneTitle"/>.</summary>
    public static readonly DependencyProperty PaneTitleProperty = DependencyProperty.Register(
        nameof(PaneTitle),
        typeof(string),
        typeof(NavigationView),
        new(null, static (d, _) => ((NavigationView)d).UpdateToggleButton()));

    /// <summary>Property for <see cref="PaneFooter"/>.</summary>
    public static readonly DependencyProperty PaneFooterProperty = DependencyProperty.Register(
        nameof(PaneFooter),
        typeof(object),
        typeof(NavigationView),
        new(null));

    /// <summary>Property for <see cref="PaneDisplayMode"/>.</summary>
    public static readonly DependencyProperty PaneDisplayModeProperty = DependencyProperty.Register(
        nameof(PaneDisplayMode),
        typeof(NavigationViewPaneDisplayMode),
        typeof(NavigationView),
        new(NavigationViewPaneDisplayMode.Left, OnPaneDisplayModePropertyChanged));

    /// <summary>Property for <see cref="AutoSuggestBox"/>.</summary>
    public static readonly DependencyProperty AutoSuggestBoxProperty = DependencyProperty.Register(
        nameof(AutoSuggestBox),
        typeof(AutoSuggestBox),
        typeof(NavigationView),
        new(null, OnAutoSuggestBoxPropertyChangedCallback));

    /// <summary>Property for <see cref="TitleBar"/>.</summary>
    public static readonly DependencyProperty TitleBarProperty = DependencyProperty.Register(
        nameof(TitleBar),
        typeof(TitleBar),
        typeof(NavigationView),
        new(null, OnTitleBarPropertyChangedCallback));

    /// <summary>Property for <see cref="BreadcrumbBar"/>.</summary>
    public static readonly DependencyProperty BreadcrumbBarProperty = DependencyProperty.Register(
        nameof(BreadcrumbBar),
        typeof(BreadcrumbBar),
        typeof(NavigationView),
        new(null, OnBreadcrumbBarPropertyChangedCallback));

    /// <summary>Property for <see cref="ItemTemplate"/>.</summary>
    public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register(
        nameof(ItemTemplate),
        typeof(ControlTemplate),
        typeof(NavigationView),
        new(null, static (d, _) => ((NavigationView)d).OnItemTemplateChanged()));

    /// <summary>Property for <see cref="TransitionDuration"/>.</summary>
    public static readonly DependencyProperty TransitionDurationProperty = DependencyProperty.Register(
        nameof(TransitionDuration),
        typeof(int),
        typeof(NavigationView),
        new(200));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(Transition),
        typeof(NavigationView),
        new(Transition.FadeInWithSlide));

    /// <summary>Property for <see cref="FrameMargin"/>.</summary>
    public static readonly DependencyProperty FrameMarginProperty = DependencyProperty.Register(
        nameof(FrameMargin),
        typeof(Thickness),
        typeof(NavigationView),
        new(default(Thickness)));

    /// <summary>The entries of the main menu.</summary>
    private readonly ObservableCollection<object> _menuItems = [];

    /// <summary>The entries of the footer menu.</summary>
    private readonly ObservableCollection<object> _footerMenuItems = [];

    /// <summary>The breadcrumb bar whose clicks this view handles.</summary>
    private BreadcrumbBar? _connectedBreadcrumbBar;

    /// <inheritdoc/>
    public IList MenuItems => _menuItems;

    /// <inheritdoc/>
    public IList FooterMenuItems => _footerMenuItems;

    /// <summary>Replaces the main menu with entries from the changed source.</summary>
    /// <param name="d">The navigation view whose main menu source changed.</param>
    /// <param name="e">The change. The new source can be a collection, a single item or null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnMenuItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ReplaceItems(((NavigationView)d).MenuItems, e.NewValue);

    /// <summary>Replaces the footer menu with entries from the changed source.</summary>
    /// <param name="d">The navigation view whose footer source changed.</param>
    /// <param name="e">The change. The new source can be a collection, a single item or null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnFooterMenuItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ReplaceItems(((NavigationView)d).FooterMenuItems, e.NewValue);

    /// <summary>Applies the templates of the new pane layout and notifies the view.</summary>
    /// <param name="d">The navigation view whose layout changed.</param>
    /// <param name="e">The old and new layouts.</param>
    private static void OnPaneDisplayModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var navigationView = (NavigationView)d;

        // The fluent layout fills the icon of the active item, and the other layouts do not.
        if (e.OldValue is NavigationViewPaneDisplayMode.LeftFluent)
        {
            foreach (var item in navigationView.EnumerateAllItems())
            {
                if (item is { IsActive: true, Icon: SymbolIcon symbolIcon })
                {
                    symbolIcon.Filled = false;
                }
            }
        }

        navigationView.ApplyPaneDisplayMode();
        navigationView.OnPaneDisplayModeChanged();
        navigationView.UpdatePaneWidth(false);
        navigationView.CloseNavigationViewItemMenus();
        UpdateVisualState(navigationView);
    }

    /// <summary>Raises the pane event and updates menus, the title bar margin and the visual state.</summary>
    /// <param name="d">The navigation view whose pane opened or closed.</param>
    /// <param name="e">The old and new open states.</param>
    private static void IsPaneOpenChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var navigationView = (NavigationView)d;
        navigationView.UpdateItemPaneState();
        if (navigationView.IsPaneOpen)
        {
            navigationView.OnPaneOpened();
        }
        else
        {
            navigationView.OnPaneClosed();
        }

        navigationView.CloseNavigationViewItemMenus();
        navigationView.TitleBar?.Margin = navigationView.IsPaneOpen ? titleBarPaneOpenMargin : titleBarPaneCompactMargin;
        navigationView.UpdatePaneWidth(true);
        navigationView.UpdateToggleButton();
        UpdateVisualState(navigationView);
    }

    /// <summary>Adjusts the frame and search box margins when a title bar is assigned or removed.</summary>
    /// <param name="d">The navigation view whose title bar changed.</param>
    /// <param name="e">The old and new title bars, either of which may be null.</param>
    private static void OnTitleBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var navigationView = (NavigationView)d;
        if (e.OldValue is TitleBar oldTitleBar)
        {
            oldTitleBar.Margin = default;
        }

        if (e.NewValue is not TitleBar titleBar)
        {
            navigationView.FrameMargin = default;
            if (navigationView.AutoSuggestBox?.Margin == autoSuggestBoxMargin)
            {
                navigationView.AutoSuggestBox.Margin = default;
            }

            return;
        }

        navigationView.FrameMargin = frameMargin;
        titleBar.Margin = navigationView.IsPaneOpen ? titleBarPaneOpenMargin : titleBarPaneCompactMargin;

        if (navigationView.AutoSuggestBox?.Margin == default(Thickness))
        {
            navigationView.AutoSuggestBox.Margin = autoSuggestBoxMargin;
        }
    }

    /// <summary>Connects a new breadcrumb bar to the active path and disconnects the old one.</summary>
    /// <param name="d">The view whose breadcrumb bar changed.</param>
    /// <param name="e">The old and new breadcrumb bars, either of which may be null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBreadcrumbBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((NavigationView)d).ConnectBreadcrumbBar();

    /// <summary>Shows the active path in the current breadcrumb bar and handles its clicks.</summary>
    private void ConnectBreadcrumbBar()
    {
        DisconnectBreadcrumbBar();
        if (BreadcrumbBar is not { } breadcrumbBar)
        {
            return;
        }

        _connectedBreadcrumbBar = breadcrumbBar;
        breadcrumbBar.ItemsSource = _breadcrumbBarItems;
        breadcrumbBar.ItemTemplate ??= ThemeResources.Find(this, "NavigationViewItemDataTemplate") as DataTemplate;
        breadcrumbBar.ItemClicked += BreadcrumbBarOnItemClicked;
    }

    /// <summary>Stops handling the clicks of the breadcrumb bar.</summary>
    private void DisconnectBreadcrumbBar()
    {
        if (_connectedBreadcrumbBar is not { } breadcrumbBar)
        {
            return;
        }

        _connectedBreadcrumbBar = null;
        breadcrumbBar.ItemClicked -= BreadcrumbBarOnItemClicked;
        if (ReferenceEquals(breadcrumbBar.ItemsSource, _breadcrumbBarItems))
        {
            breadcrumbBar.ItemsSource = null;
        }
    }

    /// <summary>Applies the template and registers destinations for new entries in the menu.</summary>
    /// <param name="sender">The changed menu collection.</param>
    /// <param name="e">The change containing the new entries, if any.</param>
    private void OnMenuItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            UpdateMenuItemsTemplate(e.NewItems);
        }

        OnMenuChanged(e);
    }
}
