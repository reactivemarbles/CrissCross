// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a container that enables navigation of app content. It has a header, a view for the main
/// content, and a menu pane for navigation commands.</summary>
[ToolboxItem(true)]
[System.Drawing.ToolboxBitmap(typeof(NavigationView), "NavigationView.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class NavigationView : System.Windows.Controls.Control, INavigationView
{
    /// <summary>The header content property.</summary>
    public static readonly DependencyProperty HeaderContentProperty = DependencyProperty.RegisterAttached(
        "HeaderContent",
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null));

    /// <summary>Provides the titleBarPaneOpenMargin member.</summary>
    private static readonly Thickness titleBarPaneOpenMargin = new(35, 0, 0, 0);

    /// <summary>Provides the titleBarPaneCompactMargin member.</summary>
    private static readonly Thickness titleBarPaneCompactMargin = new(55, 0, 0, 0);

    /// <summary>Provides the autoSuggestBoxMargin member.</summary>
    private static readonly Thickness autoSuggestBoxMargin = new(8, 8, 8, 16);

    /// <summary>Provides the frameMargin member.</summary>
    private static readonly Thickness frameMargin = new(0, 50, 0, 0);

    /// <summary>Provides the MenuItemsPropertyKey member.</summary>
    private static readonly DependencyPropertyKey MenuItemsPropertyKey;

    /// <summary>Provides the FooterMenuItemsPropertyKey member.</summary>
    private static readonly DependencyPropertyKey FooterMenuItemsPropertyKey;

    /// <summary>The page identifier or target tag navigation views dictionary.</summary>
    private readonly Dictionary<string, INavigationViewItem> _pageIdOrTargetTagNavigationViewsDictionary = [];

    /// <summary>The page type navigation views dictionary.</summary>
    private readonly Dictionary<Type, INavigationViewItem> _pageTypeNavigationViewsDictionary = [];

    /// <summary>Stores the _autoSuggestBoxItems value.</summary>
    private readonly ObservableCollection<string> _autoSuggestBoxItems = [];

    /// <summary>Stores the _breadcrumbBarItems value.</summary>
    private readonly ObservableCollection<NavigationViewBreadcrumbItem> _breadcrumbBarItems = [];

    /// <summary>Initializes static members of the <see cref="NavigationView"/> class.</summary>
    static NavigationView()
    {
        MenuItemsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(MenuItems),
            typeof(ObservableCollection<object>),
            typeof(NavigationView),
            new(null));
        MenuItemsProperty = MenuItemsPropertyKey.DependencyProperty;

        FooterMenuItemsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(FooterMenuItems),
            typeof(ObservableCollection<object>),
            typeof(NavigationView),
            new(null));
        FooterMenuItemsProperty = FooterMenuItemsPropertyKey.DependencyProperty;

        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(NavigationView),
            new FrameworkPropertyMetadata(typeof(NavigationView)));
        MarginProperty.OverrideMetadata(
            typeof(NavigationView),
            new FrameworkPropertyMetadata(new Thickness(0, 0, 0, 0)));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationView"/> class.</summary>
    public NavigationView()
    {
        NavigationParent = this;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        SizeChanged += OnSizeChanged;

        // Initialize MenuItems collection
        var menuItems = new ObservableCollection<object>();
        menuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        SetValue(MenuItemsPropertyKey, menuItems);

        var footerMenuItems = new ObservableCollection<object>();
        footerMenuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        SetValue(FooterMenuItemsPropertyKey, footerMenuItems);
    }

    /// <inheritdoc/>
    public INavigationViewItem? SelectedItem { get; protected set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Gets the content of the header.</summary>
    /// <param name="target">The target.</param>
    /// <returns>An object.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static object? GetHeaderContent(FrameworkElement target) => target?.GetValue(HeaderContentProperty);

    /// <summary>Sets the content of the header.</summary>
    /// <param name="target">The target.</param>
    /// <param name="headerContent">Content of the header.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetHeaderContent(FrameworkElement target, object headerContent) =>
        target?.SetValue(HeaderContentProperty, headerContent);

    ////internal void ToggleAllExpands()
    ////    // TODO: When shift clicked on navigationviewitem
    /// <summary>Provides the OnNavigationViewItemClick member.</summary>
    /// <param name="navigationViewItem">The navigationViewItem value.</param>
    internal void OnNavigationViewItemClick(NavigationViewItem navigationViewItem)
    {
        OnItemInvoked();

        _ = NavigateInternal(navigationViewItem);
    }

    /// <summary>Updates the state of the visual.</summary>
    /// <param name="navigationView">The navigation view.</param>
    protected static void UpdateVisualState(NavigationView navigationView)
    {
        // Skip display modes that don't have multiple states
        if (
            navigationView is null
            || navigationView.PaneDisplayMode
                is NavigationViewPaneDisplayMode.LeftFluent
                    or NavigationViewPaneDisplayMode.Top
                    or NavigationViewPaneDisplayMode.Bottom)
        {
            return;
        }

        _ = VisualStateManager.GoToState(navigationView, navigationView.IsPaneOpen ? "PaneOpen" : "PaneCompact", true);
    }

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        _navigationStack.CollectionChanged += NavigationStackOnCollectionChanged;

        InvalidateArrange();
        InvalidateVisual();
        UpdateLayout();

        UpdateAutoSuggestBoxSuggestions();

        AddItemsToDictionaries();
    }

    /// <summary>This virtual method is called when this element is detached form a loaded tree.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnUnloaded(object sender, RoutedEventArgs e)
    {
        // Do not remove Loaded handler so re-load works after reattachment
        Unloaded -= OnUnloaded;
        SizeChanged -= OnSizeChanged;

        _navigationStack.CollectionChanged -= NavigationStackOnCollectionChanged;

        if (MenuItems is ObservableCollection<object> mi)
        {
            mi.CollectionChanged -= OnMenuItems_CollectionChanged;
        }

        if (FooterMenuItems is ObservableCollection<object> fmi)
        {
            fmi.CollectionChanged -= OnMenuItems_CollectionChanged;
        }

        _pageIdOrTargetTagNavigationViewsDictionary.Clear();
        _pageTypeNavigationViewsDictionary.Clear();

        ClearJournal();

        if (AutoSuggestBox is not null)
        {
            AutoSuggestBox.SuggestionChosen -= AutoSuggestBoxOnSuggestionChosen;
            AutoSuggestBox.QuerySubmitted -= AutoSuggestBoxOnQuerySubmitted;
        }

        if (Header is BreadcrumbBar breadcrumbBar)
        {
            breadcrumbBar.ItemClicked -= BreadcrumbBarOnItemClicked;
        }

        if (ToggleButton is not null)
        {
            ToggleButton.Click -= OnToggleButtonClick;
        }

        if (BackButton is not null)
        {
            BackButton.Click -= OnToggleButtonClick;
        }

        if (AutoSuggestBoxSymbolButton is null)
        {
            return;
        }

        AutoSuggestBoxSymbolButton.Click -= AutoSuggestBoxSymbolButtonOnClick;
    }

    /// <summary>Invoked when an unhandled <see cref="E:System.Windows.Input.Mouse.MouseDown" />Ã¯Â¿Â½attached event reaches
    /// an element in its route that is derived from this class. Implement this method to add class handling for this
    /// event.</summary>
    /// <param name="e">The <see cref="T:System.Windows.Input.MouseButtonEventArgs" /> that contains the event data.
    /// This event data reports details about the mouse button that was pressed and the handled state.</param>
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        // Back button
        if (e?.ChangedButton is MouseButton.XButton1)
        {
            _ = GoBack();
            e.Handled = true;
        }

        base.OnMouseDown(e);
    }

    /// <summary>This virtual method is called when ActualWidth or ActualHeight (or both) changed.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="SizeChangedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        // TODO: Update reveal
    }

    /// <summary>This virtual method is called when <see cref="BackButton" /> is clicked.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnBackButtonClick(object sender, RoutedEventArgs e) => GoBack();

    /// <summary>This virtual method is called when <see cref="ToggleButton" /> is clicked.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnToggleButtonClick(object sender, RoutedEventArgs e) => IsPaneOpen = !IsPaneOpen;

    /// <summary>This virtual method is called when <see cref="AutoSuggestBoxSymbolButton" /> is clicked.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
    protected virtual void AutoSuggestBoxSymbolButtonOnClick(object sender, RoutedEventArgs e)
    {
        IsPaneOpen = !IsPaneOpen;
        AutoSuggestBox?.Focus();
    }

    /// <summary>This virtual method is called when <see cref="PaneDisplayMode"/> is changed.</summary>
    /// <exception cref="ArgumentOutOfRangeException">An argument is outside its allowed range.</exception>
    protected virtual void OnPaneDisplayModeChanged()
    {
        if (PaneDisplayMode == NavigationViewPaneDisplayMode.LeftFluent)
        {
            IsBackButtonVisible = NavigationViewBackButtonVisible.Collapsed;
            IsPaneToggleVisible = false;
            return;
        }

        if (PaneDisplayMode is NavigationViewPaneDisplayMode.Left
            or NavigationViewPaneDisplayMode.LeftMinimal
            or NavigationViewPaneDisplayMode.Top
            or NavigationViewPaneDisplayMode.Bottom)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(PaneDisplayMode), PaneDisplayMode, null);
    }

    /// <summary>This virtual method is called when <see cref="ItemTemplate"/> is changed.</summary>
    protected virtual void OnItemTemplateChanged() => UpdateMenuItemsTemplate();

    /// <summary>Breadcrumbs the bar on item clicked.</summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="BreadcrumbBarItemClickedEventArgs"/> instance containing the event data.</param>
    protected virtual void BreadcrumbBarOnItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs e)
    {
        if (e?.Item is not NavigationViewBreadcrumbItem item)
        {
            return;
        }

        _ = Navigate(item.PageId);
    }

    /// <summary>Adds the items to dictionaries.</summary>
    /// <param name="list">The list.</param>
    protected virtual void AddItemsToDictionaries(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(singleNavigationViewItem.Id, singleNavigationViewItem);

            _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(
                    singleNavigationViewItem.TargetPageTag,
                    singleNavigationViewItem);

            if (
                singleNavigationViewItem.TargetPageType is not null
                && !_pageTypeNavigationViewsDictionary.ContainsKey(singleNavigationViewItem.TargetPageType))
            {
                _pageTypeNavigationViewsDictionary.Add(
                    singleNavigationViewItem.TargetPageType,
                    singleNavigationViewItem);
            }

            singleNavigationViewItem.IsMenuElement = true;

            if (singleNavigationViewItem.HasMenuItems)
            {
                AddItemsToDictionaries(singleNavigationViewItem.MenuItems);
            }
        }
    }

    /// <summary>Adds the items to dictionaries.</summary>
    protected virtual void AddItemsToDictionaries()
    {
        AddItemsToDictionaries(MenuItems);
        AddItemsToDictionaries(FooterMenuItems);
    }

    /// <summary>Adds the items to automatic suggest box items.</summary>
    /// <param name="list">The list.</param>
    protected virtual void AddItemsToAutoSuggestBoxItems(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            if (
                singleNavigationViewItem is { Content: string content, TargetPageType: { } }
                && !string.IsNullOrWhiteSpace(content))
            {
                _autoSuggestBoxItems.Add(content);
            }

            if (singleNavigationViewItem.HasMenuItems)
            {
                AddItemsToAutoSuggestBoxItems(singleNavigationViewItem.MenuItems);
            }
        }
    }

    /// <summary>Adds the items to automatic suggest box items.</summary>
    protected virtual void AddItemsToAutoSuggestBoxItems()
    {
        AddItemsToAutoSuggestBoxItems(MenuItems);
        AddItemsToAutoSuggestBoxItems(FooterMenuItems);
    }

    /// <summary>Navigates to menu item from automatic suggest box.</summary>
    /// <param name="list">The list.</param>
    /// <param name="selectedSuggestBoxItem">The selected suggest box item.</param>
    /// <returns>A bool.</returns>
    protected virtual bool NavigateToMenuItemFromAutoSuggestBox(IEnumerable list, string selectedSuggestBoxItem)
    {
        if (list is null)
        {
            return false;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            if (singleNavigationViewItem.Content is string content && content == selectedSuggestBoxItem)
            {
                _ = NavigateInternal(singleNavigationViewItem);
                singleNavigationViewItem.BringIntoView();
                _ = singleNavigationViewItem.Focus(); // TODO: Element or content?

                return true;
            }

            if (NavigateToMenuItemFromAutoSuggestBox(singleNavigationViewItem.MenuItems, selectedSuggestBoxItem))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Updates the menu items template.</summary>
    /// <param name="list">The list.</param>
    protected virtual void UpdateMenuItemsTemplate(IList list)
    {
        if (list is null)
        {
            return;
        }

        for (var i = 0; i < list.Count; i++)
        {
            var singleMenuItem = list[i];

            if (singleMenuItem is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            if (ItemTemplate is not null && singleNavigationViewItem.Template != ItemTemplate)
            {
                singleNavigationViewItem.Template = ItemTemplate;
            }
        }
    }

    /// <summary>Updates the menu items template.</summary>
    protected virtual void UpdateMenuItemsTemplate()
    {
        UpdateMenuItemsTemplate(MenuItems);
        UpdateMenuItemsTemplate(FooterMenuItems);
    }

    /// <summary>Closes the navigation view item menus.</summary>
    protected virtual void CloseNavigationViewItemMenus()
    {
        if (_journal.Count == 0 || IsPaneOpen)
        {
            return;
        }

        DeactivateMenuItems(MenuItems);
        DeactivateMenuItems(FooterMenuItems);

        var currentItem = _pageIdOrTargetTagNavigationViewsDictionary[_journal[^1]];
        if (currentItem.NavigationViewItemParent is null)
        {
            currentItem.Activate(this);
            return;
        }

        currentItem.Deactivate(this);
        currentItem.NavigationViewItemParent?.Activate(this);
    }

    /// <summary>Deactivates the menu items.</summary>
    /// <param name="list">The list.</param>
    protected void DeactivateMenuItems(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var item in list)
        {
            if (item is NavigationViewItem singleNavigationViewItem)
            {
                singleNavigationViewItem.Deactivate(this);
            }
        }
    }

    /// <summary>Provides the OnLoaded member.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // ensure handlers are attached when reloaded
        Unloaded -= OnUnloaded;
        Unloaded += OnUnloaded;
        SizeChanged -= OnSizeChanged;
        SizeChanged += OnSizeChanged;
        if (MenuItems is ObservableCollection<object> mi)
        {
            mi.CollectionChanged -= OnMenuItems_CollectionChanged;
            mi.CollectionChanged += OnMenuItems_CollectionChanged;
        }

        if (FooterMenuItems is ObservableCollection<object> fmi)
        {
            fmi.CollectionChanged -= OnMenuItems_CollectionChanged;
            fmi.CollectionChanged += OnMenuItems_CollectionChanged;
        }

        UpdateVisualState((NavigationView)sender);
    }

    /// <summary>Provides the UpdateAutoSuggestBoxSuggestions member.</summary>
    private void UpdateAutoSuggestBoxSuggestions()
    {
        if (AutoSuggestBox is null)
        {
            return;
        }

        _autoSuggestBoxItems.Clear();

        AddItemsToAutoSuggestBoxItems();
    }

    /// <summary>Navigate to the page after its name is selected in <see cref="AutoSuggestBox"/>.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    private void AutoSuggestBoxOnSuggestionChosen(object? sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if (sender is not AutoSuggestBox autoSuggestBox || autoSuggestBox.IsSuggestionListOpen)
        {
            return;
        }

        if (args.SelectedItem is not string selectedSuggestBoxItem)
        {
            return;
        }

        if (NavigateToMenuItemFromAutoSuggestBox(MenuItems, selectedSuggestBoxItem))
        {
            return;
        }

        _ = NavigateToMenuItemFromAutoSuggestBox(FooterMenuItems, selectedSuggestBoxItem);
    }

    /// <summary>Provides the AutoSuggestBoxOnQuerySubmitted member.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    private void AutoSuggestBoxOnQuerySubmitted(object? sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        var suggestions = new List<string>();
        var querySplit = args.QueryText.Split(' ');

        foreach (var item in _autoSuggestBoxItems)
        {
            var isMatch = true;

            foreach (var queryToken in querySplit)
            {
                if (item.IndexOf(queryToken, StringComparison.CurrentCultureIgnoreCase) < 0)
                {
                    isMatch = false;
                }
            }

            if (isMatch)
            {
                suggestions.Add(item);
            }
        }

        if (suggestions.Count == 0)
        {
            return;
        }

        var element = suggestions[0];

        if (NavigateToMenuItemFromAutoSuggestBox(MenuItems, element))
        {
            return;
        }

        _ = NavigateToMenuItemFromAutoSuggestBox(FooterMenuItems, element);
    }

    /// <summary>Provides the NavigationStackOnCollectionChanged member.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is outside its allowed range.</exception>
    [DebuggerStepThrough]
    private void NavigationStackOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add)
        {
            _breadcrumbBarItems.Add(new((INavigationViewItem)e.NewItems![0]!));
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Remove)
        {
            _breadcrumbBarItems.RemoveAt(e.OldStartingIndex);
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Replace)
        {
            _breadcrumbBarItems[0] = new((INavigationViewItem)e.NewItems![0]!);
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Move)
        {
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            _breadcrumbBarItems.Clear();
            return;
        }

        throw new ArgumentOutOfRangeException();
    }
}
