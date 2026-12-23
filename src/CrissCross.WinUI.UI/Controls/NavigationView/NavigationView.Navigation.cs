// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Resolves destinations and manages the navigation journal and breadcrumb trail.</summary>
public partial class NavigationView
{
    /// <summary>The identifiers of visited items in journal order.</summary>
    private readonly List<string> _journal = [with(capacity: 50)];

    /// <summary>The active path shown in the breadcrumb trail.</summary>
    private readonly ObservableCollection<INavigationViewItem> _navigationStack = [];

    /// <summary>Reuses page instances when no service creates them and the item permits caching.</summary>
    private readonly NavigationCache _cache = new();

    /// <summary>Saves breadcrumb paths for destinations that may be revisited through the journal.</summary>
    private readonly Dictionary<INavigationViewItem, List<INavigationViewItem[]>> _complexNavigationStackHistory = [];

    /// <summary>The first service consulted to resolve a destination page.</summary>
    private IServiceProvider? _serviceProvider;

    /// <summary>The page loader used when there is no service provider.</summary>
    private IPageService? _pageService;

    /// <summary>The zero-based position of the current journal entry, or -1 if the journal is empty.</summary>
    private int _currentIndexInJournal = -1;

    /// <inheritdoc />
    public bool CanGoBack => NavigationJournal.CanGoBack(_journal, _currentIndexInJournal);

    /// <inheritdoc />
    public bool CanGoForward => NavigationJournal.CanGoForward(_journal, _currentIndexInJournal);

    /// <inheritdoc />
    public void SetPageService(IPageService pageService) => _pageService = pageService;

