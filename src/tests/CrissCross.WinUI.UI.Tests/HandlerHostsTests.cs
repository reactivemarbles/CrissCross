// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="HandlerHosts"/> compares names.</summary>
public sealed class HandlerHostsTests
{
    /// <summary>A window and a listener are found by their exact name.</summary>
    /// <param name="requested">The requested name.</param>
    /// <param name="expected">Whether "main" has this name.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("main", true)]
    [Arguments("Main", false)]
    [Arguments("", false)]
    public async Task HasName_ComparesTheExactName(string requested, bool expected)
    {
        await Assert.That(HandlerHosts.HasName(new TestMessageWindow("main"), requested)).IsEqualTo(expected);
        await Assert.That(HandlerHosts.HasName(new TestMessageListener { Name = "main" }, requested)).IsEqualTo(expected);
    }

    /// <summary>Another object has no name, not even an empty one.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HasName_OfAnotherObject_IsFalse() =>
        await Assert.That(HandlerHosts.HasName("main", string.Empty)).IsFalse();
}
