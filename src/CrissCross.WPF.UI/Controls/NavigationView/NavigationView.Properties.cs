// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Animations;
#else
using CrissCross.WPF.UI.Animations;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents NavigationView.</summary>
/// <seealso cref="Control" />
/// <seealso cref="INavigationView" />
public partial class NavigationView
{
    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty EnableDebugMessagesProperty = DependencyProperty.Register(
        nameof(EnableDebugMessages),
        typeof(bool),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(false));

    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null));

    /// <summary>Property for <see cref="HeaderVisibility"/>.</summary>
    public static readonly DependencyProperty HeaderVisibilityProperty = DependencyProperty.Register(
        nameof(HeaderVisibility),
        typeof(Visibility),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(Visibility.Visible));

    /// <summary>Property for <see cref="AlwaysShowHeader"/>.</summary>
    public static readonly DependencyProperty AlwaysShowHeaderProperty = DependencyProperty.Register(
        nameof(AlwaysShowHeader),
        typeof(bool),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(false));

    /// <summary>Identifies the <see cref="MenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty MenuItemsProperty;

    /// <summary>Identifies the <see cref="FooterMenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty FooterMenuItemsProperty;

    /// <summary>Property for <see cref="MenuItemsSource"/>.</summary>
    public static readonly DependencyProperty MenuItemsSourceProperty = DependencyProperty.Register(
        nameof(MenuItemsSource),
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null, OnMenuItemsSourceChanged));

    /// <summary>Property for <see cref="FooterMenuItemsSource"/>.</summary>
    public static readonly DependencyProperty FooterMenuItemsSourceProperty = DependencyProperty.Register(
        nameof(FooterMenuItemsSource),
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null, OnFooterMenuItemsSourceChanged));

    /// <summary>Property for <see cref="ContentOverlay"/>.</summary>
    public static readonly DependencyProperty ContentOverlayProperty = DependencyProperty.Register(
        nameof(ContentOverlay),
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null));

    /// <summary>Property for <see cref="IsBackEnabled"/>.</summary>
    public static readonly DependencyProperty IsBackEnabledProperty = DependencyProperty.Register(
        nameof(IsBackEnabled),
        typeof(bool),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(false));

    /// <summary>Property for <see cref="IsBackButtonVisible"/>.</summary>
    public static readonly DependencyProperty IsBackButtonVisibleProperty = DependencyProperty.Register(
        nameof(IsBackButtonVisible),
        typeof(NavigationViewBackButtonVisible),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(NavigationViewBackButtonVisible.Auto));

    /// <summary>Property for <see cref="IsPaneToggleVisible"/>.</summary>
    public static readonly DependencyProperty IsPaneToggleVisibleProperty = DependencyProperty.Register(
        nameof(IsPaneToggleVisible),
        typeof(bool),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(true));

    /// <summary>Property for <see cref="IsPaneOpen"/>.</summary>
    public static readonly DependencyProperty IsPaneOpenProperty = DependencyProperty.Register(
        nameof(IsPaneOpen),
        typeof(bool),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(true, IsPaneOpenChangedCallback));

    /// <summary>Property for <see cref="IsPaneVisible"/>.</summary>
    public static readonly DependencyProperty IsPaneVisibleProperty = DependencyProperty.Register(
        nameof(IsPaneVisible),
        typeof(bool),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(false));

    /// <summary>Property for <see cref="OpenPaneLength"/>.</summary>
    public static readonly DependencyProperty OpenPaneLengthProperty = DependencyProperty.Register(
        nameof(OpenPaneLength),
        typeof(double),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(0D));

    /// <summary>Property for <see cref="CompactPaneLength"/>.</summary>
    public static readonly DependencyProperty CompactPaneLengthProperty = DependencyProperty.Register(
        nameof(CompactPaneLength),
        typeof(double),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(0D));

    /// <summary>Property for <see cref="PaneHeader"/>.</summary>
    public static readonly DependencyProperty PaneHeaderProperty = DependencyProperty.Register(
        nameof(PaneHeader),
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null));

    /// <summary>Property for <see cref="PaneTitle"/>.</summary>
    public static readonly DependencyProperty PaneTitleProperty = DependencyProperty.Register(
        nameof(PaneTitle),
        typeof(string),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null));

    /// <summary>Property for <see cref="PaneFooter"/>.</summary>
    public static readonly DependencyProperty PaneFooterProperty = DependencyProperty.Register(
        nameof(PaneFooter),
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null));

    /// <summary>Property for <see cref="PaneDisplayMode"/>.</summary>
    public static readonly DependencyProperty PaneDisplayModeProperty = DependencyProperty.Register(
        nameof(PaneDisplayMode),
        typeof(NavigationViewPaneDisplayMode),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(NavigationViewPaneDisplayMode.Left, OnPaneDisplayModePropertyChanged));

    /// <summary>Property for <see cref="AutoSuggestBox"/>.</summary>
    public static readonly DependencyProperty AutoSuggestBoxProperty = DependencyProperty.Register(
        nameof(AutoSuggestBox),
        typeof(AutoSuggestBox),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null, OnAutoSuggestBoxPropertyChangedCallback));

    /// <summary>Property for <see cref="TitleBar"/>.</summary>
    public static readonly DependencyProperty TitleBarProperty = DependencyProperty.Register(
        nameof(TitleBar),
        typeof(TitleBar),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null, OnTitleBarPropertyChangedCallback));

    /// <summary>Property for <see cref="BreadcrumbBar"/>.</summary>
    public static readonly DependencyProperty BreadcrumbBarProperty = DependencyProperty.Register(
        nameof(BreadcrumbBar),
        typeof(BreadcrumbBar),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null, OnBreadcrumbBarPropertyChangedCallback));

    /// <summary>Property for <see cref="ItemTemplate"/>.</summary>
    public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register(
        nameof(ItemTemplate),
        typeof(ControlTemplate),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.AffectsMeasure,
            OnItemTemplatePropertyChanged));

    /// <summary>Property for <see cref="TransitionDuration"/>.</summary>
    public static readonly DependencyProperty TransitionDurationProperty = DependencyProperty.Register(
        nameof(TransitionDuration),
        typeof(int),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(200));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(Transition),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(Transition.FadeInWithSlide));

    /// <summary>Property for <see cref="FrameMargin"/>.</summary>
    public static readonly DependencyProperty FrameMarginProperty = DependencyProperty.Register(
        nameof(FrameMargin),
        typeof(Thickness),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(default(Thickness)));

    /// <summary>The fallback main menu collection used when the dependency property supplies none.</summary>
    private ObservableCollection<object>? _menuItems;

    /// <summary>The fallback footer collection used when the dependency property supplies none.</summary>
    private ObservableCollection<object>? _footerMenuItems;

    /// <inheritdoc/>
    public IList MenuItems
    {
        get
        {
            if (_menuItems is null)
            {
                _menuItems = [];
                _menuItems.CollectionChanged += OnMenuItems_CollectionChanged;
            }

            return _menuItems;
        }
    }

    /// <inheritdoc/>
    public IList FooterMenuItems
    {
        get
        {
            if (_footerMenuItems is null)
            {
                _footerMenuItems = [];
                _footerMenuItems.CollectionChanged += OnFooterMenuItems_CollectionChanged;
            }

            return _footerMenuItems;
        }
    }

    /// <summary>Replaces the main menu with entries from the changed source.</summary>
    /// <param name="d">The navigation view whose main menu source changed.</param>
    /// <param name="e">The change. The new source can be a collection, a single item or null.</param>
    private static void OnMenuItemsSourceChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationView navigationView)
        {
            return;
        }

        navigationView.MenuItems.Clear();

        if (e.NewValue is IEnumerable newItemsSource and not string)
        {
            foreach (var item in newItemsSource)
            {
                _ = navigationView.MenuItems.Add(item);
            }
        }
        else if (e.NewValue is not null)
        {
            _ = navigationView.MenuItems.Add(e.NewValue);
        }
    }

    /// <summary>Replaces the footer menu with entries from the changed source.</summary>
    /// <param name="d">The navigation view whose footer source changed.</param>
    /// <param name="e">The change. The new source can be a collection, a single item or null.</param>
    private static void OnFooterMenuItemsSourceChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationView navigationView)
        {
            return;
        }

        navigationView.FooterMenuItems.Clear();

        if (e.NewValue is IEnumerable newItemsSource and not string)
        {
            foreach (var item in newItemsSource)
            {
                _ = navigationView.FooterMenuItems.Add(item);
            }
        }
        else if (e.NewValue is not null)
        {
            _ = navigationView.FooterMenuItems.Add(e.NewValue);
        }
    }

    /// <summary>Notifies the view after its pane layout changes.</summary>
    /// <param name="d">The navigation view whose layout changed.</param>
    /// <param name="e">The property change. The view reads its current mode directly.</param>
    private static void OnPaneDisplayModePropertyChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not NavigationView navigationView)
        {
            return;
        }

        navigationView.OnPaneDisplayModeChanged();
    }

    /// <summary>Notifies the view after its menu item template changes.</summary>
    /// <param name="d">The navigation view whose template changed.</param>
    /// <param name="e">The property change. The view reads the new template directly.</param>
    private static void OnItemTemplatePropertyChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not NavigationView navigationView)
        {
            return;
        }

        navigationView.OnItemTemplateChanged();
    }

    /// <summary>Raises the pane event and updates menus, the title bar margin and the visual state.</summary>
    /// <param name="d">The navigation view whose pane opened or closed.</param>
    /// <param name="e">The old and new open states.</param>
    private static void IsPaneOpenChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationView navigationView)
        {
            return;
        }

        if ((bool)e.NewValue == (bool)e.OldValue)
        {
            return;
        }

        if (navigationView.IsPaneOpen)
        {
            navigationView.OnPaneOpened();
        }
        else
        {
            navigationView.OnPaneClosed();
        }

        navigationView.CloseNavigationViewItemMenus();

        navigationView.TitleBar?.SetCurrentValue(
            MarginProperty,
            navigationView.IsPaneOpen ? titleBarPaneOpenMargin : titleBarPaneCompactMargin);

        UpdateVisualState(navigationView);
    }

    /// <summary>Adjusts the frame and search box margins when a title bar is assigned or removed.</summary>
    /// <param name="d">The navigation view whose title bar changed.</param>
    /// <param name="e">The old and new title bars, either of which may be null.</param>
    private static void OnTitleBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationView navigationView)
        {
            return;
        }

        if (e.NewValue is null && e.OldValue is TitleBar oldValue)
        {
            navigationView.FrameMargin = new(0);
            oldValue.Margin = new(0);

            if (navigationView.AutoSuggestBox?.Margin == autoSuggestBoxMargin)
            {
                navigationView.AutoSuggestBox.SetCurrentValue(MarginProperty, new Thickness(0));
            }

            return;
        }

        if (e.NewValue is not TitleBar titleBar)
        {
            return;
        }

        navigationView.FrameMargin = frameMargin;
        titleBar.Margin = titleBarPaneOpenMargin;

        if (navigationView.AutoSuggestBox?.Margin is not { Bottom: 0, Left: 0, Right: 0, Top: 0 })
        {
            return;
        }

        navigationView.AutoSuggestBox.SetCurrentValue(MarginProperty, autoSuggestBoxMargin);
    }

    /// <summary>Connects a new search box to navigation suggestions and events. Setting it to null detaches the old box.</summary>
    /// <param name="d">The view whose search box changed.</param>
    /// <param name="e">The old and new search boxes, either of which may be null.</param>
    private static void OnAutoSuggestBoxPropertyChangedCallback(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationView navigationView)
        {
            return;
        }

        if (e.NewValue is null && e.OldValue is AutoSuggestBox oldValue)
        {
            oldValue.SuggestionChosen -= navigationView.AutoSuggestBoxOnSuggestionChosen;
            oldValue.QuerySubmitted -= navigationView.AutoSuggestBoxOnQuerySubmitted;
            return;
        }

        if (e.NewValue is not AutoSuggestBox autoSuggestBox)
        {
            return;
        }

        autoSuggestBox.OriginalItemsSource = navigationView._autoSuggestBoxItems;
        autoSuggestBox.SuggestionChosen += navigationView.AutoSuggestBoxOnSuggestionChosen;
        autoSuggestBox.QuerySubmitted += navigationView.AutoSuggestBoxOnQuerySubmitted;

        if (
            navigationView.TitleBar?.Margin != titleBarPaneOpenMargin
            || autoSuggestBox.Margin is not { Bottom: 0, Left: 0, Right: 0, Top: 0 })
        {
            return;
        }

        autoSuggestBox.Margin = autoSuggestBoxMargin;
    }

    /// <summary>Connects a new breadcrumb bar to the active path. Setting it to null removes the old bar's click handler.</summary>
    /// <param name="d">The view whose breadcrumb bar changed.</param>
    /// <param name="e">The old and new breadcrumb bars, either of which may be null.</param>
    private static void OnBreadcrumbBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationView navigationView)
        {
            return;
        }

        if (e.NewValue is null && e.OldValue is BreadcrumbBar oldValue)
        {
            oldValue.ItemClicked -= navigationView.BreadcrumbBarOnItemClicked;
            return;
        }

        if (e.NewValue is not BreadcrumbBar breadcrumbBar)
        {
            return;
        }

        breadcrumbBar.ItemsSource = navigationView._breadcrumbBarItems;
        breadcrumbBar.ItemTemplate ??=
            UiApplication.Current.TryFindResource("NavigationViewItemDataTemplate") as DataTemplate;
        breadcrumbBar.ItemClicked += navigationView.BreadcrumbBarOnItemClicked;
    }

    /// <summary>Applies the template and registers destinations for new entries in the menu.</summary>
    /// <param name="sender">The changed menu collection.</param>
    /// <param name="e">The change containing the new entries, if any.</param>
    private void OnMenuItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is null)
        {
            return;
        }

        UpdateMenuItemsTemplate(e.NewItems);
        AddItemsToDictionaries(e.NewItems);
    }

    /// <summary>Registers and styles new footer menu items using the same rules as the main menu.</summary>
    /// <param name="sender">The changed footer menu collection.</param>
    /// <param name="e">The change containing the new entries, if any.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnFooterMenuItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        OnMenuItems_CollectionChanged(sender, e);
}