    /// <inheritdoc />
    public void SetServiceProvider(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(Type pageType) => Navigate(pageType, null);

    /// <inheritdoc />
    public virtual bool Navigate(Type pageType, object? dataContext) => !_pageTypeNavigationViewsDictionary.TryGetValue(pageType, out var navigationViewItem)
        ? TryToNavigateWithoutINavigationViewItem(pageType, false, dataContext)
        : NavigateInternal(navigationViewItem, dataContext);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(string pageIdOrTargetTag) => Navigate(pageIdOrTargetTag, null);

    /// <inheritdoc />
    public virtual bool Navigate(string pageIdOrTargetTag, object? dataContext) =>
        _pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(pageIdOrTargetTag, out var navigationViewItem)
        && NavigateInternal(navigationViewItem, dataContext);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool NavigateWithHierarchy(Type pageType) => NavigateWithHierarchy(pageType, null);

    /// <inheritdoc />
    public virtual bool NavigateWithHierarchy(Type pageType, object? dataContext) => !_pageTypeNavigationViewsDictionary.TryGetValue(pageType, out var navigationViewItem)
        ? TryToNavigateWithoutINavigationViewItem(pageType, true, dataContext)
        : NavigateInternal(navigationViewItem, dataContext, true);

    /// <inheritdoc />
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

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ReplaceContent(UIElement pageInstanceToEmbed) => ReplaceContent(pageInstanceToEmbed, null);

    /// <inheritdoc />
    public virtual bool ReplaceContent(UIElement pageInstanceToEmbed, object? dataContext)
    {
        UpdateContent(pageInstanceToEmbed, dataContext);

        return true;
    }

    /// <inheritdoc />
    public virtual bool GoForward() => NavigationJournal.TryMoveForward(_journal, _currentIndexInJournal, out var nextIndex, out var itemId)
            && itemId is not null
            && _pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(itemId, out var navigationViewItem)
            && NavigateInternal(navigationViewItem, null, false, false, true, nextIndex);

    /// <inheritdoc />
    public virtual bool GoBack()
    {
        if (!NavigationJournal.TryMoveBack(_journal, _currentIndexInJournal, out var nextIndex, out var itemId)
            || itemId is null
            || !_pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(itemId, out var navigationViewItem))
        {
            return false;
        }

        OnBackRequested();
        return NavigateInternal(navigationViewItem, null, false, true, true, nextIndex);
    }

    /// <inheritdoc />
    public virtual void ClearJournal()
    {
        NavigationJournal.Clear(_journal, ref _currentIndexInJournal);
        _complexNavigationStackHistory.Clear();
        IsBackEnabled = false;
    }

    /// <summary>Uses the page's attached header as the item's label if one is set.</summary>
    /// <param name="viewItem">The navigation item to relabel.</param>
    /// <param name="pageInstance">The page that may expose an attached header.</param>
    private static void ApplyAttachedProperties(INavigationViewItem viewItem, object pageInstance)
    {
        if (
            pageInstance is not FrameworkElement frameworkElement
            || GetHeaderContent(frameworkElement) is not { } headerContent)
        {
            return;
        }

        viewItem.Content = headerContent;
    }

    /// <summary>Creates an item for a page that has no registered destination.</summary>
    /// <param name="pageType">The destination page type.</param>
    /// <param name="addToNavigationStack">True to extend the active breadcrumb trail; false to switch its root.</param>
    /// <param name="dataContext">The optional data context to give the page.</param>
    /// <returns>True if navigation succeeds and the new item is registered; otherwise, false.</returns>
    private bool TryToNavigateWithoutINavigationViewItem(Type pageType, bool addToNavigationStack, object? dataContext)
    {
        var navigationViewItem = new NavigationViewItem(pageType);

        if (!NavigateInternal(navigationViewItem, dataContext, addToNavigationStack))
        {
            return false;
        }

        // A handler of the navigation events may have registered the type already.
        _ = _pageTypeNavigationViewsDictionary.TryAdd(pageType, navigationViewItem);
        _pageIdOrTargetTagNavigationViewsDictionary[navigationViewItem.Id] = navigationViewItem;

        return true;
    }

    /// <summary>Opens a destination unless navigation is cancelled or repeats the current item outside the journal.</summary>
    /// <param name="viewItem">The item that identifies the destination page.</param>
    /// <param name="dataContext">The optional data context to give a page that supports it.</param>
    /// <param name="addToNavigationStack">True to extend the breadcrumb trail; false to switch its root.</param>
    /// <param name="isBackwardsNavigated">True to restore a saved trail when revisiting an earlier destination.</param>
    /// <param name="isJournalNavigation">True to move the journal index rather than add a new entry.</param>
    /// <param name="journalIndex">The destination's index when moving within the journal.</param>
    /// <returns>True if the destination was accepted or an existing journal entry was selected; otherwise, false.</returns>
    private bool NavigateInternal(
        INavigationViewItem viewItem,
        object? dataContext = null,
        bool addToNavigationStack = false,
        bool isBackwardsNavigated = false,
        bool isJournalNavigation = false,
        int journalIndex = -1)
    {
        if (_navigationStack.Count > 0 && _navigationStack[^1] == viewItem)
        {
            return isJournalNavigation && SelectJournalEntry(viewItem, journalIndex);
        }

        if (viewItem.TargetPageType is not { } pageType)
        {
            return viewItem is NavigationViewItem item && TryNavigateToViewModel(item);
        }

        var pageInstance = GetNavigationItemInstance(pageType, viewItem.NavigationCacheMode);

        if (OnNavigating(pageInstance))
        {
            Debug.WriteLineIf(EnableDebugMessages, "Navigation canceled");
            return false;
        }

        Debug.WriteLineIf(
            EnableDebugMessages,
            $"DEBUG | {viewItem.Id} - "
                + $"{(string.IsNullOrEmpty(viewItem.TargetPageTag) ? "NO_TAG" : viewItem.TargetPageTag)} - "
                + $"{viewItem.TargetPageType} | NAVIGATED");

        ApplyAttachedProperties(viewItem, pageInstance);
        UpdateContent(pageInstance, dataContext);
        OnNavigated(pageInstance);

        AddToNavigationStack(viewItem, addToNavigationStack, isBackwardsNavigated);
        AddToJournal(viewItem, isJournalNavigation, journalIndex);
        QueueViewModelSelection(pageInstance);

        SelectNavigationStackRoot();
        return true;
    }

    /// <summary>Selects the menu item at the start of the breadcrumb path.</summary>
    private void SelectNavigationStackRoot()
    {
        if (_navigationStack.Count == 0 || SelectedItem == _navigationStack[0] || !_navigationStack[0].IsMenuElement)
        {
            return;
        }

        SelectedItem = _navigationStack[0];
        OnSelectionChanged();
    }

    /// <summary>Moves the journal to another visit of the current destination.</summary>
    /// <param name="viewItem">The current destination.</param>
    /// <param name="journalIndex">The position of the other visit.</param>
    /// <returns>Always true, because the page is already visible.</returns>
    private bool SelectJournalEntry(INavigationViewItem viewItem, int journalIndex)
    {
        AddToJournal(viewItem, true, journalIndex);
        return true;
    }

    /// <summary>Updates the journal and refreshes the back button state.</summary>
    /// <param name="viewItem">The destination item whose identifier is recorded for a new visit.</param>
    /// <param name="isJournalNavigation">True to select an existing entry rather than record a visit.</param>
    /// <param name="journalIndex">The new position when selecting an existing entry.</param>
    private void AddToJournal(INavigationViewItem viewItem, bool isJournalNavigation, int journalIndex)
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

        Debug.WriteLineIf(EnableDebugMessages, $"JOURNAL INDEX {_currentIndexInJournal}");
        Debug.WriteLineIf(EnableDebugMessages && _journal.Count > 0, $"JOURNAL LAST ELEMENT {_journal[^1]}");
    }

    /// <summary>Resolves the page from the service provider, page service or cache, in that order.</summary>
    /// <param name="pageType">The page type.</param>
    /// <param name="cacheMode">The cache policy of the destination.</param>
    /// <returns>The page instance for the destination.</returns>
    /// <exception cref="InvalidOperationException">The configured provider or page service returned no page, or no page could be created.</exception>
    private object GetNavigationItemInstance(Type pageType, NavigationCacheMode cacheMode)
    {
        var page = _serviceProvider is { } serviceProvider
            ? serviceProvider.GetService(pageType)
            : GetPageWithoutProvider(pageType, cacheMode);

