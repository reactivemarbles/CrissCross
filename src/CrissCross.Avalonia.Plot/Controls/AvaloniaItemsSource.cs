// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.Specialized;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Exposes an observable list through Avalonia's non-generic IList contract without copying it.</summary>
/// <typeparam name="T">The item type.</typeparam>
/// <param name="items">The source items.</param>
internal sealed class AvaloniaItemsSource<T>(QuaternaryList<T> items) : IList, INotifyCollectionChanged
    where T : notnull
{
    /// <summary>The diagnostic for attempts to modify the read-only facade.</summary>
    private const string ReadOnlyMessage = "Modify the source collection instead.";

    /// <inheritdoc/>
    public event NotifyCollectionChangedEventHandler? CollectionChanged
    {
        add => items.CollectionChanged += value;
        remove => items.CollectionChanged -= value;
    }

    /// <inheritdoc/>
    public int Count => items.Count;

    /// <inheritdoc/>
    public bool IsReadOnly => true;

    /// <inheritdoc/>
    public bool IsFixedSize => true;

    /// <inheritdoc/>
    public bool IsSynchronized => false;

    /// <inheritdoc/>
    public object SyncRoot => items;

    /// <inheritdoc/>
    public object? this[int index]
    {
        get => items[index];
        set => throw new NotSupportedException(ReadOnlyMessage);
    }

    /// <inheritdoc/>
    public bool Contains(object? value) => value is T item && items.Contains(item);

    /// <inheritdoc/>
    public int IndexOf(object? value)
    {
        for (var index = 0; index < items.Count; index++)
        {
            if (Equals(items[index], value))
            {
                return index;
            }
        }

        return -1;
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IEnumerator GetEnumerator() => ((IEnumerable)items).GetEnumerator();

    /// <inheritdoc/>
    public void CopyTo(Array array, int index)
    {
        ArgumentNullException.ThrowIfNull(array);
        if (array.Rank != 1 || array.GetLowerBound(0) != 0 || index < 0 || index > array.Length - Count)
        {
            throw new ArgumentException("A zero-based array with sufficient capacity is required.", nameof(array));
        }

        for (var offset = 0; offset < Count; offset++)
        {
            array.SetValue(items[offset], index + offset);
        }
    }

    /// <inheritdoc/>
    public int Add(object? value) => throw new NotSupportedException(ReadOnlyMessage);

    /// <inheritdoc/>
    public void Clear() => throw new NotSupportedException(ReadOnlyMessage);

    /// <inheritdoc/>
    public void Insert(int index, object? value) => throw new NotSupportedException(ReadOnlyMessage);

    /// <inheritdoc/>
    public void Remove(object? value) => throw new NotSupportedException(ReadOnlyMessage);

    /// <inheritdoc/>
    public void RemoveAt(int index) => throw new NotSupportedException(ReadOnlyMessage);
}
