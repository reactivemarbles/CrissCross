// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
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

    /// <summary>The maximum time to wait for an animation to complete.</summary>
    private const int CompletionTimeoutSeconds = 10;

    /// <summary>The number of frames in the test GIF.</summary>
    private const int ExpectedFrameCount = 2;

    /// <summary>The number of playback starts after restarting.</summary>
    private const int ExpectedStarts = 2;

    /// <summary>The number of frame changes after showing and rewinding.</summary>
    private const int ExpectedRewindChanges = 2;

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

    /// <summary>A run displays both frames, completes, and can start again from the beginning.</summary>
    /// <param name="cacheFrames">Whether to cache decoded frames.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Play_CompletesAndRestarts(bool cacheFrames)
    {
        var restartStarts = 0;
        await WinUiThread.Run(async () =>
        {
            await using var stream = Sequence().ToStream();
            var image = new Microsoft.UI.Xaml.Controls.Image();
            using var animator = await ImageAnimator.CreateAsync(stream, default, image, cacheFrames);
            var frames = new List<int>();
            var starts = 0;
            var completions = 0;
            var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var second = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            animator.CurrentFrameChanged += (_, _) => frames.Add(animator.CurrentFrameIndex);
            animator.AnimationStarted += (_, _) => starts++;
            animator.AnimationCompleted += (_, _) =>
            {
                completions++;
                _ = (completions == 1 ? first : second).TrySetResult();
            };

            animator.Play();
            await first.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            await Assert.That(animator.FrameCount).IsEqualTo(ExpectedFrameCount);
            await Assert.That(animator.IsComplete).IsTrue();
            await Assert.That(frames.Contains(1)).IsTrue();
            await Assert.That(starts).IsEqualTo(1);

            animator.Play();
            await second.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
            restartStarts = starts;
            await Assert.That(animator.IsComplete).IsTrue();
            await Assert.That(stream.CanRead).IsTrue();
        });
        await Assert.That(restartStarts).IsEqualTo(ExpectedStarts);
    }

    /// <summary>Showing and rewinding a stopped animation keeps it paused at its first frame.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Rewind_LeavesStoppedAnimationOnFirstFrame()
    {
        var rewindChanges = 0;
        await WinUiThread.Run(async () =>
        {
            await using var stream = Sequence().ToStream();
            var image = new Microsoft.UI.Xaml.Controls.Image();
            using var animator = await ImageAnimator.CreateAsync(stream, default, image, false);
            var changes = 0;
            animator.CurrentFrameChanged += (_, _) => changes++;

            await animator.ShowFirstFrameAsync();
            await Assert.That(animator.IsPaused).IsTrue();
            await Assert.That(animator.CurrentFrameIndex).IsEqualTo(0);
            await Assert.That(animator.IsComplete).IsFalse();

            animator.Rewind();
            rewindChanges = changes;
            await Assert.That(animator.CurrentFrameIndex).IsEqualTo(0);
            await Assert.That(animator.IsPaused).IsTrue();
            await animator.ShowFirstFrameAsync();
        });
        await Assert.That(rewindChanges).IsEqualTo(ExpectedRewindChanges);
    }

    /// <summary>Creates a two-frame GIF with short, nonzero frame delays.</summary>
    /// <returns>The GIF builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static GifBuilder Sequence() => new GifBuilder(".")
        .Control(GifFrameDisposalMethod.None, 1)
        .Frame("0")
        .Control(GifFrameDisposalMethod.None, 1)
        .Frame("1");

    /// <summary>Reads a GIF with a repeat count.</summary>
    /// <param name="repeatCount">The count.</param>
    /// <returns>The description of the GIF.</returns>
    private static async Task<GifDataStream> Read(byte repeatCount)
    {
        await using var stream = new GifBuilder(".").Application("NETSCAPE2.0", 1, repeatCount, 0).ToStream();
        return await GifDataStream.ReadAsync(stream);
    }
}
