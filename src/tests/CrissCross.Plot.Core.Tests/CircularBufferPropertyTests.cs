// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Collections;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="CircularBuffer{T}"/> against a plain list that drops its oldest item when full.</summary>
public sealed class CircularBufferPropertyTests
{
    /// <summary>The largest capacity to try.</summary>
    private const int MaximumCapacity = 6;

    /// <summary>The most changes to make in one run.</summary>
    private const int MaximumSteps = 30;

    /// <summary>The largest item, kept small so that repeats are common.</summary>
    private const int MaximumItem = 9;

    /// <summary>How many times more often to add than to make any other change, so that the buffer wraps.</summary>
    private const int AddWeight = 3;

    /// <summary>The changes a run can make.</summary>
    private enum Change
    {
        /// <summary>Adds an item at the end.</summary>
        Add = 0,

        /// <summary>Removes the item at an index.</summary>
        RemoveAt = 1,

        /// <summary>Inserts an item at an index.</summary>
        Insert = 2,

        /// <summary>Replaces the item at an index.</summary>
        Replace = 3,

        /// <summary>Removes the first matching item.</summary>
        Remove = 4,

        /// <summary>Removes everything.</summary>
        Clear = 5,
    }

    /// <summary>Checks the buffer holds the same items as the list after every change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchAList()
    {
        var change = Gen.Frequency(
            (AddWeight, Gen.Const(Change.Add)),
            (1, Gen.OneOf(Change.RemoveAt, Change.Insert, Change.Replace, Change.Remove)),
            (1, Gen.Enum<Change>()));
        var steps = Gen.Select(change, Gen.Int[0, MaximumCapacity], Gen.Int[0, MaximumItem]).Array[1, MaximumSteps];

        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, MaximumCapacity], steps), static input =>
        {
            var (capacity, steps) = input;
            var buffer = new CircularBuffer<int>(capacity);
            var model = new List<int>();
            return Array.TrueForAll(steps, step => Apply(buffer, model, step.Item1, step.Item2, step.Item3) && Matches(buffer, model));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes one change to both the buffer and the list.</summary>
    /// <param name="buffer">The buffer.</param>
    /// <param name="model">The list.</param>
    /// <param name="change">The change.</param>
    /// <param name="position">Picks the index.</param>
    /// <param name="item">The item.</param>
    /// <returns>Whether both reported the same outcome.</returns>
    private static bool Apply(CircularBuffer<int> buffer, List<int> model, Change change, int position, int item)
    {
        if (change == Change.Clear)
        {
            buffer.Clear();
            model.Clear();
            return true;
        }

        if (change == Change.Remove)
        {
            return buffer.Remove(item) == model.Remove(item);
        }

        if (change == Change.Add || model.Count == 0)
        {
            buffer.Add(item);
            InsertInto(model, buffer.Capacity, model.Count, item);
            return true;
        }

        var index = position % model.Count;
        if (change == Change.RemoveAt)
        {
            buffer.RemoveAt(index);
            model.RemoveAt(index);
        }
        else if (change == Change.Insert)
        {
            buffer.Insert(index, item);
            InsertInto(model, buffer.Capacity, index, item);
        }
        else
        {
            buffer[index] = item;
            model[index] = item;
        }

        return true;
    }

    /// <summary>Inserts into the list, first dropping the oldest item if the list is full.</summary>
    /// <param name="model">The list.</param>
    /// <param name="capacity">The most items to keep.</param>
    /// <param name="index">The index.</param>
    /// <param name="item">The item.</param>
    private static void InsertInto(List<int> model, int capacity, int index, int item)
    {
        if (model.Count == capacity)
        {
            model.RemoveAt(0);
        }

        model.Insert(Math.Min(index, model.Count), item);
    }

    /// <summary>Compares everything the buffer shows with the list.</summary>
    /// <param name="buffer">The buffer.</param>
    /// <param name="model">The list.</param>
    /// <returns>Whether they match.</returns>
    private static bool Matches(CircularBuffer<int> buffer, List<int> model)
    {
        var copy = new int[model.Count + 1];
        buffer.CopyTo(copy, 1);
        return buffer.Count == model.Count
            && buffer.IsEmpty == (model.Count == 0)
            && buffer.IsFull == (model.Count == buffer.Capacity)
            && buffer.SequenceEqual(model)
            && buffer.ToArray().SequenceEqual(model)
            && copy.AsSpan(1).SequenceEqual(model.ToArray())
            && buffer.IndexOf(MaximumItem) == model.IndexOf(MaximumItem);
    }
}
