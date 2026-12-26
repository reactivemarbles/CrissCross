// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Windows.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Highlights matching menu items after navigation through a CrissCross host.</summary>
public partial class NavigationView : IUseHostedNavigation, IDisposable
{
    /// <summary>Prevents multiple calls from disposing the navigation resources twice.</summary>
    private int _disposed;

    /// <summary>Tracks whether the view model selection handler has been installed.</summary>
    private CompositeDisposable? _viewModelNavigationSubscriptions;

    /// <summary>Releases the disposable resources owned by the navigation view.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Marks the view disposed and releases managed navigation resources when requested.</summary>
    /// <param name="disposing">True to release managed resources; otherwise, false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        _viewModelNavigationSubscriptions?.Dispose();
        _viewModelNavigationSubscriptions = null;
    }

    /// <summary>Installs a navigation handler that schedules menu selection from the page's view model type.</summary>
    private void EnsureViewModelFirstWiring()
    {
        if (_viewModelNavigationSubscriptions is not null)
        {
            return;
        }

        _viewModelNavigationSubscriptions = [];

        // Hook into existing Navigated event; rely on DataContext/ViewModel assignment.
        Navigated += (_, __) =>
        {
            object? currentContent = null;
            try
            {
                currentContent = NavigationViewContentPresenter?.Content;
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
            }

            var vm = (currentContent as FrameworkElement)?.DataContext;
            if (vm is null || !HasAnyViewModelTargets())
            {
                return;
            }

            var viewModelType = vm.GetType();
            _ = Dispatcher.BeginInvoke(() => ActivateItemForViewModel(viewModelType), DispatcherPriority.Background);
        };
    }

    /// <summary>Activates the first item targeting the exact type and clears other active items.</summary>
    /// <param name="viewModelType">The runtime view model type to match.</param>
    private void ActivateItemForViewModel(Type viewModelType)
    {
        List<INavigationViewItem> allItems = [];
        INavigationViewItem? match = null;
        foreach (var item in EnumerateAllItems())
        {
            allItems.Add(item);
            if (match is null && item is NavigationViewItem { TargetViewModelType: { } targetViewModelType } && targetViewModelType == viewModelType)
            {
                match = item;
            }
        }

        if (match is null)
        {
            return;
        }

        // Deactivate others
        foreach (var item in allItems)
        {
            if (item == match)
            {
                continue;
            }

            if (item.IsActive)
            {
                item.Deactivate(this);
            }
        }

        // Activate and set selection
        match.Activate(this);
        if (SelectedItem == match)
        {
            return;
        }

        SelectedItem = match;
        OnSelectionChanged();
    }
}
