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

/// <summary>Provides a reactive base for view models that use navigation and own disposable resources.</summary>
/// <seealso cref="ReactiveObject" />
/// <seealso cref="IRxObject" />
[System.Diagnostics.DebuggerDisplay("RxObject: {Name}")]
public class RxObject : ReactiveObject, IRxObject
{
    /// <summary>Initializes a new instance of the <see cref="RxObject"/> class.</summary>
    protected RxObject() { }

    /// <summary>Gets the full runtime type name used to identify the view model.</summary>
    public string? Name => GetType().FullName;

    /// <summary>Gets or sets the optional display name and notifies observers when it changes.</summary>
    public string? DisplayName
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets a value indicating whether this instance is disposed.</summary>
    /// <value><c>true</c> if this instance is disposed; otherwise, <c>false</c>.</value>
    public bool IsDisposed => Disposables.IsDisposed;

    /// <summary>Gets the collection of resources the view model disposes with itself.</summary>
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

    /// <summary>Disposes the view model's registered resources once.</summary>
    /// <param name="disposing">Pass true to dispose managed resources. The base class does nothing when false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Disposables?.IsDisposed != false || !disposing)
        {
            return;
        }

        Disposables?.Dispose();
    }
}
