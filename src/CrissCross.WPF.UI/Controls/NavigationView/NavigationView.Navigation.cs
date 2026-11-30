// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
#if NET6_0_OR_GREATER
using System.Runtime.InteropServices;
#endif
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Resolves destinations and manages the navigation journal and breadcrumb trail.</summary>
/// <seealso cref="System.Windows.Controls.Control" />
/// <seealso cref="INavigationView" />
public partial class NavigationView
{
    /// <summary>The identifiers of visited items in journal order.</summary>
    private readonly List<string> _journal = [with(capacity: 50)];

    /// <summary>The active path shown in the breadcrumb trail.</summary>
    private readonly ObservableCollection<INavigationViewItem> _navigationStack = [];

    /// <summary>Reuses page instances when no service creates them and the item permits caching.</summary>
    private readonly NavigationCache _cache = new();

    /// <summary>Saves breadcrumb paths for destinations that may be revisited through the journal.</summary>
    private readonly Dictionary<INavigationViewItem, List<INavigationViewItem?[]>> _complexNavigationStackHistory = [];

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
        if (
            !NavigationJournal.TryMoveBack(_journal, _currentIndexInJournal, out var nextIndex, out var itemId)
            || itemId is null)
        {
            return false;
        }

        OnBackRequested();
        return _pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(itemId, out var navigationViewItem)
            && NavigateInternal(navigationViewItem, null, false, true, true, nextIndex);
    }

    /// <inheritdoc />
    public virtual void ClearJournal()
    {
        NavigationJournal.Clear(_journal, ref _currentIndexInJournal);
        _complexNavigationStackHistory.Clear();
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
    private bool TryToNavigateWithoutINavigationViewItem(
        Type pageType,
        bool addToNavigationStack,
        object? dataContext = null)
    {
        var navigationViewItem = new NavigationViewItem(pageType);

        if (!NavigateInternal(navigationViewItem, dataContext, addToNavigationStack))
        {
            return false;
        }

        _pageTypeNavigationViewsDictionary.Add(pageType, navigationViewItem);
        _pageIdOrTargetTagNavigationViewsDictionary.Add(navigationViewItem.Id, navigationViewItem);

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
            if (isJournalNavigation)
            {
                AddToJournal(viewItem, true, journalIndex);
                return true;
            }

            return false;
        }

        var pageInstance = GetNavigationItemInstance(viewItem);

        if (OnNavigating(pageInstance))
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLineIf(EnableDebugMessages, "Navigation canceled");
#endif

            return false;
        }

#if DEBUG
        System.Diagnostics.Debug.WriteLineIf(
            EnableDebugMessages,
            $"DEBUG | {viewItem.Id} - "
                + $"{(string.IsNullOrEmpty(viewItem.TargetPageTag) ? "NO_TAG" : viewItem.TargetPageTag)} - "
                + $"{viewItem.TargetPageType} | NAVIGATED");
#endif

        OnNavigated(pageInstance);

        EnsureViewModelFirstWiring();

        ApplyAttachedProperties(viewItem, pageInstance);
        UpdateContent(pageInstance, dataContext);

        AddToNavigationStack(viewItem, addToNavigationStack, isBackwardsNavigated);
        AddToJournal(viewItem, isJournalNavigation, journalIndex);

        if (_navigationStack.Count == 0 || SelectedItem == _navigationStack[0] || !_navigationStack[0].IsMenuElement)
        {
            return true;
        }

        SelectedItem = _navigationStack[0];
        OnSelectionChanged();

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

#if DEBUG
        System.Diagnostics.Debug.WriteLineIf(EnableDebugMessages, $"JOURNAL INDEX {_currentIndexInJournal}");

        System.Diagnostics.Debug.WriteLineIf(
            EnableDebugMessages && _journal.Count > 0,
            $"JOURNAL LAST ELEMENT {_journal[^1]}");
