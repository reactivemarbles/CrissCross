// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
#if REACTIVE_SHIM
using ExceptionReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Exception>;
#else
using ExceptionReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Exception>;
#endif

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Holds the subscriptions, series adapters, state and errors of one reactive plot binding.</summary>
internal sealed class ReactivePlotConnection : IReactivePlotConnection
{
    /// <summary>Publishes state changes. It starts in the connecting state.</summary>
    private readonly StateSignal<ReactivePlotConnectionState> _state = new(ReactivePlotConnectionState.Connecting);

    /// <summary>Publishes errors and replays them to later subscribers.</summary>
    private readonly ExceptionReplaySignal _errors = new();

    /// <summary>The source subscriptions, or <see langword="null"/> before they are attached.</summary>
    private CompositeDisposable? _subscriptions;

    /// <summary>The series adapters that the connection disposes.</summary>
    private IReadOnlyCollection<IReactivePlotAdapter> _adapters = [];

    /// <summary>Set to 1 once the connection is disposed; otherwise 0.</summary>
    private int _disposed;

    /// <summary>Gets a stream of the connection's state changes.</summary>
    internal IObservable<ReactivePlotConnectionState> State => _state.AsObservable();

    /// <summary>Gets a stream of the errors reported by the sources and by update checks.</summary>
    internal IObservable<Exception> Errors => _errors.AsObservable();

    /// <summary>Gets the current connection state.</summary>
    internal ReactivePlotConnectionState CurrentState { get; private set; } = ReactivePlotConnectionState.Connecting;

    /// <summary>Gets a value indicating whether all sources completed.</summary>
    internal bool IsCompleted { get; private set; }

    /// <inheritdoc />
    IObservable<ReactivePlotConnectionState> IReactivePlotConnection.State => State;

    /// <inheritdoc />
    IObservable<Exception> IReactivePlotConnection.Errors => Errors;

    /// <inheritdoc />
    ReactivePlotConnectionState IReactivePlotConnection.CurrentState => CurrentState;

    /// <inheritdoc />
    bool IReactivePlotConnection.IsCompleted => IsCompleted;

    /// <summary>Gives the connection the subscriptions and adapters that it must dispose.</summary>
    /// <param name="subscriptions">The source subscriptions.</param>
    /// <param name="adapters">The series adapters. Adapters added to the collection later are also disposed.</param>
    /// <exception cref="ArgumentNullException">A parameter is <see langword="null"/>.</exception>
    internal void Attach(CompositeDisposable subscriptions, IReadOnlyCollection<IReactivePlotAdapter> adapters)
    {
        ThrowHelper.ThrowIfNull(subscriptions, nameof(subscriptions));
        ThrowHelper.ThrowIfNull(adapters, nameof(adapters));

        _subscriptions = subscriptions;
        _adapters = adapters;
    }

    /// <summary>Sets and publishes the connection state. After disposal, only the disposed state is accepted.</summary>
    /// <param name="state">The new state.</param>
    internal void SetState(ReactivePlotConnectionState state)
    {
        if (Volatile.Read(ref _disposed) != 0 && state != ReactivePlotConnectionState.Disposed)
        {
            return;
        }

        CurrentState = state;
        _state.OnNext(state);
    }

    /// <summary>Publishes an error on <see cref="Errors"/>.</summary>
    /// <param name="error">The error to publish.</param>
    /// <exception cref="ArgumentNullException"><paramref name="error"/> is <see langword="null"/>.</exception>
    internal void AddError(Exception error)
    {
        ThrowHelper.ThrowIfNull(error, nameof(error));
        _errors.OnNext(error);
    }

    /// <summary>Marks the connection as completed.</summary>
    internal void MarkCompleted()
    {
        IsCompleted = true;
        SetState(ReactivePlotConnectionState.Completed);
    }

    /// <summary>Disposes the subscriptions and adapters, publishes the disposed state and completes both streams. Later calls do nothing.</summary>
    internal void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _subscriptions?.Dispose();
        foreach (var adapter in _adapters)
        {
            adapter.Dispose();
        }

        CurrentState = ReactivePlotConnectionState.Disposed;
        _state.OnNext(ReactivePlotConnectionState.Disposed);
        _state.OnCompleted();
        _errors.OnCompleted();
        _state.Dispose();
        _errors.Dispose();
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IDisposable.Dispose() => Dispose();
}
