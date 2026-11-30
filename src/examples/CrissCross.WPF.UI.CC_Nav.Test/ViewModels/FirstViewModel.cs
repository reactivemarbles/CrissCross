// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ReactiveUI;

namespace CrissCross.WPF.UI.CC_Nav.Test;

/// <summary>
/// Represents the view model for the first page of the navigation test application.
/// It provides commands that open the main page or the first page, and writes a debug message for each navigation event.
/// </summary>
/// <seealso cref="RxObject" />
[System.Diagnostics.DebuggerDisplay("FirstViewModel: {GotoMain}")]
public class FirstViewModel : RxObject
{
    /// <summary>Supplies the local time for the navigation debug messages.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes a new instance of the <see cref="FirstViewModel"/> class. It uses the system clock for the navigation debug messages.</summary>
    public FirstViewModel()
        : this(TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FirstViewModel"/> class. It uses the supplied clock for the navigation debug messages.</summary>
    /// <param name="timeProvider">The clock that supplies the local time for each message. It must not be <see langword="null"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="timeProvider"/> is <see langword="null"/>.</exception>
    public FirstViewModel(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _timeProvider = timeProvider;
    }

    /// <summary>Gets the command that opens the main page.</summary>
    /// <value>
    /// The command that navigates to <see cref="MainViewModel"/> with the breadcrumb label "First View".
    /// It is <see langword="null"/> until the setup started by <see cref="InitializeCommands"/> has run.
    /// The command does nothing if the main window has no navigation control.
    /// </value>
    public ICommand? GotoMain { get; private set; }

    /// <summary>Gets the command that opens the first page.</summary>
    /// <value>
    /// The command that navigates to <see cref="FirstViewModel"/> and uses the display name as the breadcrumb label.
    /// It is <see langword="null"/> until the setup started by <see cref="InitializeCommands"/> has run.
    /// The command does nothing if the main window has no navigation control.
    /// </value>
    public ICommand? GotoFirst { get; private set; }

    /// <summary>
    /// Schedules the setup of this view model to run when dependency registration is complete.
    /// The setup sets the display name to "First View" and creates the navigation commands.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeCommands() =>
        this.BuildComplete(() =>
        {
            DisplayName = "First View";
            GotoMain = ReactiveCommand.Create(static () =>
                MainWindow.Navigation?.NavigateTo(new NavigationKeyRequest<MainViewModel>(), "First View"));

            GotoFirst = ReactiveCommand.Create(() =>
                MainWindow.Navigation?.NavigateTo(new NavigationKeyRequest<FirstViewModel>(), DisplayName));
        });

    /// <summary>
    /// Runs after navigation arrives at this view model.
    /// It writes a debug message with the local time, the destination, the source and the host name.
    /// </summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is <see langword="null"/>.</exception>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigated To: {e.To?.Name} From: {e.From?.Name} with Host {e.HostName}");
        base.WhenNavigatedTo(e, disposables);
    }

    /// <summary>
    /// Runs after navigation leaves this view model.
    /// It writes a debug message with the local time, the source, the destination and the host name.
    /// </summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is <see langword="null"/>.</exception>
    public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigated From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigatedFrom(e);
    }

    /// <summary>
    /// Runs while a navigation that involves this view model is in progress.
    /// It writes a debug message with the local time, the source, the destination and the host name.
    /// </summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is <see langword="null"/>.</exception>
    public override void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigating From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigating(e);
    }
}
