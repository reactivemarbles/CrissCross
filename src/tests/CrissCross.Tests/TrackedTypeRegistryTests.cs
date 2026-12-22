// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks which types the settings registry answers for.</summary>
public sealed class TrackedTypeRegistryTests
{
    /// <summary>Checks a derived type does not get its base type's accessors, so the tracker reads it by reflection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGet_MatchesTheExactType()
    {
        await Assert.That(TrackedTypeRegistry.TryGet(typeof(TrackedShape), out _)).IsTrue();
        await Assert.That(TrackedTypeRegistry.TryGet(new UnmarkedShape().GetType(), out var accessors)).IsFalse();
        await Assert.That(accessors).IsNull();
    }

    /// <summary>Checks a second registration replaces the first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_ReplacesEarlierAccessors()
    {
        var first = new TrackedTypeAccessors(null, [], [], []);
        var second = new TrackedTypeAccessors(null, [], [], []);

        TrackedTypeRegistry.Register(typeof(TrackedTypeRegistryTests), first);
        TrackedTypeRegistry.Register(typeof(TrackedTypeRegistryTests), second);
        _ = TrackedTypeRegistry.TryGet(typeof(TrackedTypeRegistryTests), out var found);

        await Assert.That(found).IsSameReferenceAs(second);
    }

    /// <summary>Checks missing arguments are rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingArguments_Throw()
    {
        var accessors = new TrackedTypeAccessors(null, [], [], []);

        await Assert.That(() => TrackedTypeRegistry.Register(null!, accessors)).Throws<ArgumentNullException>();
        await Assert.That(static () => TrackedTypeRegistry.Register(typeof(string), null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => TrackedTypeRegistry.TryGet(null!, out _)).Throws<ArgumentNullException>();
    }

    /// <summary>A derived type with no attributes of its own.</summary>
    private sealed class UnmarkedShape : TrackedShape;
}
