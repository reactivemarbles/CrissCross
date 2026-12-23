// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using ReactiveUI;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.MAUI;
#else
namespace CrissCross.MAUI;
#endif

/// <summary>Hosts MAUI shell navigation for routed view models.</summary>
public partial class NavigationShell
{
    /// <summary>Sets up shell and routed navigation event handling.</summary>
    /// <exception cref="ArgumentException">The navigation shell name is not set.</exception>
    public void Setup()
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(Name);
        Engine.Setup(observeOnMainThread: true);
        if (Interlocked.Exchange(ref _isSetup, 1) != 0)
        {
            return;
        }

        SubscribeToShellNavigationEvents();
        OnAppearing();
    }

    /// <summary>Subscribes to the MAUI shell navigation events.</summary>
    private void SubscribeToShellNavigationEvents()
    {
        var navigatingEvent = Observable
            .FromEventPattern<ShellNavigatingEventArgs>(
                handler => Navigating += handler,
                handler => Navigating -= handler)
            .Select(static pattern => pattern.EventArgs);
        var navigatedEvent = Observable
            .FromEventPattern<ShellNavigatedEventArgs>(handler => Navigated += handler, handler => Navigated -= handler)
            .Select(static pattern => pattern.EventArgs);

        _subscriptions.Add(navigatingEvent.Subscribe(HandleShellNavigating));
        _subscriptions.Add(navigatedEvent.Subscribe(HandleShellNavigated));
    }

    /// <summary>Handles a shell navigating event.</summary>
    /// <param name="eventArgs">The event arguments.</param>
    private void HandleShellNavigating(ShellNavigatingEventArgs eventArgs)
    {
        if (IsBackNavigation(eventArgs.Source) && CanNavigateBack == false)
        {
            _ = eventArgs.Cancel();
        }

        Engine.PublishBackState();
    }

    /// <summary>Handles a completed shell navigation.</summary>
    /// <param name="eventArgs">The event arguments.</param>
    private void HandleShellNavigated(ShellNavigatedEventArgs eventArgs)
    {
        try
        {
            TraceShellNavigation(eventArgs);
            UpdateHistoryForShellBackNavigation(eventArgs.Source);
            SynchronizeCurrentPage(IsForwardNavigation(eventArgs.Source));
        }
        finally
        {
            _userInstigated = false;
        }
    }

    /// <summary>Updates navigation history after a shell-initiated back navigation.</summary>
    /// <param name="source">The navigation source.</param>
    private void UpdateHistoryForShellBackNavigation(ShellNavigationSource source)
    {
        if (!IsBackNavigation(source) || NavigationStack.Count <= 1 || _userInstigated)
        {
            return;
        }

        Engine.RecordBack();
        Engine.PublishBackState();
    }

    /// <summary>Synchronizes the routed view model with the current shell page.</summary>
    /// <param name="navigatingForward">Whether the shell is navigating forward.</param>
    private void SynchronizeCurrentPage(bool navigatingForward)
    {
        if (CurrentPage is not IViewFor page || _userInstigated)
        {
            return;
        }

        page.ViewModel ??= Engine.ActiveViewModel;

        if (!navigatingForward || page.ViewModel is not IRxObject viewModel)
        {
            return;
        }

        Engine.RecordForward(viewModel, page);
        Engine.PublishBackState();
    }

    /// <summary>Determines whether a shell navigation source represents forward navigation.</summary>
    /// <param name="source">The navigation source.</param>
    /// <returns><c>true</c> when the source navigates forward; otherwise, <c>false</c>.</returns>
    private bool IsForwardNavigation(ShellNavigationSource source) =>
        !_userInstigated
        && (
            source is ShellNavigationSource.Push
                or ShellNavigationSource.Insert
                or ShellNavigationSource.ShellItemChanged
                or ShellNavigationSource.ShellSectionChanged);
}
