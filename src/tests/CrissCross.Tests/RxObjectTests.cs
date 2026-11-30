// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Tests;

/// <summary>Tests for RxObject class.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class RxObjectTests
{
    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that the default name is the runtime type's fully qualified name.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Name_ReturnsFullTypeName()
    {
        // Arrange
        using var rxObject = new TestRxObject();

        // Assert
        await Assert.That(rxObject.Name).IsEqualTo(typeof(TestRxObject).FullName);
    }

    /// <summary>Verifies that the object exposes an assigned display name.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DisplayName_CanBeSetAndRetrieved()
    {
        // Arrange
        using var rxObject = new TestRxObject();
        const string expectedDisplayName = "Test Display Name";

        // Act
        rxObject.DisplayName = expectedDisplayName;

        // Assert
        await Assert.That(rxObject.DisplayName).IsEqualTo(expectedDisplayName);
    }

    /// <summary>Verifies that a new reactive object has no display name.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DisplayName_IsNullByDefault()
    {
        // Arrange & Act
        using var rxObject = new TestRxObject();

        // Assert
        await Assert.That(rxObject.DisplayName).IsNull();
    }

    /// <summary>Verifies that a new reactive object does not report disposal.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task IsDisposed_IsFalseByDefault()
    {
        // Arrange & Act
        using var rxObject = new TestRxObject();

        // Assert
        await Assert.That(rxObject.IsDisposed).IsFalse();
    }

    /// <summary>Verifies that the object reports disposal after its disposal method runs.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task IsDisposed_IsTrueAfterDispose()
    {
        // Arrange
        var rxObject = new TestRxObject();

        // Act
        rxObject.Dispose();

        // Assert
        await Assert.That(rxObject.IsDisposed).IsTrue();
    }

    /// <summary>Verifies that repeated disposal succeeds and leaves the object marked as disposed.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Dispose_CanBeCalledMultipleTimes()
    {
        // Arrange
        var rxObject = new TestRxObject();

        // Act
        rxObject.Dispose();
        rxObject.Dispose();

        // Assert
        await Assert.That(rxObject.IsDisposed).IsTrue();
    }

    /// <summary>Verifies that disposing the reactive object also disposes resources it owns.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Disposables_AreDisposedWhenObjectIsDisposed()
    {
        // Arrange
        var rxObject = new TestRxObject();
        var wasDisposed = false;
        var disposable = new ActionDisposable(() => wasDisposed = true);
        rxObject.GetDisposables().Add(disposable);

        // Act
        rxObject.Dispose();

        // Assert
        await Assert.That(wasDisposed).IsTrue();
    }

    /// <summary>Verifies that the navigated-from hook does not dispose the object by default.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigatedFrom_CanBeCalled()
    {
        // Arrange
        var rxObject = new TestRxObject();
        var eventArgs = new ViewModelNavigationEventArgs(
            rxObject,
            null,
            NavigationType.New,
            null,
            "test");

        // Act & Assert - should not throw
        rxObject.WhenNavigatedFrom(eventArgs);
        await Assert.That(rxObject.IsDisposed).IsFalse();
    }

    /// <summary>Verifies that the navigated-to hook does not dispose the object by default.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigatedTo_CanBeCalled()
    {
        // Arrange
        var rxObject = new TestRxObject();
        var disposables = new CompositeDisposable();
        var eventArgs = new ViewModelNavigationEventArgs(
            null,
            rxObject,
            NavigationType.New,
            null,
            "test");

        // Act & Assert - should not throw
        rxObject.WhenNavigatedTo(eventArgs, disposables);
        await Assert.That(rxObject.IsDisposed).IsFalse();
    }

    /// <summary>Verifies that the hook called before navigation does not dispose the object by default.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigating_CanBeCalled()
    {
        // Arrange
        var rxObject = new TestRxObject();
        var eventArgs = new ViewModelNavigatingEventArgs(
            rxObject,
            null,
            NavigationType.New,
            null,
            "test");

        // Act & Assert - should not throw
        rxObject.WhenNavigating(eventArgs);
        await Assert.That(rxObject.IsDisposed).IsFalse();
    }

    /// <summary>Verifies that changing the display name raises a property change notification for that property.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PropertyChanged_IsRaisedWhenDisplayNameChanges()
    {
        // Arrange
        using var rxObject = new TestRxObject();
        var propertyChangedRaised = false;
        rxObject.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName != nameof(RxObject.DisplayName))
            {
                return;
            }

            propertyChangedRaised = true;
        };

        // Act
        rxObject.DisplayName = "New Name";

        // Assert - PropertyChanged should be raised synchronously
        await Assert.That(propertyChangedRaised).IsTrue();
    }

    /// <summary>Verifies that the object can be used through the reactive object interface.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RxObject_ImplementsIRxObject()
    {
        // Arrange & Act
        var rxObject = new TestRxObject();

        // Assert
        await Assert.That(rxObject).IsAssignableTo<IRxObject>();
    }

    /// <summary>Verifies that callers can dispose the reactive object through <see cref="IDisposable"/>.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RxObject_ImplementsIDisposable()
    {
        // Arrange & Act
        var rxObject = new TestRxObject();

        // Assert
        await Assert.That(rxObject).IsAssignableTo<IDisposable>();
    }

    /// <summary>Test implementation of RxObject.</summary>
    private sealed class TestRxObject : RxObject
    {
        /// <summary>Exposes the owned resources so tests can register a disposable.</summary>
        /// <returns>The collection disposed with the reactive object.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CompositeDisposable GetDisposables() => Disposables;
    }
}
