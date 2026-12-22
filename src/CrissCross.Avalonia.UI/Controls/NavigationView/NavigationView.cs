// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Provides a collapsible menu for top-level navigation. The control shows the selected page, keeps a back and forward history, and raises events during navigation.
/// </summary>
[System.Diagnostics.DebuggerDisplay("NavigationView: {_journal}")]
public partial class NavigationView : TemplatedControl, INavigationView
{
    /// <summary>The name of the template part that shows the current page.</summary>
    protected static readonly string TemplateElementNavigationViewContentPresenter =
        "PART_NavigationViewContentPresenter";

    /// <summary>The name of the template part that lists the main menu items.</summary>
    protected static readonly string TemplateElementMenuItemsItemsControl = "PART_MenuItemsItemsControl";

    /// <summary>The name of the template part that lists the footer menu items.</summary>
    protected static readonly string TemplateElementFooterMenuItemsItemsControl =
        "PART_FooterMenuItemsItemsControl";

    /// <summary>The name of the template part for the back button.</summary>
    protected static readonly string TemplateElementBackButton = "PART_BackButton";

    /// <summary>The name of the template part for the button that opens and closes the pane.</summary>
    protected static readonly string TemplateElementToggleButton = "PART_ToggleButton";

    /// <summary>The name of the template part for the symbol button of the auto suggest box.</summary>
    protected static readonly string TemplateElementAutoSuggestBoxSymbolButton =
        "PART_AutoSuggestBoxSymbolButton";

    /// <summary>The navigation history, held as navigation view item identifiers.</summary>
    private readonly List<string> _journal = [with(capacity: 50)];

    /// <summary>Finds a navigation view item by its identifier or target page tag.</summary>
    private readonly Dictionary<
        string,
        INavigationViewItem
    > _pageIdOrTargetTagNavigationViewsDictionary = [];

    /// <summary>Finds a navigation view item by its target page type.</summary>
    private readonly Dictionary<Type, INavigationViewItem> _pageTypeNavigationViewsDictionary = [];

    /// <summary>The main menu items.</summary>
    private readonly ObservableCollection<object> _menuItems = [];

    /// <summary>The footer menu items.</summary>
    private readonly ObservableCollection<object> _footerMenuItems = [];

    /// <summary>The cache for pages created by a page factory.</summary>
    private readonly NavigationCache _cache = new();

    /// <summary>The service provider that creates pages, or <see langword="null"/> if none is set.</summary>
    private IServiceProvider? _serviceProvider;

    /// <summary>The page service that creates pages when no service provider is set.</summary>
    private IPageService? _pageService;

    /// <summary>The position of the current page in the navigation history. The value is -1 before the first navigation.</summary>
    private int _currentIndexInJournal = -1;

    /// <summary>The item whose page is shown, or <see langword="null"/> before the first navigation.</summary>
    private INavigationViewItem? _currentItem;

    /// <summary>The back button from the control template.</summary>
    private global::Avalonia.Controls.Button? _backButton;

    /// <summary>The pane toggle button from the control template.</summary>
    private global::Avalonia.Controls.Button? _toggleButton;

