// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using BenchmarkDotNet.Attributes;
using ReactiveUI;
using Splat;

namespace CrissCross.MAUI.Benchmarks;

/// <summary>Benchmarks the time and memory used by <c>NavigationShell</c> navigation and history operations.</summary>
[System.Diagnostics.DebuggerDisplay("NavigationShellBenchmark: {_host}")]
[MemoryDiagnoser]
public partial class NavigationShellBenchmark : IDisposable
{
    /// <summary>The shell under test, or <see langword="null"/> when no state exists.</summary>
    private NavigationShell? _host;

    /// <summary>The view model used for navigation, or <see langword="null"/> when no state exists.</summary>
    private IRxObject? _dummyViewModel;

    /// <summary>Set to 1 after disposal, so that cleanup through disposal runs only once.</summary>
    private int _disposedValue;

    /// <summary>Creates a new shell and view model before the benchmark runs.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GlobalSetup]
    public void Setup() => ResetState();

    /// <summary>Restores the shell to the same empty navigation state before each measured iteration.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [IterationSetup]
    public void ResetBeforeIteration() => Setup();

    /// <summary>Seeds one history entry before measuring navigation back.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [IterationSetup(Target = nameof(NavigateBack))]
    public void SeedHistoryForNavigateBack() => SeedNavigationHistory();

    /// <summary>Seeds one history entry before measuring history clearing.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [IterationSetup(Target = nameof(ClearHistory))]
    public void SeedHistoryForClearHistory() => SeedHistoryForNavigateBack();

    /// <summary>Releases benchmark resources after all iterations complete.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GlobalCleanup]
    public void Cleanup() => DisposeState();

    /// <summary>Measures navigation by view model type key.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void Navigate() => _host?.Navigate(new NavigationKeyRequest<DummyRxObject>());

    /// <summary>Measures navigation with an existing view model instance.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateWithInstance() => _host?.Navigate(_dummyViewModel!);

    /// <summary>Measures navigation by view model type key that also resets the history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateAndReset() => _host?.NavigateAndReset(new NavigationKeyRequest<DummyRxObject>());

    /// <summary>Measures navigation back.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateBack() => _host?.NavigateBack();

    /// <summary>Measures clearing the navigation history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void ClearHistory() => _host?.ClearHistory();

    /// <summary>Releases the shell and view model held by the benchmark.</summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release
    /// only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (disposing)
        {
            DisposeState();
        }
    }

    /// <summary>Creates a fresh shell and a fresh navigation view model.</summary>
    private void ResetState()
    {
        DisposeState();
        _host = new NavigationShell { Name = "BenchmarkHost" };
        _host.Setup();
        _dummyViewModel = new DummyRxObject();
        AppLocator.CurrentMutable.RegisterConstant((DummyRxObject)_dummyViewModel);
    }

    /// <summary>Creates the single deterministic history entry required by history benchmarks.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SeedNavigationHistory() => _host!.Navigate(_dummyViewModel!);

    /// <summary>Disposes state created for the current benchmark invocation.</summary>
    private void DisposeState()
    {
        AppLocator.CurrentMutable.UnregisterAll<DummyRxObject>();
        _host?.Dispose();
        (_dummyViewModel as IDisposable)?.Dispose();
        _host = null;
        _dummyViewModel = null;
    }

    /// <summary>Dummy implementation of IRxObject for benchmarking. It raises no notifications.</summary>
    [System.Diagnostics.DebuggerDisplay("DummyRxObject: {DisplayName}")]
    public sealed partial class DummyRxObject : IRxObject
    {
        /// <summary>Occurs when a property changes. This dummy ignores handlers and never raises the event.</summary>
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { }
            remove { }
        }

        /// <summary>Occurs before a property changes. This dummy ignores handlers and never raises the event.</summary>
        public event PropertyChangingEventHandler? PropertyChanging
        {
            add { }
            remove { }
        }

        /// <summary>Gets or sets the display name.</summary>
        public string? DisplayName { get; set; }

        /// <summary>Gets or sets the name.</summary>
        public string? Name { get; set; }

        /// <summary>Gets a value indicating whether this object has been disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <summary>Gets an empty stream of thrown exceptions.</summary>
        public IObservable<Exception> ThrownExceptions => Observable.Empty<Exception>();

        /// <summary>Gets an empty stream of changing notifications.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changing =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Gets an empty stream of changed notifications.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changed =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Marks this object as disposed.</summary>
        public void Dispose() => IsDisposed = true;

        /// <summary>Returns a handle that does nothing, because this dummy sends no notifications.</summary>
        /// <returns>An empty disposable.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable SuppressChangeNotifications() => EmptyDisposable.Instance;

        /// <summary>Ignores a request to raise the property changing event.</summary>
        /// <param name="args">The event data, which is not used.</param>
        public void RaisePropertyChanging(PropertyChangingEventArgs args) { }

        /// <summary>Ignores a request to raise the property changed event.</summary>
        /// <param name="args">The event data, which is not used.</param>
        public void RaisePropertyChanged(PropertyChangedEventArgs args) { }

        /// <summary>Does nothing when navigation leaves this view model.</summary>
        /// <param name="e">The navigation data, which is not used.</param>
        public void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

        /// <summary>Does nothing when navigation arrives at this view model.</summary>
        /// <param name="e">The navigation data, which is not used.</param>
        /// <param name="disposables">The collection for resources tied to this visit, which is not used.</param>
        public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

        /// <summary>Does nothing before navigation, so the request is never cancelled here.</summary>
        /// <param name="e">The navigation data, which is not used.</param>
        public void WhenNavigating(IViewModelNavigatingEventArgs e) { }
    }
}
