// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the path operations of <see cref="UriExtensions"/>.</summary>
public sealed class UriExtensionsTests
{
    /// <summary>The last segment is removed, and an address without one stays the same.</summary>
    /// <param name="address">The address.</param>
    /// <param name="expected">The expected address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("https://example.com/a/b", "https://example.com/a/")]
    [Arguments("https://example.com/a/", "https://example.com/")]
    [Arguments("https://example.com/", "https://example.com/")]
    public async Task TrimLastSegment_RemovesOneSegment(string address, string expected) =>
        await Assert.That(new Uri(address).TrimLastSegment().ToString()).IsEqualTo(expected);

    /// <summary>The end is compared with case. A missing address ends with nothing.</summary>
    /// <param name="address">The address.</param>
    /// <param name="suffix">The suffix.</param>
    /// <param name="expected">Whether the address ends with it.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("https://example.com/icon.png", ".png", true)]
    [Arguments("https://example.com/icon.png", ".PNG", false)]
    [Arguments(null, ".png", false)]
    public async Task EndsWith_ComparesTheText(string? address, string suffix, bool expected)
    {
        var uri = address is null ? null : new Uri(address);

        await Assert.That(uri!.EndsWith(suffix)).IsEqualTo(expected);
    }

    /// <summary>Exactly one slash separates the added segments.</summary>
    /// <param name="address">The address.</param>
    /// <param name="segments">The segments to add.</param>
    /// <param name="expected">The expected address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("https://example.com/a", new[] { "b", "c" }, "https://example.com/a/b/c")]
    [Arguments("https://example.com/a/", new[] { "/b", "\\c" }, "https://example.com/a/b/c")]
    [Arguments("https://example.com", new[] { "b" }, "https://example.com/b")]
    public async Task Append_SeparatesTheSegments(string address, string[] segments, string expected) =>
        await Assert.That(new Uri(address).Append(segments).ToString()).IsEqualTo(expected);

    /// <summary>Two addresses are joined as text, and a relative one stays relative.</summary>
    /// <param name="first">The first address.</param>
    /// <param name="second">The second address.</param>
    /// <param name="expected">The expected address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("https://example.com/a/", "b/c", "https://example.com/a/b/c")]
    [Arguments("a/", "b", "a/b")]
    public async Task Append_JoinsAnAddress(string first, string second, string expected) =>
        await Assert.That(new Uri(first, UriKind.RelativeOrAbsolute).Append(new Uri(second, UriKind.Relative)).ToString()).IsEqualTo(expected);

    /// <summary>A missing or relative address is refused where the operation needs an absolute one.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Operations_WithoutAnAbsoluteAddress_Throw()
    {
        const Uri missing = null!;
        var relative = new Uri("a", UriKind.Relative);

        await Assert.That(static () => missing.TrimLastSegment()).Throws<ArgumentNullException>();
        await Assert.That(static () => missing.Append("b")).Throws<ArgumentNullException>();
        await Assert.That(() => missing.Append(relative)).Throws<ArgumentNullException>();
        await Assert.That(() => relative.Append(missing)).Throws<ArgumentNullException>();
        await Assert.That(() => relative.TrimLastSegment()).Throws<InvalidOperationException>();
        await Assert.That(() => relative.Append("b")).Throws<InvalidOperationException>();
    }
}
