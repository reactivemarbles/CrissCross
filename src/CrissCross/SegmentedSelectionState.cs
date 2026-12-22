// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Represents platform-neutral selection state for a segmented control.</summary>
[System.Diagnostics.DebuggerDisplay("SegmentedSelectionState: {Items}")]
public sealed class SegmentedSelectionState
{
    /// <inheritdoc />
    public SegmentedSelectionState(IEnumerable<SegmentItem> items)
        : this(items, null) { }

    /// <summary>Initializes a new instance of the <see cref="SegmentedSelectionState"/> class.</summary>
    /// <param name="items">The available segments.</param>
    /// <param name="selectedKey">The selected segment key.</param>
    public SegmentedSelectionState(IEnumerable<SegmentItem> items, string? selectedKey)
    {
        ArgumentExceptionHelper.ThrowIfNull(items);

        var capacity = (items as ICollection<SegmentItem>)?.Count ?? 0;
        var allItems = new List<SegmentItem>(capacity);
        var enabledItems = new List<SegmentItem>(capacity);
        foreach (var item in items)
        {
            allItems.Add(item);
            if (item.IsEnabled)
            {
                enabledItems.Add(item);
            }
        }

        Items = allItems;
        SelectedKey = selectedKey;
        EnabledItems = enabledItems;
        SelectedItem = selectedKey is null ? null : GetItem(selectedKey);
    }

    /// <summary>Gets the available segments.</summary>
    public IReadOnlyList<SegmentItem> Items { get; }

    /// <summary>Gets the selected segment key.</summary>
    public string? SelectedKey { get; }

    /// <summary>Gets the enabled segments.</summary>
    public IReadOnlyList<SegmentItem> EnabledItems { get; }

    /// <summary>Gets the selected segment, or <c>null</c> when no matching segment is selected.</summary>
    public SegmentItem? SelectedItem { get; }

    /// <summary>Gets a value indicating whether a segment is selected.</summary>
    public bool HasSelection => SelectedItem is not null;

    /// <summary>Gets the segment with the specified key.</summary>
    /// <param name="key">The stable segment key.</param>
    /// <returns>The matching segment, or <c>null</c> when no segment has the key.</returns>
    public SegmentItem? GetItem(string key)
    {
        foreach (var item in Items)
        {
            if (string.Equals(item.Key, key, StringComparison.Ordinal))
            {
                return item;
            }
        }

        return null;
    }
}
