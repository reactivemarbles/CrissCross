// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Tests;

/// <summary>Tests for EventSignal.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class EventSignalTests
{
    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that subscription forwards the original event data and that repeated disposal removes the handler once.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task From_ForwardsEventArgsAndUnsubscribesDeterministically()
    {
        // Arrange
        var source = new EventSource();
        var received = new List<TestEventArgs>();
        var args = new TestEventArgs("first");
        var afterDisposeArgs = new TestEventArgs("after-dispose");
        var observable = CreateEventSignal(source);

        // Act
        var subscription = observable.Subscribe(received.Add);
        source.Raise(args);
        subscription.Dispose();
        subscription.Dispose();
        source.Raise(afterDisposeArgs);

        // Assert
        await Assert.That(source.AddCount).IsEqualTo(1);
        await Assert.That(source.RemoveCount).IsEqualTo(1);
        await Assert.That(received.Count).IsEqualTo(1);
        await Assert.That(ReferenceEquals(received[0], args)).IsTrue();
    }

    /// <summary>Wraps the test event as an observable that registers and removes its handler.</summary>
    /// <param name="source">The test source whose event to observe.</param>
    /// <returns>An observable that emits the event data.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<TestEventArgs> CreateEventSignal(EventSource source) =>
        EventSignal.From<TestEventArgs>(source.AddHandler, source.RemoveHandler);

    /// <summary>Carries the text used to distinguish event instances in this test.</summary>
    [System.Diagnostics.DebuggerDisplay("TestEventArgs: {Value}")]
    public sealed class TestEventArgs : EventArgs
    {
        /// <summary>Initializes a new instance of the <see cref="TestEventArgs"/> class.</summary>
        /// <param name="value">The text to carry with the event.</param>
        public TestEventArgs(string value) => Value = value;

        /// <summary>Gets the text carried by the event.</summary>
        public string Value { get; }
    }

    /// <summary>Raises test events and counts registration and removal attempts.</summary>
    [System.Diagnostics.DebuggerDisplay("EventSource: {AddCount}")]
    public sealed class EventSource
    {
        /// <summary>The handlers that currently receive raised test events.</summary>
        private EventHandler<TestEventArgs>? _raised;

        /// <summary>Occurs when the test source publishes event data.</summary>
        public event EventHandler<TestEventArgs> Raised
        {
            add
            {
                AddCount++;
                _raised += value;
            }

            remove
            {
                RemoveCount++;
                _raised -= value;
            }
        }

        /// <summary>Gets the number of times a handler was added.</summary>
        public int AddCount { get; private set; }

        /// <summary>Gets the number of times a handler was removed.</summary>
        public int RemoveCount { get; private set; }

        /// <summary>Registers a handler and counts the addition.</summary>
        /// <param name="handler">The handler to subscribe.</param>
        public void AddHandler(EventHandler<TestEventArgs> handler) => Raised += handler;

        /// <summary>Unregisters a handler and counts the removal attempt.</summary>
        /// <param name="handler">The handler to unsubscribe.</param>
        public void RemoveHandler(EventHandler<TestEventArgs> handler) => Raised -= handler;

        /// <summary>Sends the event data to the registered handlers.</summary>
        /// <param name="args">The original event data to forward.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Raise(TestEventArgs args) => _raised?.Invoke(this, args);
    }
}
