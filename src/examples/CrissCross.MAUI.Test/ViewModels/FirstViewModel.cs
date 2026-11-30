// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows.Input;
using ReactiveUI;

namespace CrissCross.MAUI.Test;

/// <summary>The view model for the first test page. It offers navigation commands and writes each navigation event to the debug output.</summary>
/// <seealso cref="RxObject" />
[System.Diagnostics.DebuggerDisplay("FirstViewModel: {GotoMain}")]
public class FirstViewModel : RxObject
{
    /// <summary>Provides the clock used for navigation diagnostics.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Provides the cached main-navigation command.</summary>
    private ICommand? _gotoMain;

    /// <summary>Provides the cached back-navigation command.</summary>
    private ICommand? _gotoFirst;

    /// <summary>Initializes a new instance of the <see cref="FirstViewModel"/> class. It uses the system clock.</summary>
    public FirstViewModel()
        : this(TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FirstViewModel"/> class.</summary>
    /// <param name="timeProvider">The clock used to time stamp the navigation debug messages.</param>
    /// <exception cref="ArgumentNullException"><paramref name="timeProvider"/> is null.</exception>
    public FirstViewModel(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        _timeProvider = timeProvider;
    }

    /// <summary>Gets the command that navigates to the main view.</summary>
    /// <value>
    /// A command that opens the view for <see cref="MainViewModel"/>. The command is created on first use.
    /// </value>
    public ICommand GotoMain =>
        _gotoMain ??= ReactiveCommand.Create(() => this.NavigateToView(new NavigationKeyRequest<MainViewModel>()));

    /// <summary>Gets the command that navigates back to the previous view.</summary>
    /// <value>
    /// A command that is enabled only when back navigation is possible. The command is created on first use.
    /// </value>
    public ICommand GotoFirst =>
        _gotoFirst ??= ReactiveCommand.Create(() => this.NavigateBack(), this.CanNavigateBack());

    /// <summary>Writes a debug message after the app navigates to this view model, then runs the base behaviour.</summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigated To: {e.To?.Name} From: {e.From?.Name} with Host {e.HostName}");
        base.WhenNavigatedTo(e, disposables);
    }

    /// <summary>Writes a debug message after the app navigates away from this view model, then runs the base behaviour.</summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigated From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigatedFrom(e);
    }

    /// <summary>Writes a debug message while a navigation is about to happen, then runs the base behaviour.</summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    public override void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigating From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigating(e);
    }
}
