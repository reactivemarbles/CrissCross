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

namespace CrissCross.Avalonia.Benchmarks;

/// <summary>Benchmarks for ViewModelRoutedViewHost navigation and history operations.</summary>
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHostBenchmark: {_host}")]
[MemoryDiagnoser]
public class ViewModelRoutedViewHostBenchmark : IDisposable
{
    /// <summary>Holds the navigation host that the benchmarks measure. It is <see langword="null"/> before setup and after cleanup.</summary>
    private ViewModelRoutedViewHost? _host;

    /// <summary>Holds the view model instance used for instance navigation and history seeding. It is <see langword="null"/> before setup and after cleanup.</summary>
    private IRxObject? _dummyViewModel;

    /// <summary>Records whether the benchmark has been disposed. Zero means not disposed and one means disposed.</summary>
    private int _disposedValue;

    /// <summary>Initializes the benchmark host and dummy view model.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GlobalSetup]
    public void Setup() => ResetState();

    /// <summary>Restores the host to the same empty navigation state before each measured iteration.</summary>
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

    /// <summary>Benchmarks navigation to a new view model type.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void Navigate() => _host?.Navigate(new NavigationKeyRequest<DummyRxObject>());

    /// <summary>Benchmarks navigation with a view model instance.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateWithInstance() => _host?.Navigate(_dummyViewModel!);

    /// <summary>Benchmarks navigation and reset to a new view model type.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateAndReset() => _host?.NavigateAndReset(new NavigationKeyRequest<DummyRxObject>());

    /// <summary>Benchmarks navigating back in the navigation stack.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateBack() => _host?.NavigateBack();

    /// <summary>Benchmarks clearing the navigation history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void ClearHistory() => _host?.ClearHistory();

    /// <summary>Releases the navigation host and view model, and removes the view model registration.</summary>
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

    /// <summary>Creates a fresh host and a fresh navigation view model.</summary>
    private void ResetState()
    {
        DisposeState();
        _host = new ViewModelRoutedViewHost { HostName = "BenchmarkHost" };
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

    /// <summary>A minimal <see cref="IRxObject"/> used as the navigation target in the benchmarks. It raises no events and reacts to no navigation calls.</summary>
    [System.Diagnostics.DebuggerDisplay("DummyRxObject: {DisplayName}")]
    public sealed class DummyRxObject : IRxObject
    {
        /// <summary>Occurs when a property value changes. This type ignores subscribers and never raises the event.</summary>
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { }
            remove { }
        }

        /// <summary>Occurs when a property value is about to change. This type ignores subscribers and never raises the event.</summary>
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

        /// <summary>Gets the stream of exceptions thrown by this object. The stream is empty and completes at once.</summary>
        public IObservable<Exception> ThrownExceptions => Observable.Empty<Exception>();

        /// <summary>Gets the stream of notifications sent before a property changes. The stream is empty and completes at once.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changing =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Gets the stream of notifications sent after a property changes. The stream is empty and completes at once.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changed =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Marks this object as disposed by setting <see cref="IsDisposed"/> to <see langword="true"/>.</summary>
        public void Dispose() => IsDisposed = true;

        /// <summary>Returns an empty scope, because this object sends no change notifications to suppress.</summary>
        /// <returns>A disposable that does nothing when disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable SuppressChangeNotifications() => EmptyDisposable.Instance;

        /// <summary>Accepts a request to raise <see cref="PropertyChanging"/> and does nothing.</summary>
        /// <param name="args">The details of the property that is about to change. They are ignored.</param>
        public void RaisePropertyChanging(PropertyChangingEventArgs args) { }

        /// <summary>Accepts a request to raise <see cref="PropertyChanged"/> and does nothing.</summary>
        /// <param name="args">The details of the property that changed. They are ignored.</param>
        public void RaisePropertyChanged(PropertyChangedEventArgs args) { }

        /// <summary>Handles navigation away from this view model. It does nothing.</summary>
        /// <param name="e">The navigation details. They are ignored.</param>
        public void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

        /// <summary>Handles navigation to this view model. It does nothing.</summary>
        /// <param name="e">The navigation details. They are ignored.</param>
        /// <param name="disposables">The collection for resources tied to this navigation. Nothing is added to it.</param>
        public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

        /// <summary>Handles a navigation that is about to happen. It does nothing, so the navigation is not cancelled.</summary>
        /// <param name="e">The details of the pending navigation. They are ignored.</param>
        public void WhenNavigating(IViewModelNavigatingEventArgs e) { }
    }
}
