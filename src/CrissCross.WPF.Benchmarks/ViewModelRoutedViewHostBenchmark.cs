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

/// <summary>Provides explicitly selected ViewModelRoutedViewHost diagnostics.</summary>
/// <remarks>
/// These diagnostics require an STA UI host. BenchmarkDotNet's ordinary generated runners are MTA, so select this
/// type only in an STA-capable benchmark environment. Running this project without arguments intentionally selects
/// <see cref="NavigationRegistryBenchmark"/> instead.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHostBenchmark: {_host}")]
[MemoryDiagnoser]
public class ViewModelRoutedViewHostBenchmark : IDisposable
{
    /// <summary>Provides the _host member.</summary>
    private ViewModelRoutedViewHost? _host;

    /// <summary>Provides the _dummyViewModel member.</summary>
    private IRxObject? _dummyViewModel;

    /// <summary>Provides the _disposedValue member.</summary>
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

    /// <summary>Provides the Dispose member.</summary>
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

    /// <summary>Dummy implementation of IRxObject for benchmarking.</summary>
    [System.Diagnostics.DebuggerDisplay("DummyRxObject: {DisplayName}")]
    public sealed class DummyRxObject : IRxObject
    {
        /// <summary>Provides the PropertyChanged member.</summary>
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { }
            remove { }
        }

        /// <summary>Gets or sets the value.</summary>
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

        /// <summary>Gets the value.</summary>
        public IObservable<Exception> ThrownExceptions => Observable.Empty<Exception>();

        /// <summary>Gets the value.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changing =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Gets changed notifications.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changed =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Provides the Dispose member.</summary>
        public void Dispose() => IsDisposed = true;

        /// <summary>Provides the SuppressChangeNotifications member.</summary>
        /// <returns>The result.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable SuppressChangeNotifications() => EmptyDisposable.Instance;

        /// <summary>Provides the RaisePropertyChanging member.</summary>
        /// <param name="args">The args value.</param>
        public void RaisePropertyChanging(PropertyChangingEventArgs args) { }

        /// <summary>Provides the RaisePropertyChanged member.</summary>
        /// <param name="args">The args value.</param>
        public void RaisePropertyChanged(PropertyChangedEventArgs args) { }

        /// <summary>Provides the WhenNavigatedFrom member.</summary>
        /// <param name="e">The args value.</param>
        public void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

        /// <summary>Provides the WhenNavigatedTo member.</summary>
        /// <param name="e">The args value.</param>
        /// <param name="disposables">The disposables value.</param>
        public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

        /// <summary>Provides the WhenNavigating member.</summary>
        /// <param name="e">The args value.</param>
        public void WhenNavigating(IViewModelNavigatingEventArgs e) { }
    }
}