    /// <summary>Initializes static members of the <see cref="NavigationView"/> class.</summary>
    static NavigationView()
    {
        _ = IsPaneOpenProperty.Changed.AddClassHandler<NavigationView>(static (x, e) => x.OnIsPaneOpenChanged(e));
        _ = MenuItemsSourceProperty.Changed.AddClassHandler<NavigationView>(static (x, e) => NavigationViewItem.CopyItems(e.NewValue, x._menuItems));
        _ = FooterMenuItemsSourceProperty.Changed.AddClassHandler<NavigationView>(static (x, e) => NavigationViewItem.CopyItems(e.NewValue, x._footerMenuItems));
        _ = global::Avalonia.Controls.Button.ClickEvent.AddClassHandler<NavigationView>(static (x, e) => x.OnItemClick(e));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationView"/> class.</summary>
    public NavigationView()
    {
        _menuItems.CollectionChanged += OnMenuItemsCollectionChanged;
        _footerMenuItems.CollectionChanged += OnMenuItemsCollectionChanged;
    }

    /// <inheritdoc/>
    public void SetPageService(IPageService pageService) => _pageService = pageService;

    /// <inheritdoc/>
    public void SetServiceProvider(IServiceProvider serviceProvider) =>
        _serviceProvider = serviceProvider;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(Type pageType) => Navigate(pageType, null);

    /// <inheritdoc />
    public virtual bool Navigate(Type pageType, object? dataContext) => !_pageTypeNavigationViewsDictionary.TryGetValue(pageType, out var navigationViewItem)
        ? TryToNavigateWithoutINavigationViewItem(pageType, dataContext)
        : NavigateInternal(navigationViewItem, dataContext);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(string pageIdOrTargetTag) => Navigate(pageIdOrTargetTag, null);

    /// <inheritdoc />
    public virtual bool Navigate(string pageIdOrTargetTag, object? dataContext) =>
        _pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(pageIdOrTargetTag, out var navigationViewItem)
        && NavigateInternal(navigationViewItem, dataContext);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool NavigateWithHierarchy(Type pageType) => NavigateWithHierarchy(pageType, null);

    /// <inheritdoc />
    public virtual bool NavigateWithHierarchy(Type pageType, object? dataContext) => Navigate(pageType, dataContext);

    /// <inheritdoc/>
    public virtual bool ReplaceContent(Type? pageTypeToEmbed)
    {
        if (pageTypeToEmbed is null)
        {
            return false;
        }

        if (_serviceProvider is not null)
        {
            UpdateContent(_serviceProvider.GetService(pageTypeToEmbed));
            return true;
        }

        if (_pageService is null)
        {
            return false;
        }

        UpdateContent(_pageService.GetPage(pageTypeToEmbed));
        return true;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ReplaceContent(Control pageInstanceToEmbed) => ReplaceContent(pageInstanceToEmbed, null);

    /// <inheritdoc />
    public virtual bool ReplaceContent(Control pageInstanceToEmbed, object? dataContext)
    {
        UpdateContent(pageInstanceToEmbed, dataContext);
        return true;
    }

    /// <inheritdoc/>
    public virtual bool GoForward() => NavigationJournal.TryMoveForward(_journal, _currentIndexInJournal, out var nextIndex, out var itemId)
            && itemId is not null
            && _pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(itemId, out var navigationViewItem)
            && NavigateInternal(navigationViewItem, isJournalNavigation: true, journalIndex: nextIndex);

    /// <inheritdoc/>
    public virtual bool GoBack()
    {
        if (
            !NavigationJournal.TryMoveBack(
                _journal,
                _currentIndexInJournal,
                out var nextIndex,
                out var itemId) || itemId is null)
        {
            return false;
        }

        RaiseEvent(new(BackRequestedEvent));
        return _pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(
                itemId,
                out var navigationViewItem)
            && NavigateInternal(
                navigationViewItem,
                isJournalNavigation: true,
                journalIndex: nextIndex);
    }

    /// <inheritdoc/>
    public virtual void ClearJournal()
    {
        NavigationJournal.Clear(_journal, ref _currentIndexInJournal);
        _cache.Clear();
        IsBackEnabled = CanGoBack;
    }

    /// <summary>Raises the item invoked event, opens or closes the item's children, and navigates to its page if it has one.</summary>
    /// <param name="navigationViewItem">The item that the user clicked.</param>
    internal void OnNavigationViewItemClick(NavigationViewItem navigationViewItem)
    {
        RaiseEvent(new(ItemInvokedEvent));
        if (navigationViewItem.HasMenuItems)
        {
            navigationViewItem.SetCurrentValue(NavigationViewItem.IsExpandedProperty, !navigationViewItem.IsExpanded);
        }

        if (navigationViewItem.TargetPageType is null)
        {
            return;
        }

        _ = NavigateInternal(navigationViewItem);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ArgumentExceptionHelper.ThrowIfNull(e);

        _backButton?.Click -= OnBackButtonClick;
        _toggleButton?.Click -= OnToggleButtonClick;
        _backButton = e.NameScope.Find<global::Avalonia.Controls.Button>(TemplateElementBackButton);
        _toggleButton = e.NameScope.Find<global::Avalonia.Controls.Button>(TemplateElementToggleButton);
        _backButton?.Click += OnBackButtonClick;
        _toggleButton?.Click += OnToggleButtonClick;

        AddItemsToDictionaries();
    }

    /// <summary>Navigates back when the user clicks the back button.</summary>
    /// <param name="sender">The button that raised the event.</param>
    /// <param name="e">The click event data.</param>
    protected virtual void OnBackButtonClick(object? sender, RoutedEventArgs e) => GoBack();

    /// <summary>Opens or closes the pane when the user clicks the toggle button.</summary>
    /// <param name="sender">The button that raised the event.</param>
    /// <param name="e">The click event data.</param>
    protected virtual void OnToggleButtonClick(object? sender, RoutedEventArgs e) =>
        SetCurrentValue(IsPaneOpenProperty, !IsPaneOpen);

    /// <summary>Raises the pane opened or pane closed event when <see cref="IsPaneOpen"/> changes.</summary>
    /// <param name="e">The property change data. The new value states whether the pane is open.</param>
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is <see langword="null"/>.</exception>
    protected virtual void OnIsPaneOpenChanged(AvaloniaPropertyChangedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        var isOpen = (bool)e.NewValue!;
        RaiseEvent(new(isOpen ? PaneOpenedEvent : PaneClosedEvent));
    }

    /// <summary>Registers the main and footer menu items so that navigation can find them.</summary>
    protected virtual void AddItemsToDictionaries()
    {
        AddItemsToDictionaries(MenuItems);
        AddItemsToDictionaries(FooterMenuItems);
    }

    /// <summary>Registers each navigation view item in a list, and its child items, by identifier, target page tag and target page type.</summary>
    /// <param name="list">The items to register. The method skips other item types, keeps the first item for each key, and does nothing if the list is <see langword="null"/>.</param>
    protected virtual void AddItemsToDictionaries(IEnumerable? list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var item in list)
        {
            if (item is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(
                    singleNavigationViewItem.Id,
                    singleNavigationViewItem);

            if (
                !string.IsNullOrEmpty(singleNavigationViewItem.TargetPageTag)
                && !_pageIdOrTargetTagNavigationViewsDictionary.ContainsKey(
                    singleNavigationViewItem.TargetPageTag))
            {
                _pageIdOrTargetTagNavigationViewsDictionary.Add(
                    singleNavigationViewItem.TargetPageTag,
                    singleNavigationViewItem);
            }

            if (
                singleNavigationViewItem.TargetPageType is not null
                && !_pageTypeNavigationViewsDictionary.ContainsKey(
                    singleNavigationViewItem.TargetPageType))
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

    /// <summary>Navigates to a page type that has no menu item, and registers a new item for it after a successful navigation.</summary>
    /// <param name="pageType">The page type to show.</param>
    /// <param name="dataContext">The data context for the page, or <see langword="null"/> to leave it unchanged.</param>
    /// <returns><see langword="true"/> if the navigation succeeds; otherwise, <see langword="false"/>.</returns>
    private bool TryToNavigateWithoutINavigationViewItem(Type pageType, object? dataContext = null)
    {
        var navigationViewItem = new NavigationViewItem(pageType);

        if (!NavigateInternal(navigationViewItem, dataContext))
        {
            return false;
        }

        _pageTypeNavigationViewsDictionary.Add(pageType, navigationViewItem);
        _pageIdOrTargetTagNavigationViewsDictionary.Add(navigationViewItem.Id, navigationViewItem);

        return true;
    }

    /// <summary>Creates the page for an item, raises the navigation events, shows the page and updates the history.</summary>
    /// <param name="viewItem">The item to navigate to.</param>
    /// <param name="dataContext">The data context for the page, or <see langword="null"/> to leave it unchanged.</param>
    /// <param name="isJournalNavigation"><see langword="true"/> for a back or forward move through the history.</param>
    /// <param name="journalIndex">The history position to move to. Used only for a back or forward move.</param>
    /// <returns><see langword="true"/> if the navigation succeeds; <see langword="false"/> if a handler cancels it or the item is already current.</returns>
    private bool NavigateInternal(
        INavigationViewItem viewItem,
        object? dataContext = null,
        bool isJournalNavigation = false,
        int journalIndex = -1)
    {
        if (_currentItem == viewItem)
        {
            return false;
        }

        var pageInstance = GetNavigationItemInstance(viewItem);

        var navigatingArgs = new NavigatingCancelEventArgs(NavigatingEvent, this) { Page = pageInstance, };
        RaiseEvent(navigatingArgs);

        if (navigatingArgs.Cancel)
        {
            return false;
        }

        var navigatedArgs = new NavigatedEventArgs(NavigatedEvent, this) { Page = pageInstance };
        RaiseEvent(navigatedArgs);

        UpdateContent(pageInstance, dataContext);

        AddToJournal(viewItem, isJournalNavigation, journalIndex);

        SetCurrentItem(viewItem);
        return true;
    }

    /// <summary>Marks an item as current, and selects it if it is in the menu.</summary>
    /// <param name="viewItem">The item whose page is shown.</param>
    private void SetCurrentItem(INavigationViewItem viewItem)
    {
        _currentItem?.Deactivate(this);
        _currentItem = viewItem;
        viewItem.Activate(this);
        if (!viewItem.IsMenuElement || SelectedItem == viewItem)
        {
            return;
        }

        SelectedItem = viewItem;
        RaiseEvent(new(SelectionChangedEvent));
    }

    /// <summary>Handles a click on one of this control's menu items.</summary>
    /// <param name="e">The click event data.</param>
    private void OnItemClick(RoutedEventArgs e)
    {
        if (e.Source is not NavigationViewItem item || !ReferenceEquals(item.FindAncestorOfType<NavigationView>(), this))
        {
            return;
        }

        // Child items may have been added to an item after it joined the menu.
        AddItemsToDictionaries();
        if (!item.IsMenuElement)
        {
            return;
        }

        OnNavigationViewItemClick(item);
    }

    /// <summary>Updates the navigation history and <see cref="IsBackEnabled"/> after a navigation.</summary>
    /// <param name="viewItem">The item that was navigated to.</param>
    /// <param name="isJournalNavigation"><see langword="true"/> to move to an existing history entry; <see langword="false"/> to record a new entry.</param>
    /// <param name="journalIndex">The history position to move to. Used only for a move to an existing entry.</param>
    private void AddToJournal(
        INavigationViewItem viewItem,
        bool isJournalNavigation,
        int journalIndex)
    {
        if (isJournalNavigation)
        {
            _currentIndexInJournal = journalIndex;
        }
        else
        {
            NavigationJournal.Record(_journal, ref _currentIndexInJournal, viewItem.Id);
        }

        IsBackEnabled = CanGoBack;
    }

    /// <summary>Gets the page instance for an item from the service provider, the page service or the page factory, in that order.</summary>
    /// <param name="viewItem">The item that names the target page.</param>
    /// <returns>The page instance.</returns>
    /// <exception cref="ArgumentNullException">The target page type of the item is <see langword="null"/>, or the page factory returns <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The service provider or page service returns <see langword="null"/>, or there is no way to create the page.</exception>
    private object GetNavigationItemInstance(INavigationViewItem viewItem)
    {
        ArgumentExceptionHelper.ThrowIfNull(viewItem.TargetPageType);

        if (_serviceProvider is not null)
        {
            return _serviceProvider.GetService(viewItem.TargetPageType)
                ?? throw new InvalidOperationException(
                    $"GetService returned null for {viewItem.TargetPageType}");
        }

        if (_pageService is not null)
        {
            return _pageService.GetPage(viewItem.TargetPageType)
                ?? throw new InvalidOperationException(
                    $"GetPage returned null for {viewItem.TargetPageType}");
        }

        if (viewItem.TargetPageFactory is null)
        {
            throw new InvalidOperationException(
                $"No page service or AOT-safe page factory is configured for {viewItem.TargetPageType}.");
        }

        return _cache.Remember(
                viewItem.TargetPageType,
                viewItem.NavigationCacheMode,
                viewItem.TargetPageFactory)
            ?? throw new ArgumentNullException(
                $"Unable to create instance of {viewItem.TargetPageType}");
    }

    /// <summary>Shows new content, and sets its data context if one is given and the content is a control.</summary>
    /// <param name="content">The content to show. The value may be <see langword="null"/>.</param>
    /// <param name="dataContext">The data context for the content, or <see langword="null"/> to leave it unchanged.</param>
    private void UpdateContent(object? content, object? dataContext = null)
    {
        if (dataContext is not null && content is Control control)
        {
            control.DataContext = dataContext;
        }

        Content = content;
    }

    /// <summary>Registers the menu items again when a menu item collection changes.</summary>
    /// <param name="sender">The collection that changed.</param>
    /// <param name="e">The collection change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMenuItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => AddItemsToDictionaries();
}
