// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks chip groups for any chips, including repeated keys.</summary>
public sealed class ChipGroupStatePropertyTests
{
    /// <summary>The most chips.</summary>
    private const int MaximumChips = 6;

    /// <summary>Checks the selected and removable chips and lookup by key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_SplitsTheChips()
    {
        var chip = Gen.Select(
            Gen.OneOf("a", "A", "b"),
            Gen.Bool,
            Gen.Bool,
            static (key, selected, removable) => new ChipModel(key, "Chip", new() { IsSelected = selected, IsRemovable = removable }));
        var inputs = Gen.Select(chip.Array[0, MaximumChips], Gen.Enum<ChipGroupSelectionMode>(), Gen.OneOf("a", "A", "missing"));

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (chips, mode, key) = input;
            var state = new ChipGroupState(chips, mode);
            var selected = Array.FindAll(chips, static candidate => candidate.IsSelected);
            return state.Chips.SequenceEqual(chips)
                && new ChipGroupState(new Queue<ChipModel>(chips)).Chips.SequenceEqual(chips)
                && state.SelectedChips.SequenceEqual(selected)
                && state.HasSelection == selected.Length > 0
                && state.RemovableChips.SequenceEqual(Array.FindAll(chips, static candidate => candidate.IsRemovable))
                && state.CanSelectMultiple == (mode == ChipGroupSelectionMode.Multiple)
                && ReferenceEquals(state.GetChip(key), Array.Find(chips, candidate => candidate.Key == key));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