#endif
    }

    /// <summary>Resolves the page from the service provider, page service or cache, in that order.</summary>
    /// <param name="viewItem">The item that specifies the page type and cache policy.</param>
    /// <returns>The page instance for the destination.</returns>
    /// <exception cref="InvalidOperationException">The configured provider or page service returned no page.</exception>
    /// <exception cref="ArgumentNullException">The item has no page type, or the cache returned no page.</exception>
    private object GetNavigationItemInstance(INavigationViewItem viewItem)
    {
        ThrowHelper.ThrowIfNull(viewItem.TargetPageType, "viewItem.TargetPageType");
        var targetPageType = viewItem.TargetPageType!;

        return (_serviceProvider, _pageService) switch
        {
            ({ } serviceProvider, _) => serviceProvider.GetService(targetPageType)
                ?? throw new InvalidOperationException($"{nameof(_serviceProvider.GetService)} returned null"),
            (_, { } pageService) => pageService.GetPage(targetPageType)
                ?? throw new InvalidOperationException($"{nameof(_pageService.GetPage)} returned null"),
            _ => _cache.Remember(targetPageType, viewItem.NavigationCacheMode, ComputeCachedNavigationInstance)
                ?? throw new ArgumentNullException(
                    $"Unable to get or create instance of {targetPageType} from cache."),
        };
        object? ComputeCachedNavigationInstance() => GetPageInstanceFromCache(targetPageType);
    }

    /// <summary>Resolves or creates a page to use when the cache has no instance.</summary>
    /// <param name="targetPageType">The page type to resolve, or null to skip creation.</param>
    /// <returns>The resolved page, or null if no type was supplied.</returns>
    private object? GetPageInstanceFromCache(Type? targetPageType)
    {
        return targetPageType is null ? default : ResolvePageInstance(targetPageType);

        object ResolvePageInstance(Type pageType)
        {
            return (_serviceProvider, _pageService) switch
            {
                ({ } serviceProvider, _) => GetPageFromServiceProvider(serviceProvider),
                (_, { } pageService) => pageService.GetPage(pageType)
                    ?? throw new InvalidOperationException($"{nameof(_pageService.GetPage)} returned null"),
                _ => NavigationViewActivator.CreateInstance(pageType)
                    ?? throw new ArgumentException("Failed to create instance of the page"),
            };

            object GetPageFromServiceProvider(IServiceProvider serviceProvider) => serviceProvider.GetService(pageType)
                    ?? throw new InvalidOperationException($"{nameof(_serviceProvider.GetService)} returned null");
        }
    }

    /// <summary>Sets any supplied data context and tells the content presenter to show the page.</summary>
    /// <param name="content">The page or element to display, or null to clear the frame.</param>
    /// <param name="dataContext">The data context for a framework element. Pass null to keep its existing context.</param>
    private void UpdateContent(object? content, object? dataContext = null)
    {
        if (dataContext is not null && content is FrameworkElement frameworkViewContent)
        {
            frameworkViewContent.DataContext = dataContext;
        }

        _ = NavigationViewContentPresenter.Navigate(content);
    }

    /// <summary>Updates the active breadcrumb path to end at the destination.</summary>
    /// <param name="viewItem">The new destination item.</param>
    /// <param name="addToNavigationStack">True to append an item if missing; false to switch the root if needed.</param>
    /// <param name="isBackwardsNavigated">True to restore the destination's saved path before updating it.</param>
    private void AddToNavigationStack(
        INavigationViewItem viewItem,
        bool addToNavigationStack,
        bool isBackwardsNavigated)
    {
        if (isBackwardsNavigated)
        {
            RecreateNavigationStackFromHistory(viewItem);
        }

        if (addToNavigationStack && !_navigationStack.Contains(viewItem))
        {
            viewItem.Activate(this);
            _navigationStack.Add(viewItem);
        }

        if (!addToNavigationStack)
        {
            UpdateCurrentNavigationStackItem(viewItem);
        }

        ClearNavigationStack(viewItem);
    }

    /// <summary>Switches to a new breadcrumb root while preserving a multi-item path for a later visit.</summary>
    /// <param name="viewItem">The destination to use as root if it is not on the active path.</param>
    private void UpdateCurrentNavigationStackItem(INavigationViewItem viewItem)
    {
        if (_navigationStack.Contains(viewItem))
        {
            return;
        }

        if (_navigationStack.Count > 1)
        {
            AddToNavigationStackHistory(viewItem);
        }

        if (_navigationStack.Count == 0)
        {
            viewItem.Activate(this);
            _navigationStack.Add(viewItem);
        }
        else
        {
            ReplaceFirstElementInNavigationStack(viewItem);
        }

        ClearNavigationStack(1);
    }

    /// <summary>Restores and removes the latest saved breadcrumb path for the destination.</summary>
    /// <param name="item">The destination whose breadcrumb path is being restored.</param>
    private void RecreateNavigationStackFromHistory(INavigationViewItem item)
    {
        if (!_complexNavigationStackHistory.TryGetValue(item, out var historyList) || historyList.Count == 0)
        {
            return;
        }

        var latestHistory = historyList[^1];
        var startIndex = 0;

        if (latestHistory[0]!.IsMenuElement)
        {
            startIndex = 1;
            ReplaceFirstElementInNavigationStack(latestHistory[0]!);
        }

        for (var i = startIndex; i < latestHistory.Length && latestHistory[i] is not null; i++)
        {
            AddToNavigationStack(latestHistory[i]!, true, false);
        }

        _ = historyList.Remove(latestHistory);
        /*if (historyList.Count == 0)
            _complexNavigationStackHistory.Remove(item);
        */

#if NET6_0_OR_GREATER
        System.Buffers.ArrayPool<INavigationViewItem>.Shared.Return(latestHistory!, true);
#endif

        AddToNavigationStack(item, true, false);
    }

    /// <summary>Saves the active path before its final destination so a later visit can restore it.</summary>
    /// <param name="viewItem">The item marking where to start the saved path. If absent, start at the root.</param>
    private void AddToNavigationStackHistory(INavigationViewItem viewItem)
    {
        var lastItem = _navigationStack[^1];
        var startIndex = _navigationStack.IndexOf(viewItem);

        if (startIndex < 0)
        {
            startIndex = 0;
        }

#if NET6_0_OR_GREATER
        ref var historyList = ref CollectionsMarshal.GetValueRefOrAddDefault(_complexNavigationStackHistory, lastItem, out var exists);
        if (!exists)
        {
            const int initialHistoryCapacity = 5;
            historyList = [with(capacity: initialHistoryCapacity)];
        }
#else
        if (!_complexNavigationStackHistory.TryGetValue(lastItem, out var historyList))
        {
            const int initialHistoryCapacity = 5;
            historyList = [with(capacity: initialHistoryCapacity)];
            _complexNavigationStackHistory.Add(lastItem, historyList);
        }
#endif

        var navigationHistory = historyList!;
        var arrayLength = _navigationStack.Count - 1 - startIndex;

        //// Initializing an array every time well... not an ideal
#if NET6_0_OR_GREATER
        var array = System.Buffers.ArrayPool<INavigationViewItem>.Shared.Rent(arrayLength);
#else
        var array = new INavigationViewItem[arrayLength];
#endif

        navigationHistory.Add(array);

        var latestHistory = navigationHistory[^1];
        var i = 0;

        for (var j = startIndex; j < _navigationStack.Count - 1; j++)
        {
            latestHistory[i] = _navigationStack[j];
            i++;
        }

        // Ensure unused slots are null when using pooled arrays to avoid stale references
        if (i >= latestHistory.Length)
        {
            return;
        }

        System.Array.Clear(latestHistory, i, latestHistory.Length - i);
    }

    /// <summary>Removes the specified breadcrumb item and all items after it.</summary>
    /// <param name="navigationStackItemIndex">The zero-based index at which to start removing items.</param>
    private void ClearNavigationStack(int navigationStackItemIndex)
    {
        var navigationStackCount = _navigationStack.Count;
        var length = navigationStackCount - navigationStackItemIndex;

        if (length == 0)
        {
            return;
        }

        for (var j = navigationStackCount - 1; j >= navigationStackCount - length; j--)
        {
            _ = _navigationStack.Remove(_navigationStack[j]);
        }
    }

    /// <summary>Saves the active path and trims its entries after the destination.</summary>
    /// <param name="item">The last destination to keep on the active path.</param>
    private void ClearNavigationStack(INavigationViewItem item)
    {
        var navigationStackCount = _navigationStack.Count;
        if (navigationStackCount <= 1)
        {
            return;
        }

        var index = _navigationStack.IndexOf(item);
        if (index >= navigationStackCount - 1)
        {
            return;
        }

        AddToNavigationStackHistory(item);
        index++;
        ClearNavigationStack(index);
    }

    /// <summary>Deactivates the current breadcrumb root and activates its replacement.</summary>
    /// <param name="newItem">The item that becomes the first entry on the path.</param>
    private void ReplaceFirstElementInNavigationStack(INavigationViewItem newItem)
    {
        _navigationStack[0].Deactivate(this);
        _navigationStack[0] = newItem;
        _navigationStack[0].Activate(this);
    }

    /// <summary>Handles frame navigation without capturing a navigation view instance.</summary>
    internal static class NavigationFrameEventHandler
    {
        /// <summary>Removes the frame journal entry created by content navigation.</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The navigation event arguments.</param>
        internal static void OnNavigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            if (sender is not System.Windows.Controls.Frame frame)
            {
                return;
            }

            _ = frame.RemoveBackEntry();
        }
    }
}
