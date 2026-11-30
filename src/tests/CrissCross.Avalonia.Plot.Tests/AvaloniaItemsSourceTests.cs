// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Verifies the zero-copy legend facade required by Avalonia's items controls.</summary>
[NotInParallel]
public sealed class AvaloniaItemsSourceTests
{
    /// <summary>An offset beyond the destination array.</summary>
    private const int InvalidCopyOffset = 2;

    /// <summary>The bounded wait for queued UI collection notifications.</summary>
    private const int NotificationTimeoutSeconds = 10;

    /// <summary>Verifies indexing, enumeration, copying and source notifications use the live collection.</summary>
    /// <returns>The asynchronous test.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LegendItems_ExposeLiveSourceAndForwardNotifications() =>
        PlotTestApp.RunAsync(async () =>
        {
            using var vm = new LiveChartViewModel(new Grid());
            using var updates = new Signal<ReactivePlotUpdate>();
            var key = new PlotSeriesKey("legend", 0);
            var items = vm.PlotLineItems;
            var observable = (INotifyCollectionChanged)items;
            var notifications = 0;
            var firstNotification = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var removalNotification = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            NotifyCollectionChangedEventHandler handler = (_, _) =>
            {
                notifications++;
                _ = firstNotification.TrySetResult();
            };
            NotifyCollectionChangedEventHandler removalHandler = (_, _) => removalNotification.TrySetResult();
            observable.CollectionChanged += handler;
            var subscribedNotifications = 0;
            using (var connection = new ReactivePlotBinder().Bind(
                vm,
                [ReactivePlotSource.FromUpdates(key, PlotType.Scatter, updates)],
                new() { UiScheduler = ImmediateScheduler.Instance }))
            {
                updates.OnNext(new(key, PlotType.Scatter, ReactivePlotUpdateKind.Append, [0D], [1D], PlotXAxisKind.Numeric, 0));
                await Assert.That(items.Count).IsEqualTo(1);
                await Assert.That(items[0]).IsSameReferenceAs(vm.PlotLinesCollectionUI[0]);
                await Assert.That(items.SyncRoot).IsSameReferenceAs(vm.PlotLinesCollectionUI);
                await Assert.That(items.Contains(items[0])).IsTrue();
                await Assert.That(items.Contains(null)).IsFalse();
                await Assert.That(items.IndexOf(items[0])).IsEqualTo(0);
                await Assert.That(items.IndexOf(null)).IsEqualTo(-1);
                var enumeratedCount = 0;
                object? enumeratedItem = null;
                foreach (var item in items)
                {
                    enumeratedItem = item;
                    enumeratedCount++;
                }

                await Assert.That(enumeratedCount).IsEqualTo(1);
                await Assert.That(enumeratedItem).IsSameReferenceAs(items[0]);
                var copy = new object?[items.Count];
                items.CopyTo(copy, 0);
                await Assert.That(copy[0]).IsSameReferenceAs(items[0]);
                await firstNotification.Task.WaitAsync(TimeSpan.FromSeconds(NotificationTimeoutSeconds));
                await Assert.That(notifications).IsGreaterThan(0);
                subscribedNotifications = notifications;
                observable.CollectionChanged -= handler;
                vm.PlotLinesCollectionUI.CollectionChanged += removalHandler;
            }

            await removalNotification.Task.WaitAsync(TimeSpan.FromSeconds(NotificationTimeoutSeconds));
            vm.PlotLinesCollectionUI.CollectionChanged -= removalHandler;
            await Assert.That(items.Count).IsEqualTo(0);
            await Assert.That(notifications).IsEqualTo(subscribedNotifications);
            return true;
        });

    /// <summary>Verifies consumers cannot mutate the view independently of the typed source.</summary>
    /// <returns>The asynchronous test.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LegendItems_RejectMutations() =>
        PlotTestApp.RunAsync(async () =>
        {
            using var vm = new LiveChartViewModel(new Grid());
            var items = vm.PlotLineItems;
            await Assert.That(items.IsReadOnly).IsTrue();
            await Assert.That(items.IsFixedSize).IsTrue();
            await Assert.That(items.IsSynchronized).IsFalse();
            await Assert.That(() => items.Add(null)).Throws<NotSupportedException>();
            await Assert.That(() => items.Insert(0, null)).Throws<NotSupportedException>();
            await Assert.That(() => items.Remove(null)).Throws<NotSupportedException>();
            await Assert.That(() => items.RemoveAt(0)).Throws<NotSupportedException>();
            await Assert.That(() => items.Clear()).Throws<NotSupportedException>();
            await Assert.That(() => items[0] = null).Throws<NotSupportedException>();
            return true;
        });

    /// <summary>Verifies copy operations reject invalid array shapes and offsets.</summary>
    /// <returns>The asynchronous test.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task LegendItems_CopyToValidatesDestination() =>
        PlotTestApp.RunAsync(async () =>
        {
            using var vm = new LiveChartViewModel(new Grid());
            var items = vm.PlotLineItems;
            await Assert.That(() => items.CopyTo(null!, 0)).Throws<ArgumentNullException>();
            await Assert.That(() => items.CopyTo(Array.CreateInstance(typeof(object), [1, 1]), 0)).Throws<ArgumentException>();
            await Assert.That(() => items.CopyTo(Array.CreateInstance(typeof(object), [1], [1]), 0)).Throws<ArgumentException>();
            await Assert.That(() => items.CopyTo(new object[1], -1)).Throws<ArgumentException>();
            await Assert.That(() => items.CopyTo(new object[1], InvalidCopyOffset)).Throws<ArgumentException>();
            return true;
        });
}
