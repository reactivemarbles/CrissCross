// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the Unix timestamps of <see cref="DateTimeExtensions"/>.</summary>
public sealed class DateTimeExtensionsTests
{
    /// <summary>A timestamp counts from 1970 in UTC, and leaves out the fraction of its unit.</summary>
    /// <param name="text">The instant.</param>
    /// <param name="seconds">The expected seconds.</param>
    /// <param name="milliseconds">The expected milliseconds.</param>
    /// <param name="microseconds">The expected microseconds.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("1970-01-01T00:00:00+00:00", 0L, 0L, 0L)]
    [Arguments("1970-01-01T00:00:01.5000019+00:00", 1L, 1_500L, 1_500_001L)]
    [Arguments("1970-01-01T02:00:01+02:00", 1L, 1_000L, 1_000_000L)]
    [Arguments("1969-12-31T23:59:58.5000000+00:00", -1L, -1_500L, -1_500_000L)]
    [Arguments("2001-09-09T01:46:40+00:00", 1_000_000_000L, 1_000_000_000_000L, 1_000_000_000_000_000L)]
    public async Task Timestamps_CountFromTheUnixEpoch(string text, long seconds, long milliseconds, long microseconds)
    {
        var instant = DateTimeOffset.Parse(text, CultureInfo.InvariantCulture);

        await Assert.That(instant.GetTimestamp()).IsEqualTo(seconds);
        await Assert.That(instant.GetMillisTimestamp()).IsEqualTo(milliseconds);
        await Assert.That(instant.GetMicroTimestamp()).IsEqualTo(microseconds);
    }
}
