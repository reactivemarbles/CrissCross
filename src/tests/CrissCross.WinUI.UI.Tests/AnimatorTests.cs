// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the playback limits of <see cref="Animator"/>.</summary>
public sealed class AnimatorTests
{
    /// <summary>The number of passes that a caller asks for.</summary>
    private const double Passes = 2.5D;

    /// <summary>The playback time that a caller asks for.</summary>
    private static readonly TimeSpan PlaybackTime = TimeSpan.FromSeconds(3);

    /// <summary>Without a setting, the GIF decides. Its zero stands for no limit.</summary>
    /// <param name="stored">The repeat count of the GIF.</param>
    /// <param name="expected">The expected number of passes, or null for no limit.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments((byte)0, null)]
    [Arguments((byte)1, 1D)]
    [Arguments((byte)7, 7D)]
    public async Task GetRepeat_FollowsTheGif(byte stored, double? expected) =>
        await Assert.That(Animator.GetRepeat(await Read(stored), default)).IsEqualTo(new(expected, null));

    /// <summary>A setting goes before the GIF.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetRepeat_PrefersTheSetting()
    {
        var metadata = await Read(1);

        await Assert.That(Animator.GetRepeat(metadata, new(Passes))).IsEqualTo(new(Passes, null));
        await Assert.That(Animator.GetRepeat(metadata, new(PlaybackTime))).IsEqualTo(new(null, PlaybackTime));
        await Assert.That(Animator.GetRepeat(metadata, RepeatBehavior.Forever)).IsEqualTo(default(GifRepeat));
    }

    /// <summary>Reads a GIF with a repeat count.</summary>
    /// <param name="repeatCount">The count.</param>
    /// <returns>The description of the GIF.</returns>
    private static async Task<GifDataStream> Read(byte repeatCount)
    {
        await using var stream = new GifBuilder(".").Application("NETSCAPE2.0", 1, repeatCount, 0).ToStream();
        return await GifDataStream.ReadAsync(stream);
    }
}
