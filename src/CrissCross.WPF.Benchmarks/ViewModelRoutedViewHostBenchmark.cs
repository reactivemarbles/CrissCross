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

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures the speed and memory use of navigation in <see cref="ViewModelRoutedViewHost"/>. It runs only when you select it.</summary>
/// <remarks>
/// These benchmarks need a user interface host that runs on a single-threaded apartment (STA) thread.
/// STA is a Windows threading mode that user interface controls require.
/// The standard runners that BenchmarkDotNet generates use a multithreaded apartment (MTA) instead.
/// Select this type only in a benchmark setup that supports STA.
/// If you run this project without arguments, it selects <see cref="NavigationRegistryBenchmark"/> instead.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHostBenchmark: {_host}")]
[MemoryDiagnoser]
public class ViewModelRoutedViewHostBenchmark : IDisposable
{
    /// <summary>The navigation host under test, or null before setup and after cleanup.</summary>
    private ViewModelRoutedViewHost? _host;

    /// <summary>The stand-in view model that the benchmarks navigate to, or null before setup and after cleanup.</summary>
    private IRxObject? _dummyViewModel;

    /// <summary>Records disposal: 0 while the object is in use, and 1 after disposal.</summary>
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

    /// <summary>Disposes the navigation host and view model, and removes the view model registration.</summary>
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

    /// <summary>A stand-in <see cref="IRxObject"/> for benchmarks. It sends no notifications and ignores navigation callbacks.</summary>
    [System.Diagnostics.DebuggerDisplay("DummyRxObject: {DisplayName}")]
    public sealed class DummyRxObject : IRxObject
    {
        /// <summary>Occurs after a property changes. This stand-in discards handlers and never raises the event.</summary>
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { }
            remove { }
        }

        /// <summary>Occurs before a property changes. This stand-in discards handlers and never raises the event.</summary>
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

        /// <summary>Gets an empty stream of exceptions. The stream completes without sending any.</summary>
        public IObservable<Exception> ThrownExceptions => Observable.Empty<Exception>();

        /// <summary>Gets an empty stream of notifications for properties that are about to change.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changing =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Gets an empty stream of notifications for properties that have changed.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changed =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Marks this object as disposed.</summary>
        public void Dispose() => IsDisposed = true;

        /// <summary>Returns an empty handle, because this stand-in sends no change notifications to suppress.</summary>
        /// <returns>A handle that does nothing when disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable SuppressChangeNotifications() => EmptyDisposable.Instance;

        /// <summary>Ignores a request to report that a property is about to change.</summary>
        /// <param name="args">The details of the property change. They are not used.</param>
        public void RaisePropertyChanging(PropertyChangingEventArgs args) { }

        /// <summary>Ignores a request to report that a property has changed.</summary>
        /// <param name="args">The details of the property change. They are not used.</param>
        public void RaisePropertyChanged(PropertyChangedEventArgs args) { }

        /// <summary>Does nothing when navigation leaves this view model.</summary>
        /// <param name="e">The navigation details. They are not used.</param>
        public void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

        /// <summary>Does nothing when navigation arrives at this view model.</summary>
        /// <param name="e">The navigation details. They are not used.</param>
        /// <param name="disposables">The collection for resources tied to this visit. Nothing is added to it.</param>
        public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

        /// <summary>Does nothing while navigation is in progress, so it never cancels navigation.</summary>
        /// <param name="e">The details of the pending navigation. They are not used.</param>
        public void WhenNavigating(IViewModelNavigatingEventArgs e) { }
    }
}
