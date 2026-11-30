// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ReactiveUI;

namespace CrissCross.WPF.Test;

/// <summary>The view model for the browser view, with a web address and commands that move views between windows.</summary>
/// <seealso cref="CrissCross.RxObject" />
[System.Diagnostics.DebuggerDisplay("BrowserViewModel: {WebUrl}")]
public class BrowserViewModel : RxObject
{
    /// <summary>Provides the clock for navigation diagnostics.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes a new instance of the <see cref="BrowserViewModel"/> class. It uses the system clock.</summary>
    public BrowserViewModel()
        : this(TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BrowserViewModel"/> class.</summary>
    /// <param name="timeProvider">The clock for navigation diagnostics.</param>
    /// <exception cref="ArgumentNullException"><paramref name="timeProvider"/> is <see langword="null"/>.</exception>
    public BrowserViewModel(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _timeProvider = timeProvider;
    }

    /// <summary>Gets or sets the web address that the browser view shows.</summary>
    /// <value>
    /// The web address. It is empty until set; <see cref="InitializeCommands"/> registers a step that sets a start page.
    /// </value>
    public string WebUrl
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = string.Empty;

    /// <summary>Gets the command that shows the main view in the main window and the first view in the second window.</summary>
    /// <value>
    /// The command, or <see langword="null"/> before the commands are created.
    /// </value>
    public ICommand? GotoMain { get; private set; }

    /// <summary>Gets the command that shows the main view in the second window and the first view in the main window.</summary>
    /// <value>
    /// The command, or <see langword="null"/> before the commands are created.
    /// </value>
    public ICommand? GotoFirst { get; private set; }

    /// <summary>Registers commands after construction and dependency registration.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InitializeCommands() =>
        this.BuildComplete(() =>
        {
            GotoMain = ReactiveCommand.Create(() =>
            {
                this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new() { HostName = "mainWindow" } });
                this.NavigateToView(new NavigationKeyRequest<FirstViewModel> { Options = new() { HostName = "secondWindow" } });
            });

            GotoFirst = ReactiveCommand.Create(() =>
            {
                this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new() { HostName = "secondWindow" } });
                this.NavigateToView(new NavigationKeyRequest<FirstViewModel> { Options = new() { HostName = "mainWindow" } });
            });
            WebUrl = "https://www.aicsolutions.com";
        });

    /// <summary>Writes a debug message with the time when navigation arrives at this view model.</summary>
    /// <inheritdoc />
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigated To: {e.To?.Name} From: {e.From?.Name} with Host {e.HostName}");
        base.WhenNavigatedTo(e, disposables);
    }

    /// <summary>Writes a debug message with the time when navigation leaves this view model.</summary>
    /// <inheritdoc />
    public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigated From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigatedFrom(e);
    }

    /// <summary>Writes a debug message with the time while navigation is in progress.</summary>
    /// <inheritdoc />
    public override void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        Debug.WriteLine($"{_timeProvider.GetLocalNow()} Navigating From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigating(e);
    }
}
