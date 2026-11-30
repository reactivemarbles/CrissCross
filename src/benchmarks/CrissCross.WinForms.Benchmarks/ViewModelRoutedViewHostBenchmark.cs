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

namespace CrissCross.WinForms.Benchmarks;

/// <summary>Benchmarks for ViewModelRoutedViewHost navigation and history operations.</summary>
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHostBenchmark: {_host}")]
[MemoryDiagnoser]
public class ViewModelRoutedViewHostBenchmark : IDisposable
{
    /// <summary>Holds the host used in the current benchmark iteration.</summary>
    private ViewModelRoutedViewHost? _host;

    /// <summary>Holds the view model used for instance-based requests and to seed the history.</summary>
    private IRxObject? _dummyViewModel;

    /// <summary>Records whether disposal has started so it performs cleanup only once.</summary>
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

    /// <summary>Unregisters the benchmark view model and disposes the current host and view model.</summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Marks the benchmark as disposed and releases the benchmark state on explicit disposal.</summary>
    /// <param name="disposing">True to release the benchmark state; otherwise, false.</param>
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

    /// <summary>Dummy implementation of IRxObject for benchmarking.</summary>
    [System.Diagnostics.DebuggerDisplay("DummyRxObject: {DisplayName}")]
    public sealed class DummyRxObject : IRxObject
    {
        /// <summary>Ignores subscriptions to property-changed notifications.</summary>
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { }
            remove { }
        }

        /// <summary>Ignores subscriptions to property-changing notifications.</summary>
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

        /// <summary>Gets an empty observable for exception notifications.</summary>
        public IObservable<Exception> ThrownExceptions => Observable.Empty<Exception>();

        /// <summary>Gets an empty observable for notifications before properties change.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changing =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Gets an empty observable for notifications after properties change.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changed =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Marks this benchmark view model as disposed.</summary>
        public void Dispose() => IsDisposed = true;

        /// <summary>Performs no work because this benchmark view model never sends change notifications.</summary>
        /// <returns>A disposable that performs no work.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable SuppressChangeNotifications() => EmptyDisposable.Instance;

        /// <summary>Ignores notifications before a property changes.</summary>
        /// <param name="args">The property-changing notification to ignore.</param>
        public void RaisePropertyChanging(PropertyChangingEventArgs args) { }

        /// <summary>Ignores notifications after a property changes.</summary>
        /// <param name="args">The property-changed notification to ignore.</param>
        public void RaisePropertyChanged(PropertyChangedEventArgs args) { }

        /// <summary>Ignores the notification after navigation leaves this view model.</summary>
        /// <param name="e">The completed navigation notification.</param>
        public void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

        /// <summary>Ignores the notification after navigation reaches this view model.</summary>
        /// <param name="e">The completed navigation notification.</param>
        /// <param name="disposables">The resource collection for this visit, which this implementation leaves unchanged.</param>
        public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

        /// <summary>Ignores the notification before navigation starts.</summary>
        /// <param name="e">The pending navigation notification.</param>
        public void WhenNavigating(IViewModelNavigatingEventArgs e) { }
    }
}
