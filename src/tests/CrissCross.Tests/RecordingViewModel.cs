// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Records the navigation callbacks it receives.</summary>
/// <param name="name">The name that identifies it in notifications.</param>
internal sealed class RecordingViewModel(string name) : RxObject, IRxObject
{
    /// <summary>Gets the callbacks received, in order.</summary>
    public List<string> Events { get; } = [];

    /// <summary>Gets or sets a value indicating whether to cancel the next request to leave.</summary>
    public bool Cancel { get; set; }

    /// <summary>Gets or sets the action to run on arrival.</summary>
    public Action? OnArrival { get; set; }

    /// <summary>Gets the parameter from the latest arrival.</summary>
    public object? Parameter { get; private set; }

    /// <inheritdoc/>
    string? IRxObject.Name => name;

    /// <inheritdoc/>
    string? INotifiyRoutableViewModel.Name => name;

    /// <inheritdoc/>
    public override void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
        Events.Add("navigating");
        e.Cancel |= Cancel;
    }

    /// <inheritdoc/>
    public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e) => Events.Add("from");

    /// <inheritdoc/>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        Events.Add("to");
        Parameter = e.NavigationParameter;
        OnArrival?.Invoke();
    }
}
