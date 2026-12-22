// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks selection for any items, including repeated keys.</summary>
public sealed class SegmentedSelectionStatePropertyTests
{
    /// <summary>The most items.</summary>
    private const int MaximumItems = 6;

    /// <summary>Checks the selected and enabled items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_SelectsTheFirstMatch()
    {
        var item = Gen.Select(Gen.OneOf("a", "A", "b", string.Empty), Gen.Bool, static (key, enabled) => new SegmentItem(key, "Item", enabled));
        var inputs = Gen.Select(item.Array[0, MaximumItems], Gen.OneOf(null, "a", "A", "b", string.Empty, "missing"));

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (items, selected) = input;
            var state = new SegmentedSelectionState(items, selected);
            var expected = Array.Find(items, candidate => candidate.Key == selected);
            return state.Items.SequenceEqual(items)
                && new SegmentedSelectionState(new Queue<SegmentItem>(items)).Items.SequenceEqual(items)
                && ReferenceEquals(state.SelectedItem, expected)
                && state.HasSelection == expected is not null
                && state.EnabledItems.SequenceEqual(Array.FindAll(items, static candidate => candidate.IsEnabled));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
