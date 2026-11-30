// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Rx Object.</summary>
/// <seealso cref="ReactiveObject" />
/// <seealso cref="IRxObject" />
[System.Diagnostics.DebuggerDisplay("RxObject: {Name}")]
public class RxObject : ReactiveObject, IRxObject
{
    /// <summary>Initializes a new instance of the <see cref="RxObject"/> class.</summary>
    protected RxObject() { }

    /// <summary>Gets the URL path segment.</summary>
    /// <value>
    /// The URL path segment.
    /// </value>
    public string? Name => GetType().FullName;

    /// <summary>Gets or sets the display name.</summary>
    /// <value>
    /// The display name.
    /// </value>
    public string? DisplayName
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets a value indicating whether this instance is disposed.</summary>
    /// <value><c>true</c> if this instance is disposed; otherwise, <c>false</c>.</value>
    public bool IsDisposed => Disposables.IsDisposed;

    /// <summary>Gets the disposables.</summary>
    /// <value>
    /// The disposables.
    /// </value>
    protected CompositeDisposable Disposables { get; } = [];

    /// <summary>Releases resources owned by this instance.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e) { }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing">
    /// <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.
    /// </param>
    protected virtual void Dispose(bool disposing)
    {
        if (Disposables?.IsDisposed != false || !disposing)
        {
            return;
        }

        Disposables?.Dispose();
    }
}
