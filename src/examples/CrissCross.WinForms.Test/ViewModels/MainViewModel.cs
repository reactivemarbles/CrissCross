// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows.Input;
using ReactiveUI;

namespace CrissCross.WinForms.Test;

/// <summary>Supplies commands for swapping the two sample views or restoring their original windows.</summary>
[System.Diagnostics.DebuggerDisplay("MainViewModel: {GotoFirst}")]
public class MainViewModel : RxObject
{
    /// <summary>Initializes a new instance of the <see cref="MainViewModel"/> class.</summary>
    public MainViewModel()
    {
        GotoFirst = ReactiveCommand.Create(() =>
        {
            this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new() { HostName = nameof(SecondForm) } });
            this.NavigateToView(new NavigationKeyRequest<FirstViewModel> { Options = new() { HostName = nameof(MainForm) } });
        });

        GotoMain = ReactiveCommand.Create(() =>
        {
            this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new() { HostName = nameof(MainForm) } });
            this.NavigateToView(new NavigationKeyRequest<FirstViewModel> { Options = new() { HostName = nameof(SecondForm) } });
        });
    }

    /// <summary>Gets the command that puts the first view in the main window and the main view in the second window.</summary>
    public ICommand? GotoFirst { get; }

    /// <summary>Gets the command that restores each view to its original window.</summary>
    public ICommand? GotoMain { get; }

    /// <summary>Logs the source, destination, and host after navigation reaches this view model.</summary>
    /// <inheritdoc />
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        ArgumentNullException.ThrowIfNull(e);
        Debug.WriteLine($"Navigated To: {e.To?.Name} From: {e.From?.Name} with Host {e.HostName}");
        base.WhenNavigatedTo(e, disposables);
    }

    /// <summary>Logs the source, destination, and host after navigation leaves this view model.</summary>
    /// <inheritdoc />
    public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        Debug.WriteLine($"Navigated From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigatedFrom(e);
    }

    /// <summary>Logs the source, destination, and host before navigation completes.</summary>
    /// <inheritdoc />
    public override void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        Debug.WriteLine($"Navigating From: {e.From?.Name} To: {e.To?.Name} with Host {e.HostName}");
        base.WhenNavigating(e);
    }
}
