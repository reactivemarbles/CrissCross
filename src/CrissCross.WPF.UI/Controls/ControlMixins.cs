// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides reactive projections over a changing collection of WPF tree items.</summary>
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public static class ControlMixins
{
    /// <summary>Extends streams that report the root items of a reactive tree.</summary>
    /// <param name="list">The stream of root collections. A null collection represents an empty tree.</param>
    extension(IObservable<IEnumerable<ReactiveTreeItem>> list)
    {
        /// <summary>Projects each root or descendant to its own observable and merges the updates.</summary>
        /// <typeparam name="T">The type of update each item's observable produces.</typeparam>
        /// <param name="selector">The function that chooses an observable for an item. Return null to ignore the item.</param>
        /// <returns>A stream that skips the first value of each selected observable.</returns>
        /// <exception cref="ArgumentNullException">The root stream or <paramref name="selector"/> is null.</exception>
        public IObservable<T> FlattenAndSelect<T>(Func<ReactiveTreeItem, IObservable<T>> selector)
        {
#if NET8_0_OR_GREATER
            ThrowHelper.ThrowIfNull(list, nameof(list));
            ThrowHelper.ThrowIfNull(selector, nameof(selector));
#else
            if (list is null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            if (selector is null)
            {
                throw new ArgumentNullException(nameof(selector));
            }
#endif

            return list.Flatten().SelectMany(item => selector(item)?.Skip(1) ?? Observable.Empty<T>());
        }

        /// <summary>Follows the latest root collection and drops the prior tree stream when roots change.</summary>
        /// <returns>A stream of root items and their descendants.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private IObservable<ReactiveTreeItem> Flatten() =>
            list.Select(static items => FlattenItems(items ?? Enumerable.Empty<ReactiveTreeItem>())).SwitchTo();
    }

    /// <summary>Merges the subtree streams for the supplied roots.</summary>
    /// <param name="items">The roots to watch. Null entries are skipped.</param>
    /// <returns>The merged stream, or an empty stream when there are no roots to watch.</returns>
    private static IObservable<ReactiveTreeItem> FlattenItems(IEnumerable<ReactiveTreeItem> items)
    {
        List<IObservable<ReactiveTreeItem>> streams = [];
        foreach (var item in items)
        {
            if (item is not null)
            {
                streams.Add(FlattenItem(item));
            }
        }

        return streams.Count == 0 ? Observable.Empty<ReactiveTreeItem>() : streams.Merge();
    }

    /// <summary>Emits a root item, then switches to the latest child collection whenever it changes.</summary>
    /// <param name="item">The root of the subtree to watch.</param>
    /// <returns>The root followed by the stream of descendants.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<ReactiveTreeItem> FlattenItem(ReactiveTreeItem item) =>
        Observable
            .Return(item)
            .Concat(
                item.Children.CurrentItems.Select(static children =>
                        FlattenItems(children ?? Enumerable.Empty<ReactiveTreeItem>()))
                    .SwitchTo());
}
