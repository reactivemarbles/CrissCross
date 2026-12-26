// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Checks the configurations of a <see cref="Tracker"/>.</summary>
public sealed class TrackerTests
{
    /// <summary>A derived type starts with a copy of the configuration of its base type.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Configure_CopiesTheBaseType()
    {
        var tracker = new Tracker(new JsonFileStore(System.IO.Path.GetTempPath()));
        var configuration = tracker.Configure(typeof(ArgumentException));
        _ = configuration.Properties<ArgumentException>(static exception => new { exception.HResult });

        var derived = tracker.Configure(typeof(ArgumentNullException));

        await Assert.That(derived.TargetType).IsEqualTo(typeof(ArgumentNullException));
        await Assert.That(derived.TrackedProperties.Keys).Contains(nameof(Exception.HResult));
        await Assert.That(derived.TrackedProperties).IsNotSameReferenceAs(configuration.TrackedProperties);
    }
}