        return page ?? throw new InvalidOperationException($"No page is available for {pageType}.");
    }

    /// <summary>Resolves the page from the page service, or from the cache when there is no page service.</summary>
    /// <param name="pageType">The page type.</param>
    /// <param name="cacheMode">The cache policy of the destination.</param>
    /// <returns>The page, or null if neither can supply it.</returns>
    private object? GetPageWithoutProvider(Type pageType, NavigationCacheMode cacheMode) => _pageService is { } pageService
        ? pageService.GetPage(pageType)
        : _cache.Remember(pageType, cacheMode, () => RuntimeTypeNavigation.CreatePage(pageType, null));

    /// <summary>Sets any supplied data context and shows the page.</summary>
    /// <param name="content">The page or element to display, or null to clear the frame.</param>
    /// <param name="dataContext">The data context for a framework element. Pass null to keep its existing context.</param>
    /// <remarks>A view without a template shows the content when it gets one.</remarks>
    private void UpdateContent(object? content, object? dataContext = null)
    {
        if (dataContext is not null && content is FrameworkElement frameworkViewContent)
        {
            frameworkViewContent.DataContext = dataContext;
        }

        if (NavigationViewContentPresenter is null)
        {
            _isPendingContentNew = true;
            _pendingContent = content;
            return;
        }

        _ = NavigationViewContentPresenter.ShowPage(content);
    }

    /// <summary>Updates the active breadcrumb path to end at the destination.</summary>
    /// <param name="viewItem">The new destination item.</param>
    /// <param name="addToNavigationStack">True to append an item if missing; false to switch the root if needed.</param>
    /// <param name="isBackwardsNavigated">True to restore the destination's saved path.</param>
    private void AddToNavigationStack(
        INavigationViewItem viewItem,
        bool addToNavigationStack,
        bool isBackwardsNavigated)
    {
        if (isBackwardsNavigated && TryRestoreNavigationStack(viewItem))
        {
            return;
        }

        var index = _navigationStack.IndexOf(viewItem);
        if (index >= 0)
        {
            if (index < _navigationStack.Count - 1)
            {
                SaveNavigationStack();
                TrimNavigationStack(index + 1);
            }

            viewItem.Activate(this);
            return;
        }

        if (addToNavigationStack)
        {
            Append(viewItem);
            return;
        }

        SaveNavigationStack();
        ReplaceNavigationStackRoot(viewItem);
    }

    /// <summary>Restores and removes the latest saved breadcrumb path of a destination.</summary>
    /// <param name="item">The destination whose breadcrumb path is being restored.</param>
    /// <returns>True if the destination had a saved path; otherwise, false.</returns>
    private bool TryRestoreNavigationStack(INavigationViewItem item)
    {
        if (!_complexNavigationStackHistory.TryGetValue(item, out var history) || history.Count == 0)
        {
            return false;
        }

        var path = history[^1];
        history.RemoveAt(history.Count - 1);

        SaveNavigationStack();
        ReplaceNavigationStackRoot(path[0]);
        for (var index = 1; index < path.Length; index++)
        {
            Append(path[index]);
        }

        Append(item);
        return true;
    }

    /// <summary>Saves the items before the current destination, so that a later return can restore them.</summary>
    /// <remarks>A path with one item needs no history.</remarks>
    private void SaveNavigationStack()
    {
        var count = _navigationStack.Count - 1;
        if (count < 1)
        {
            return;
        }

        var path = new INavigationViewItem[count];
        for (var index = 0; index < count; index++)
        {
            path[index] = _navigationStack[index];
        }

        var lastItem = _navigationStack[^1];
        ref var history = ref System.Runtime.InteropServices.CollectionsMarshal.GetValueRefOrAddDefault(
            _complexNavigationStackHistory,
            lastItem,
            out _);
        history ??= [];
        history.Add(path);
    }

    /// <summary>Removes and deactivates the breadcrumb items from a position to the end.</summary>
    /// <param name="startIndex">The position of the first item to remove.</param>
    private void TrimNavigationStack(int startIndex)
    {
        for (var index = _navigationStack.Count - 1; index >= startIndex; index--)
        {
            _navigationStack[index].Deactivate(this);
            _navigationStack.RemoveAt(index);
        }
    }

    /// <summary>Activates an item and adds it to the end of the breadcrumb path.</summary>
    /// <param name="item">The item.</param>
    private void Append(INavigationViewItem item)
    {
        item.Activate(this);
        _navigationStack.Add(item);
    }

    /// <summary>Makes an item the only one on the breadcrumb path.</summary>
    /// <param name="newItem">The item that becomes the first entry on the path.</param>
    private void ReplaceNavigationStackRoot(INavigationViewItem newItem)
    {
        if (_navigationStack.Count == 0)
        {
            Append(newItem);
            return;
        }

        TrimNavigationStack(1);
        _navigationStack[0].Deactivate(this);
        _navigationStack[0] = newItem;
        newItem.Activate(this);
    }
}
