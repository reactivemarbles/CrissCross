// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;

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

/// <summary>Groups plot updates by time. Every update is delivered once and in order, even when the source ends as a window closes.</summary>
/// <param name="source">The updates to group.</param>
/// <param name="window">How long to collect updates after the first one in a batch.</param>
/// <param name="scheduler">The scheduler that times each window.</param>
[DebuggerDisplay("TimedPlotUpdateBatches: {_window}")]
internal sealed class TimedPlotUpdateBatches(IObservable<ReactivePlotUpdate> source, TimeSpan window, IScheduler scheduler) : IObservable<IList<ReactivePlotUpdate>>
{
    /// <summary>The updates to group.</summary>
    private readonly IObservable<ReactivePlotUpdate> _source = source;

    /// <summary>How long to collect updates after the first one in a batch.</summary>
    private readonly TimeSpan _window = window;

    /// <summary>The scheduler that times each window.</summary>
    private readonly IScheduler _scheduler = scheduler;

    /// <inheritdoc/>
    public IDisposable Subscribe(IObserver<IList<ReactivePlotUpdate>> observer)
    {
        ArgumentExceptionHelper.ThrowIfNull(observer);
        var collector = new Collector(observer, _window, _scheduler);
        collector.Attach(_source.Subscribe(collector));
        return collector;
    }

    /// <summary>Collects the updates of one subscription.</summary>
    /// <param name="observer">The observer that receives the batches.</param>
    /// <param name="window">How long to collect updates after the first one in a batch.</param>
    /// <param name="scheduler">The scheduler that times each window.</param>
    [DebuggerDisplay("Collector: {_pending.Count} waiting")]
    private sealed class Collector(IObserver<IList<ReactivePlotUpdate>> observer, TimeSpan window, IScheduler scheduler) : IObserver<ReactivePlotUpdate>, IDisposable
    {
        /// <summary>Guards the state. It is held during delivery, so that a later batch or the end cannot overtake a batch.</summary>
        private readonly Lock _gate = new();

        /// <summary>The timer of the open window.</summary>
        private readonly SerialDisposable _timer = new();

        /// <summary>The subscription to the source.</summary>
        private readonly SerialDisposable _subscription = new();

        /// <summary>The updates that wait for the window to close.</summary>
        private List<ReactivePlotUpdate> _pending = [];

        /// <summary>Whether the source has ended or the subscription was disposed.</summary>
        private bool _stopped;

        /// <summary>Keeps the subscription to the source, so that it can be disposed.</summary>
        /// <param name="subscription">The subscription.</param>
        public void Attach(IDisposable subscription) => _subscription.Disposable = subscription;

        /// <inheritdoc/>
        public void OnNext(ReactivePlotUpdate value)
        {
            lock (_gate)
            {
                if (_stopped)
                {
                    return;
                }

                _pending.Add(value);
                if (_pending.Count > 1)
                {
                    return;
                }
            }

            _timer.Disposable = scheduler.Schedule(window, CloseWindow);
        }

        /// <inheritdoc/>
        public void OnError(Exception error)
        {
            lock (_gate)
            {
                if (_stopped)
                {
                    return;
                }

                _stopped = true;
                observer.OnError(error);
            }

            _timer.Dispose();
        }

        /// <inheritdoc/>
        public void OnCompleted()
        {
            lock (_gate)
            {
                if (_stopped)
                {
                    return;
                }

                Deliver();
                _stopped = true;
                observer.OnCompleted();
            }

            _timer.Dispose();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            lock (_gate)
            {
                _stopped = true;
            }

            _timer.Dispose();
            _subscription.Dispose();
        }

        /// <summary>Delivers the collected updates when the window closes.</summary>
        private void CloseWindow()
        {
            lock (_gate)
            {
                if (_stopped)
                {
                    return;
                }

                Deliver();
            }
        }

        /// <summary>Delivers the collected updates, if there are any. The caller holds the lock.</summary>
        private void Deliver()
        {
            if (_pending.Count == 0)
            {
                return;
            }

            var batch = _pending;
            _pending = [];
            observer.OnNext(batch);
        }
    }
}
