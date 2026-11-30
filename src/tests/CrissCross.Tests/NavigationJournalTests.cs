// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests for platform-neutral navigation journal operations used by UI navigation controls.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class NavigationJournalTests
{
    /// <summary>Provides the orders journal entry.</summary>
    private const string OrdersEntry = "orders";

    /// <summary>Provides the details journal entry.</summary>
    private const string DetailsEntry = "details";

    /// <summary>Provides the expected details entry index.</summary>
    private const int ExpectedDetailsEntryIndex = 2;

    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that moving back and forward does not discard later history until a new destination is recorded.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Record_BackAndForward_PreservesForwardEntryUntilNewNavigation()
    {
        var journal = new List<string>();
        var currentIndex = -1;

        NavigationJournal.Record(journal, ref currentIndex, "home");
        NavigationJournal.Record(journal, ref currentIndex, OrdersEntry);
        NavigationJournal.Record(journal, ref currentIndex, DetailsEntry);

        var canMoveBack = NavigationJournal.TryMoveBack(journal, currentIndex, out var backIndex, out var backEntryId);
        var canMoveForward = NavigationJournal.TryMoveForward(
            journal,
            backIndex,
            out var forwardIndex,
            out var forwardEntryId);

        await Assert.That(canMoveBack).IsTrue();
        await Assert.That(backIndex).IsEqualTo(1);
        await Assert.That(backEntryId).IsEqualTo(OrdersEntry);
        await Assert.That(NavigationJournal.CanGoForward(journal, backIndex)).IsTrue();
        await Assert.That(canMoveForward).IsTrue();
        await Assert.That(forwardIndex).IsEqualTo(ExpectedDetailsEntryIndex);
        await Assert.That(forwardEntryId).IsEqualTo(DetailsEntry);
    }

    /// <summary>Verifies that recording a destination after moving back discards the previous forward entries.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Record_AfterBack_TruncatesForwardEntries()
    {
        var journal = new List<string>();
        var currentIndex = -1;

        NavigationJournal.Record(journal, ref currentIndex, "home");
        NavigationJournal.Record(journal, ref currentIndex, OrdersEntry);
        NavigationJournal.Record(journal, ref currentIndex, DetailsEntry);
        _ = NavigationJournal.TryMoveBack(journal, currentIndex, out currentIndex, out _);

        NavigationJournal.Record(journal, ref currentIndex, "settings");

        await Assert.That(currentIndex).IsEqualTo(ExpectedDetailsEntryIndex);
        await Assert.That(journal).IsEquivalentTo(["home", OrdersEntry, "settings"]);
        await Assert.That(NavigationJournal.CanGoForward(journal, currentIndex)).IsFalse();
    }

    /// <summary>Verifies that trying to move back from the first entry fails without changing the index.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task TryMoveBack_AtFirstEntry_ReturnsFalseAndKeepsIndex()
    {
        var journal = new List<string>();
        var currentIndex = -1;

        NavigationJournal.Record(journal, ref currentIndex, "home");

        var canMoveBack = NavigationJournal.TryMoveBack(journal, currentIndex, out var backIndex, out var backEntryId);

        await Assert.That(canMoveBack).IsFalse();
        await Assert.That(backIndex).IsEqualTo(0);
        await Assert.That(backEntryId).IsNull();
    }
}
