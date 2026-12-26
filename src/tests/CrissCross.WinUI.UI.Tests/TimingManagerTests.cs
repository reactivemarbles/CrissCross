// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks when <see cref="TimingManager"/> moves on and stops.</summary>
public sealed class TimingManagerTests
{
    /// <summary>The delay of the frames, in milliseconds.</summary>
    private const int FrameDelay = 10;

    /// <summary>A delay in hundredths of a second.</summary>
    private const int ShortDelay = 3;

    /// <summary>The number of steps that a test takes at most.</summary>
    private const int MaximumSteps = 20;

    /// <summary>The longest wait for a step.</summary>
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <summary>Playback stops at the limit of passes or of time, whichever comes first.</summary>
    /// <param name="count">The number of passes, or null for no limit.</param>
    /// <param name="milliseconds">The playback time, or null for no limit.</param>
    /// <param name="expected">The expected number of steps to another frame.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, null, 1)]
    [Arguments(3D, null, 5)]
    [Arguments(1.5D, null, 3)]
    [Arguments(null, 30, 2)]
    [Arguments(null, 25, 2)]
    [Arguments(5D, 20, 1)]
    [Arguments(null, null, MaximumSteps)]
    public async Task Advance_StopsAtTheLimit(double? count, int? milliseconds, int expected)
    {
        TimeSpan? duration = milliseconds is { } time ? TimeSpan.FromMilliseconds(time) : null;
        var timing = Create(new(count, duration));

        await Assert.That(CountSteps(timing)).IsEqualTo(expected);
        await Assert.That(timing.IsComplete).IsEqualTo(expected < MaximumSteps);
    }

    /// <summary>A reset starts the count again.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Reset_StartsAgain()
    {
        var timing = Create(new(1, null));
        var steps = CountSteps(timing);

        timing.Reset();

        await Assert.That(timing.IsComplete).IsFalse();
        await Assert.That(CountSteps(timing)).IsEqualTo(steps);
    }

    /// <summary>The delay follows the speed, and never becomes zero.</summary>
    /// <param name="scale">The factor.</param>
    /// <param name="milliseconds">The expected delay.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, 10D)]
    [Arguments(2.5D, 25D)]
    [Arguments(0.01D, 1D)]
    [Arguments(0D, 1D)]
    public async Task GetCurrentDelay_FollowsTheScale(double scale, double milliseconds)
    {
        var timing = Create(default);
        timing.DelayScale = scale;

        await Assert.That(timing.GetCurrentDelay()).IsEqualTo(TimeSpan.FromMilliseconds(milliseconds));
    }

    /// <summary>A pass takes as long as all frames together.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PassDuration_AddsTheDelays() =>
        await Assert.That(Create(default).PassDuration).IsEqualTo(TimeSpan.FromMilliseconds(FrameDelay + FrameDelay));

    /// <summary>The factor turns the duration of a pass into the requested one, and a higher speed makes it smaller.</summary>
    /// <param name="pass">The duration of a pass in milliseconds.</param>
    /// <param name="requested">The requested duration in milliseconds, or null for none.</param>
    /// <param name="speed">The speed, or null for none.</param>
    /// <param name="expected">The expected factor.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100, null, null, 1D)]
    [Arguments(100, 200, null, 2D)]
    [Arguments(100, null, 4D, 0.25D)]
    [Arguments(100, 200, 4D, 0.5D)]
    [Arguments(100, 0, null, 1D)]
    [Arguments(100, -5, null, 1D)]
    [Arguments(0, 200, null, 1D)]
    [Arguments(100, null, 0D, 1D)]
    [Arguments(100, null, -1D, 1D)]
    [Arguments(100, null, double.NaN, 1D)]
    [Arguments(100, null, double.PositiveInfinity, 1D)]
    public async Task GetDelayScale_IgnoresInvalidRequests(int pass, int? requested, double? speed, double expected)
    {
        TimeSpan? duration = requested is { } time ? TimeSpan.FromMilliseconds(time) : null;

        await Assert.That(TimingManager.GetDelayScale(TimeSpan.FromMilliseconds(pass), duration, speed)).IsEqualTo(expected);
    }

    /// <summary>A frame without a delay is shown for a tenth of a second.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetDelays_UsesADefault()
    {
        await using var stream = new GifBuilder(".")
            .Frame("1")
            .Control(GifFrameDisposalMethod.None)
            .Frame("2")
            .Control(GifFrameDisposalMethod.None, ShortDelay)
            .Frame("3")
            .ToStream();
        var file = await GifDataStream.ReadAsync(stream);

        var delays = TimingManager.GetDelays(file.Frames!);

        await Assert.That(string.Join(' ', Array.ConvertAll(delays, static delay => (int)delay.TotalMilliseconds))).IsEqualTo("100 100 30");
    }

    /// <summary>Playback waits for each delay until it is complete.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NextAsync_PlaysToTheEnd()
    {
        var timing = Create(new(1, null));

        await Assert.That(await Next(timing)).IsTrue();
        await Assert.That(await Next(timing)).IsFalse();
        await Assert.That(await Next(timing)).IsFalse();
        await Assert.That(timing.IsComplete).IsTrue();
    }

    /// <summary>A paused step continues after playback resumes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NextAsync_WaitsWhilePaused()
    {
        var timing = Create(default);
        timing.Pause();
        timing.Pause();
        var next = Next(timing);

        await Assert.That(timing.IsPaused).IsTrue();
        await Assert.That(next.IsCompleted).IsFalse();
        timing.Resume();

        await Assert.That(await next).IsTrue();
        await Assert.That(timing.IsPaused).IsFalse();
    }

    /// <summary>Resuming without a pause does nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Resume_AcceptsARunningPlayback()
    {
        var timing = Create(default);

        timing.Resume();

        await Assert.That(timing.IsPaused).IsFalse();
    }

    /// <summary>A canceled step does not move playback.</summary>
    /// <param name="isPaused">Whether playback is paused.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task NextAsync_StopsWhenCanceled(bool isPaused)
    {
        using var source = new CancellationTokenSource();

        // The frame must outlast the cancellation, even on a busy machine.
        var timing = new TimingManager([Timeout, Timeout], new(1, null));
        if (isPaused)
        {
            timing.Pause();
        }

        var next = timing.NextAsync(source.Token);
        await source.CancelAsync();

        await Assert.That(async () => await next).Throws<OperationCanceledException>();
        await Assert.That(CountSteps(timing)).IsEqualTo(1);
    }

    /// <summary>Creates the timing of two frames.</summary>
    /// <param name="repeat">The limit.</param>
    /// <returns>The timing.</returns>
    private static TimingManager Create(GifRepeat repeat)
    {
        var delay = TimeSpan.FromMilliseconds(FrameDelay);
        return new([delay, delay], repeat);
    }

    /// <summary>Waits for a step.</summary>
    /// <param name="timing">The timing.</param>
    /// <returns>Whether another frame follows.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task<bool> Next(TimingManager timing) => timing.NextAsync(CancellationToken.None).WaitAsync(Timeout);

    /// <summary>Counts the steps to another frame without waits.</summary>
    /// <param name="timing">The timing.</param>
    /// <returns>The number of steps, up to the maximum.</returns>
    private static int CountSteps(TimingManager timing)
    {
        var steps = 0;
        while (steps < MaximumSteps && timing.Advance(timing.GetCurrentDelay()))
        {
            steps++;
        }

        return steps;
    }
}
