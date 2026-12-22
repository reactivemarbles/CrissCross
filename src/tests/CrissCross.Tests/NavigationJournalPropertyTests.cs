// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Compares the journal with the two stacks a browser keeps.</summary>
public sealed class NavigationJournalPropertyTests
{
    /// <summary>The longest sequence.</summary>
    private const int MaximumSteps = 40;

    /// <summary>The operations on a journal.</summary>
    private enum Move
    {
        /// <summary>Visit a new entry.</summary>
        Record = 0,

        /// <summary>Go back.</summary>
        Back = 1,

        /// <summary>Go forward.</summary>
        Forward = 2,

        /// <summary>Clear the journal.</summary>
        Clear = 3,
    }

    /// <summary>Checks any sequence of visits and moves behaves like a browser's back and forward buttons.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySequence_BehavesLikeABrowser()
    {
        var moves = Gen.OneOf(Move.Record, Move.Record, Move.Record, Move.Back, Move.Back, Move.Forward, Move.Forward, Move.Clear);

        var checkedInputs = PropertyCheck.Holds(moves.Array[1, MaximumSteps], BehavesLikeBrowser);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Runs one sequence against the journal and two stacks.</summary>
    /// <param name="moves">The operations.</param>
    /// <returns>Whether both agreed after every step.</returns>
    private static bool BehavesLikeBrowser(Move[] moves)
    {
        var journal = new List<string>();
        var index = -1;
        var back = new Stack<string>();
        var forward = new Stack<string>();
        for (var step = 0; step < moves.Length; step++)
        {
            if (!TryApply(moves[step], $"page-{step}", journal, ref index, back, forward)
                || journal.Count != back.Count + forward.Count
                || index != back.Count - 1
                || NavigationJournal.CanGoBack(journal, index) != back.Count > 1
                || NavigationJournal.CanGoForward(journal, index) != forward.Count > 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Applies one operation to both sides.</summary>
    /// <param name="move">The operation.</param>
    /// <param name="page">The entry to visit.</param>
    /// <param name="journal">The journal under test.</param>
    /// <param name="index">The journal's current index.</param>
    /// <param name="back">The expected current entry and those before it.</param>
    /// <param name="forward">The expected entries after the current one.</param>
    /// <returns>Whether the move returned the expected entry.</returns>
    private static bool TryApply(Move move, string page, List<string> journal, ref int index, Stack<string> back, Stack<string> forward)
    {
        switch (move)
        {
            case Move.Record:
            {
                NavigationJournal.Record(journal, ref index, page);
                back.Push(page);
                forward.Clear();
                return true;
            }

            case Move.Back:
            {
                var moved = NavigationJournal.TryMoveBack(journal, index, out index, out var entry);
                if (back.Count > 1)
                {
                    forward.Push(back.Pop());
                    return moved && entry == back.Peek();
                }

                return !moved && entry is null;
            }

            case Move.Forward:
            {
                var moved = NavigationJournal.TryMoveForward(journal, index, out index, out var entry);
                if (forward.Count > 0)
                {
                    back.Push(forward.Pop());
                    return moved && entry == back.Peek();
                }

                return !moved && entry is null;
            }

            default:
            {
                NavigationJournal.Clear(journal, ref index);
                back.Clear();
                forward.Clear();
                return true;
            }
        }
    }
}
