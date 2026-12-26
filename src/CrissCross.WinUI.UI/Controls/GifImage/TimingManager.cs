// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
using CrissCross.WinUI.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Waits between GIF frames and tracks when playback reaches its repeat limit.</summary>
/// <param name="delays">The delay of each frame in playback order. There is at least one.</param>
/// <param name="repeat">The playback limit at the start.</param>
internal sealed class TimingManager(TimeSpan[] delays, GifRepeat repeat)
{
    /// <summary>The delay of a frame that does not declare one, in milliseconds.</summary>
    private const int DefaultFrameDelayMilliseconds = 100;

    /// <summary>The shortest delay between two frames, which leaves time for other work.</summary>
    private static readonly TimeSpan MinimumDelay = TimeSpan.FromMilliseconds(1);

    /// <summary>The zero-based number of the frame whose delay is next.</summary>
    private int _current;

    /// <summary>The number of completed passes through the frames.</summary>
    private int _count;

    /// <summary>The sum of the completed frame delays. It excludes time spent paused.</summary>
    private TimeSpan _elapsed;

    /// <summary>The signal that releases the pause wait when playback resumes.</summary>
    private TaskCompletionSource? _pause;

    /// <summary>Gets or sets the playback limit. A change takes effect when a frame delay ends.</summary>
    internal GifRepeat Repeat { get; set; } = repeat;

    /// <summary>Gets or sets the factor that stretches every frame delay. One plays at the GIF's own speed.</summary>
    internal double DelayScale { get; set; } = 1;

    /// <summary>Gets a value indicating whether playback is complete.</summary>
    internal bool IsComplete { get; private set; }

    /// <summary>Gets a value indicating whether the next advance waits for playback to resume.</summary>
    internal bool IsPaused => _pause is not null;

    /// <summary>Gets the duration of one pass through the frames at the GIF's own speed.</summary>
    internal TimeSpan PassDuration { get; } = Sum(delays);

    /// <summary>Reads the delay of every frame.</summary>
    /// <param name="frames">The frames in playback order.</param>
    /// <returns>The delays. A frame without a delay gets 100 milliseconds.</returns>
    internal static TimeSpan[] GetDelays(IList<GifFrame> frames)
    {
        var delays = new TimeSpan[frames.Count];
        for (var index = 0; index < delays.Length; index++)
        {
            var delay = frames[index].GraphicControl?.Delay ?? 0;
            delays[index] = TimeSpan.FromMilliseconds(delay == 0 ? DefaultFrameDelayMilliseconds : delay);
        }

        return delays;
    }

    /// <summary>Works out the factor that turns the GIF's own speed into the requested speed.</summary>
    /// <param name="passDuration">The duration of one pass at the GIF's own speed.</param>
    /// <param name="requestedDuration">The requested duration of one pass, or null to keep the GIF's own.</param>
    /// <param name="speedRatio">The speed multiplier, or null for normal speed.</param>
    /// <returns>The factor for every frame delay. Requests that are not above zero are ignored.</returns>
    internal static double GetDelayScale(TimeSpan passDuration, TimeSpan? requestedDuration, double? speedRatio)
    {
        var scale = requestedDuration is { } requested && requested > TimeSpan.Zero && passDuration > TimeSpan.Zero
            ? requested / passDuration
            : 1;
        return speedRatio is > 0 and < double.PositiveInfinity ? scale / speedRatio.Value : scale;
    }

    /// <summary>Waits for the current frame's delay and advances if the repeat setting allows it.</summary>
    /// <param name="cancellationToken">Cancels the pause wait or frame delay.</param>
    /// <returns>A task that yields true to play the next frame, or false when playback ends.</returns>
    internal async Task<bool> NextAsync(CancellationToken cancellationToken)
    {
        if (IsComplete)
        {
            return false;
        }

        if (_pause is { } pause)
        {
            await pause.Task.WaitAsync(cancellationToken);
        }

        var delay = GetCurrentDelay();
        await Task.Delay(delay, cancellationToken);

        // A canceled run must not move the position of the run that replaces it.
        cancellationToken.ThrowIfCancellationRequested();
        return Advance(delay);
    }

    /// <summary>Gets how long to hold the current frame.</summary>
    /// <returns>The frame's delay at the requested speed.</returns>
    internal TimeSpan GetCurrentDelay()
    {
        var delay = delays[_current] * DelayScale;
        return delay < MinimumDelay ? MinimumDelay : delay;
    }

    /// <summary>Moves on to the next frame unless playback has reached its limit.</summary>
    /// <param name="delay">How long the current frame was shown.</param>
    /// <returns>True to play the next frame, or false when playback ends.</returns>
    internal bool Advance(TimeSpan delay)
    {
        _current++;
        _elapsed += delay;
        if (_elapsed >= Repeat.Duration)
        {
            IsComplete = true;
            return false;
        }

        if (_current < delays.Length)
        {
            return true;
        }

        _count++;
        _current = 0;
        IsComplete = _count >= Repeat.Count;
        return !IsComplete;
    }

    /// <summary>Resets playback to the first frame and clears its progress. It does not resume a pause.</summary>
    internal void Reset()
    {
        _current = 0;
        _count = 0;
        _elapsed = TimeSpan.Zero;
        IsComplete = false;
    }

    /// <summary>Pauses the next advance without interrupting a frame delay in progress.</summary>
    internal void Pause() => _pause ??= new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Releases an advance waiting for playback to resume.</summary>
    internal void Resume()
    {
        var pause = _pause;
        _pause = null;
        _ = pause?.TrySetResult();
    }

    /// <summary>Adds up the frame delays.</summary>
    /// <param name="delays">The delays.</param>
    /// <returns>The duration of one pass.</returns>
    private static TimeSpan Sum(TimeSpan[] delays)
    {
        var total = TimeSpan.Zero;
        foreach (var delay in delays)
        {
            total += delay;
        }

        return total;
    }
}
