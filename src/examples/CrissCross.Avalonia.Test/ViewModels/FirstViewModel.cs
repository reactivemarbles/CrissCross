// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ReactiveUI;

namespace CrissCross.Avalonia.Test;

/// <summary>The view model of the first test page. It offers commands that move pages between two navigation hosts.</summary>
/// <seealso cref="RxObject" />
[System.Diagnostics.DebuggerDisplay("FirstViewModel: {GotoMain}")]
public class FirstViewModel : RxObject
{
    /// <summary>Gets the command that shows the main page in the "mainWindow" host and the first page in the "secondWindow" host.</summary>
    /// <value>
    /// The navigation command, or <see langword="null"/> until the commands are set up.
    /// </value>
    public ICommand? GotoMain { get; private set; }

    /// <summary>Gets the command that shows the main page in the "secondWindow" host and the first page in the "mainWindow" host.</summary>
    /// <value>
    /// The navigation command, or <see langword="null"/> until the commands are set up.
    /// </value>
    public ICommand? GotoFirst { get; private set; }

    /// <summary>Writes the navigation details to the debug output after navigation arrives at this view model.</summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{TimeProvider.System.GetLocalNow().DateTime} Navigated To: {e.To?.Name} From: {e.From?.Name} with Host {e.HostName}");
        base.WhenNavigatedTo(e, disposables);
    }

    /// <summary>Writes the navigation details to the debug output after navigation leaves this view model.</summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{TimeProvider.System.GetLocalNow().DateTime} Navigated From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigatedFrom(e);
    }

    /// <summary>Writes the navigation details to the debug output while a navigation is about to happen.</summary>
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="e"/> is null.</exception>
    public override void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{TimeProvider.System.GetLocalNow().DateTime} Navigating From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigating(e);
    }

    /// <summary>Creates the navigation commands. Call this after the view model is constructed.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void InitializeCommands() =>
        this.BuildComplete(() =>
            {
                GotoMain = ReactiveCommand.Create(() =>
                {
                    this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new NavigationRequestOptions { HostName = "mainWindow" } });
                    this.NavigateToView(new NavigationKeyRequest<FirstViewModel> { Options = new NavigationRequestOptions { HostName = "secondWindow" } });
                });

                GotoFirst = ReactiveCommand.Create(() =>
                {
                    this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new NavigationRequestOptions { HostName = "secondWindow" } });
                    this.NavigateToView(new NavigationKeyRequest<FirstViewModel> { Options = new NavigationRequestOptions { HostName = "mainWindow" } });
                });
            });
}
