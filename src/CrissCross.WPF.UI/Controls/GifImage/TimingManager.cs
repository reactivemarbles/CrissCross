// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Waits between GIF frames and tracks when playback reaches its repeat limit.</summary>
/// <param name="repeatBehavior">The initial playback limit as a duration, count or continuous repeat.</param>
internal sealed class TimingManager(RepeatBehavior repeatBehavior)
{
    /// <summary>The frame delays in playback order.</summary>
    private readonly List<TimeSpan> _timeSpans = [];

    /// <summary>A completed wait used when playback is not paused.</summary>
    private readonly Task _completedTask = Task.CompletedTask;

    /// <summary>The zero-based index of the frame whose delay is next.</summary>
    private int _current;

    /// <summary>The number of completed passes through the frame list.</summary>
    private int _count;

    /// <summary>The sum of the completed frame delays. It excludes time spent paused.</summary>
    private TimeSpan _elapsed;

    /// <summary>The signal that releases the pause wait when playback resumes.</summary>
    private TaskCompletionSource<int>? _pauseCompletionSource;

    /// <summary>Occurs when advancing after a frame delay reaches the configured playback limit.</summary>
    internal event EventHandler? Completed;

    /// <summary>Gets or sets the playback limit. Changes take effect when the next frame delay starts.</summary>
    internal RepeatBehavior RepeatBehavior { get; set; } = repeatBehavior;

    /// <summary>Gets a value indicating whether playback is complete.</summary>
    internal bool IsComplete
    {
        get => field;
        private set
        {
            field = value;
            if (!value)
            {
                return;
            }

            OnCompleted();
        }
    }

    /// <summary>Gets a value indicating whether the next advance waits for playback to resume.</summary>
    internal bool IsPaused { get; private set; }

    /// <summary>Appends a frame delay to the playback sequence.</summary>
    /// <param name="timeSpan">How long to hold the frame before advancing.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Add(TimeSpan timeSpan) => _timeSpans.Add(timeSpan);

    /// <summary>Waits for the current frame's delay and advances if the repeat setting allows it.</summary>
    /// <param name="cancellationToken">Cancels the pause wait or frame delay.</param>
    /// <returns>A task that yields true to play the next frame, or false when playback ends.</returns>
    /// <remarks>Add at least one frame delay before advancing for the first time.</remarks>
    internal async Task<bool> NextAsync(CancellationToken cancellationToken)
    {
        if (IsComplete)
        {
            return false;
        }

        await IsPausedAsync(cancellationToken);

        var repeatBehavior = RepeatBehavior;

        var ts = _timeSpans[_current];
        await Task.Delay(ts, cancellationToken);
        _current++;
        _elapsed += ts;

        if (repeatBehavior.HasDuration && _elapsed >= repeatBehavior.Duration)
        {
            IsComplete = true;
            return false;
        }

        if (_current < _timeSpans.Count)
        {
            return true;
        }

        _count++;
        if (repeatBehavior.HasCount)
        {
            if (_count < repeatBehavior.Count)
            {
                _current = 0;
                return true;
            }

            IsComplete = true;
            return false;
        }

        _current = 0;

        return true;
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
    internal void Pause()
    {
        if (IsPaused)
        {
            return; // Make this a no-op.
        }

        IsPaused = true;
        _pauseCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    /// <summary>Releases an advance waiting for playback to resume.</summary>
    internal void Resume()
    {
        if (!IsPaused)
        {
            return; // Make this a no-op.
        }

        _pauseCompletionSource?.TrySetResult(0);
        _pauseCompletionSource = null;
        IsPaused = false;
    }

    /// <summary>Notifies listeners that the playback limit has been reached.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnCompleted() => Completed?.Invoke(this, EventArgs.Empty);

    /// <summary>Waits for playback to resume if it is paused.</summary>
    /// <param name="cancellationToken">Cancels this wait without resuming playback.</param>
    /// <returns>A task that completes once playback resumes, or immediately if playback is not paused.</returns>
    private Task IsPausedAsync(CancellationToken cancellationToken)
    {
        var tcs = _pauseCompletionSource;
        return tcs is not null ? tcs.Task.WithCancellationToken(cancellationToken) : _completedTask;
    }
}
