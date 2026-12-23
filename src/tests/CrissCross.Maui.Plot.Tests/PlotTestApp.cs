// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using Microsoft.Maui.Dispatching;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Runs MAUI plot controls in tests with a manually drained dispatch queue.</summary>
internal static class PlotTestApp
{
    /// <summary>Limits how long the test waits for collection notifications to update the control.</summary>
    private static readonly TimeSpan NotificationTimeout = TimeSpan.FromSeconds(5);

    /// <summary>Gets the number of callbacks that wait for the test dispatcher.</summary>
    internal static int PendingCount => ((TestDispatcherProvider)DispatcherProvider.Current).Count;

    /// <summary>Runs queued dispatch callbacks until the test dispatcher queue is empty.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Drain() => ((TestDispatcherProvider)DispatcherProvider.Current).Drain();

    /// <summary>Waits for asynchronous collection notifications while draining native dispatch work.</summary>
    /// <param name="ready">A check that returns true when the control reflects the expected update.</param>
    /// <exception cref="TimeoutException">The collection notifications did not complete before the timeout.</exception>
    internal static void WaitUntil(Func<bool> ready)
    {
        var completed = SpinWait.SpinUntil(
            () =>
            {
                Drain();
                return ready();
            },
            NotificationTimeout);
        if (completed)
        {
            return;
        }

        throw new TimeoutException("Native collection notifications did not complete.");
    }

    /// <summary>Runs a MAUI control test with immediate reactive scheduling and a test dispatcher.</summary>
    /// <typeparam name="T">The type of value produced by the test operation.</typeparam>
    /// <param name="action">The control operation to run synchronously on the calling thread.</param>
    /// <returns>A completed task that contains the operation's result.</returns>
    /// <remarks>Restores the previous dispatcher, synchronization context, and reactive schedulers before returning.</remarks>
    internal static Task<T> Run<T>(Func<T> action)
    {
        var previousProvider = DispatcherProvider.Current;
        var previousScheduler = RxSchedulers.MainThreadScheduler;
        var previousTaskpool = RxSchedulers.TaskpoolScheduler;
        var previousContext = SynchronizationContext.Current;
        var provider = new TestDispatcherProvider();
        _ = DispatcherProvider.SetCurrent(provider);
        SynchronizationContext.SetSynchronizationContext(new NativeSynchronizationContext(provider.GetForCurrentThread()));
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        RxSchedulers.TaskpoolScheduler = ImmediateScheduler.Instance;
        try
        {
            return Task.FromResult(action());
        }
        finally
        {
            _ = DispatcherProvider.SetCurrent(previousProvider);
            RxSchedulers.MainThreadScheduler = previousScheduler;
            RxSchedulers.TaskpoolScheduler = previousTaskpool;
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }
    }

    /// <summary>Marshals collection notifications to the test's native dispatcher.</summary>
    /// <param name="dispatcher">The test dispatcher that queues posted callbacks.</param>
    private sealed class NativeSynchronizationContext(IDispatcher dispatcher) : SynchronizationContext
    {
        /// <inheritdoc />
        public override void Post(SendOrPostCallback d, object? state) => _ = dispatcher.Dispatch(() => d(state));
    }

    /// <summary>Provides dispatch on the test's owning thread.</summary>
    private sealed class TestDispatcherProvider : IDispatcherProvider
    {
        /// <summary>Shares one queue-backed dispatcher across requests made during the test.</summary>
        private readonly QueuedDispatcher _dispatcher = new();

        /// <summary>Gets the number of callbacks in the queue.</summary>
        internal int Count => _dispatcher.Count;

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IDispatcher GetForCurrentThread() => _dispatcher;

        /// <summary>Drains the test dispatcher queue.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Drain() => _dispatcher.Drain();
    }

    /// <summary>Queues immediate control work for the test to drain and does not support timers.</summary>
    private sealed class QueuedDispatcher : IDispatcher
    {
        /// <summary>Stores callbacks in the order the dispatcher accepted them.</summary>
        private readonly ConcurrentQueue<Action> _pending = new();

        /// <summary>Records the creating thread so other threads know to dispatch work.</summary>
        private readonly int _ownerThread = Environment.CurrentManagedThreadId;

        /// <inheritdoc />
        public bool IsDispatchRequired => Environment.CurrentManagedThreadId != _ownerThread;

        /// <summary>Gets the number of callbacks in the queue.</summary>
        internal int Count => _pending.Count;

        /// <inheritdoc />
        public bool Dispatch(Action action)
        {
            _pending.Enqueue(action);
            return true;
        }

        /// <inheritdoc />
        public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException("Use the manual scheduler for delayed scheduling tests.");

        /// <inheritdoc />
        public IDispatcherTimer CreateTimer() => throw new NotSupportedException("These native-control tests do not start dispatcher timers.");

        /// <summary>Runs queued callbacks in order until the queue is empty.</summary>
        internal void Drain()
        {
            while (_pending.TryDequeue(out var action))
            {
                action();
            }
        }
    }
}
