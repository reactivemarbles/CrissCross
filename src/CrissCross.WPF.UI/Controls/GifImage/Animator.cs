// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Plays an animated GIF in WPF by drawing each frame into a shared bitmap.</summary>
/// <seealso cref="System.Windows.DependencyObject" />
/// <seealso cref="System.IDisposable" />
[System.Diagnostics.DebuggerDisplay("Animator: {CurrentFrameIndex}")]
public abstract partial class Animator : DependencyObject, IDisposable
{
    /// <summary>The BGRA bytes per pixel.</summary>
    private const int BgraBytesPerPixel = 4;

    /// <summary>The bitmap DPI used for decoded GIF frames.</summary>
    private const int BitmapDpi = 96;

    /// <summary>The default GIF frame delay in milliseconds.</summary>
    private const int DefaultFrameDelayMilliseconds = 100;

    /// <summary>The one-based Green channel offset in BGRA pixels.</summary>
    private const int BgraGreenOffset = 1;

    /// <summary>The one-based Red channel offset in BGRA pixels.</summary>
    private const int BgraRedOffset = 2;

    /// <summary>The one-based Alpha channel offset in BGRA pixels.</summary>
    private const int BgraAlphaOffset = 3;

    /// <summary>The GIF interlace first pass start row.</summary>
    private const int InterlaceFirstPassStart = 0;

    /// <summary>The GIF interlace second pass start row.</summary>
    private const int InterlaceSecondPassStart = 4;

    /// <summary>The GIF interlace third pass start row.</summary>
    private const int InterlaceThirdPassStart = 2;

    /// <summary>The GIF interlace fourth pass start row.</summary>
    private const int InterlaceFourthPassStart = 1;

    /// <summary>The GIF interlace coarse row step.</summary>
    private const int InterlaceCoarseStep = 8;

    /// <summary>The GIF interlace medium row step.</summary>
    private const int InterlaceMediumStep = 4;

    /// <summary>The GIF interlace fine row step.</summary>
    private const int InterlaceFineStep = 2;

    /// <summary>The byte padding required for BitReader lookahead.</summary>
    private const int BitReaderLookaheadPaddingBytes = 4;

    /// <summary>The bitmap stride alignment in bits.</summary>
    private const int BitmapStrideAlignmentBits = 32;

    /// <summary>The bitmap stride alignment mask.</summary>
    private const int BitmapStrideAlignmentMask = 31;

    /// <summary>The writable bitmap that displays the current frame.</summary>
    private readonly WriteableBitmap _bitmap;

    /// <summary>The decoded palette indexes for each frame when caching is enabled.</summary>
    private readonly byte[][]? _cachedFrameBytes;

    /// <summary>Controls whether playback uses cached indexes or decodes each frame on demand.</summary>
    private readonly bool _cacheFrameDataInMemory;

    /// <summary>The reusable buffer for compressed GIF frame data.</summary>
    private readonly byte[] _indexStreamBuffer;

    /// <summary>Indicates whether disposing the animator closes the source stream.</summary>
    private readonly bool _isSourceStreamOwner;

    /// <summary>The background task that fills the frame cache, or null if caching is disabled.</summary>
    private readonly Task? _loadFramesDataTask;

    /// <summary>The parsed GIF header, frame locations, and playback metadata.</summary>
    private readonly GifDataStream _metadata;

    /// <summary>The color lookup table and optional transparency index for each frame.</summary>
    private readonly Dictionary<int, GifPalette> _palettes;

    /// <summary>A copy of the bitmap used when a frame asks to restore the previous image.</summary>
    private readonly byte[] _previousBackBuffer;

    /// <summary>The seekable stream that holds the original GIF bytes for decoding.</summary>
    private readonly Stream _sourceStream;

    /// <summary>The URI used to open the GIF, or null if the caller supplied its stream.</summary>
    private readonly Uri? _sourceUri;

    /// <summary>The number of bytes between consecutive bitmap rows.</summary>
    private readonly int _stride;

    /// <summary>Tracks frame delays, the pause state, and when the repeat limit is reached.</summary>
    private readonly TimingManager _timingManager;

    /// <summary>Signals the active playback loop to stop.</summary>
    private CancellationTokenSource? _cancellationTokenSource;

    /// <summary>Prevents disposal from running more than once.</summary>
    private int _disposed;

    /// <summary>Prevents playback from reporting errors that occur during cleanup.</summary>
    private volatile bool _disposing;

    /// <summary>Indicates whether a playback loop has been started for the current run.</summary>
    private bool _isStarted;

    /// <summary>The last rendered frame, whose disposal rule the renderer applies before drawing the next frame.</summary>
    private GifFrame? _previousFrame;

    /// <summary>The last rendered frame index, used to detect a return to the start of the sequence.</summary>
    private int _previousFrameIndex;

    /// <summary>Initializes a new instance of the <see cref="Animator"/> class.</summary>
    /// <param name="sourceStream">The seekable stream that contains the GIF.</param>
    /// <param name="sourceUri">The URI used to open the stream. Pass null if the caller owns the stream.</param>
    /// <param name="metadata">The parsed header and frames for this stream.</param>
    /// <param name="repeatBehavior">How often to play. Use the default setting to follow the GIF's repeat count.</param>
    /// <param name="cacheFrameDataInMemory">True to decode and keep every frame's palette indexes before playback. False to decode on demand.</param>
    internal Animator(
        Stream sourceStream,
        Uri? sourceUri,
        GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory)
    {
        _sourceStream = sourceStream;
        _sourceUri = sourceUri;
        _isSourceStreamOwner = sourceUri is not null; // stream opened from URI, should close it
        _metadata = metadata;
        _palettes = CreatePalettes(metadata);
        _bitmap = CreateBitmap(metadata);
        var desc = metadata.Header?.LogicalScreenDescriptor;
        _stride =
            BgraBytesPerPixel
            * (((desc!.Width * BitmapStrideAlignmentBits) + BitmapStrideAlignmentMask) / BitmapStrideAlignmentBits);
        _previousBackBuffer = new byte[desc.Height * _stride];
        _indexStreamBuffer = CreateIndexStreamBuffer(metadata, _sourceStream);
        _timingManager = CreateTimingManager(metadata, repeatBehavior);

        _cacheFrameDataInMemory = cacheFrameDataInMemory;

        if (!cacheFrameDataInMemory)
        {
            return;
        }

        _cachedFrameBytes = new byte[_metadata.Frames!.Count][];
        _loadFramesDataTask = Task.Run(LoadFrames);
    }

    /// <summary>Finalizes an instance of the <see cref="Animator"/> class.</summary>
    ~Animator()
    {
        Dispose(false);
    }

    /// <summary>Occurs when playback reaches the configured repeat limit.</summary>
    public event EventHandler<AnimationCompletedEventArgs>? AnimationCompleted;

    /// <summary>Occurs when a new playback run starts, but not when a paused run resumes.</summary>
    public event EventHandler<AnimationStartedEventArgs>? AnimationStarted;

    /// <summary>Occurs when playback assigns a frame index, including when it returns to the first frame.</summary>
    public event EventHandler? CurrentFrameChanged;

    /// <summary>Occurs when the animator reports a failure.</summary>
    public event EventHandler<AnimationErrorEventArgs>? Error;

    /// <summary>Gets the index of the current frame.</summary>
    /// <value>A zero-based index in the GIF's frame list.</value>
    public int CurrentFrameIndex
    {
        get => field;
        private set
        {
            field = value;
            OnCurrentFrameChanged();
        }
    }

    /// <summary>Gets the number of frames stored in the GIF, without counting playback repeats.</summary>
    public int FrameCount => _metadata.Frames!.Count;

    /// <summary>Gets a value indicating whether playback has started and reached its repeat limit.</summary>
    public bool IsComplete => _isStarted && _timingManager.IsComplete;

    /// <summary>Gets a value indicating whether the playback timer is paused.</summary>
    public bool IsPaused => _timingManager.IsPaused;

    /// <summary>Gets the bitmap that displays the latest rendered frame.</summary>
    internal BitmapSource Bitmap => _bitmap;

    /// <summary>Gets the animation target reported as the source of playback events.</summary>
    protected abstract object AnimationSource { get; }

    /// <summary>Stops playback and closes the GIF stream if the animator opened it.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Pauses the playback timer without changing the current frame index.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Pause() => _timingManager.Pause();

    /// <summary>Starts or resumes playback without waiting for it to finish.</summary>
    /// <remarks>When a completed run plays again, it resets the timing. Listen to <see cref="Error"/> for rendering failures.</remarks>
    public void Play() => _ = PlayAsync();

    /// <summary>Returns playback to the first frame. If playback is stopped, it redraws the first frame without restarting.</summary>
    public void Rewind() => _ = RewindAsync();

    /// <summary>Describes where the animator reads its GIF.</summary>
    /// <returns>The GIF label followed by its URI, or by the stream's description when no URI is available.</returns>
    public override string ToString()
    {
        var s = _sourceUri?.ToString() ?? _sourceStream.ToString();
        return $"GIF: {s}";
    }

    /// <summary>Opens a GIF by URI and passes its stream and metadata to an animator factory.</summary>
    /// <typeparam name="TAnimator">The animator type that the factory creates.</typeparam>
    /// <param name="sourceUri">The file, application resource, or web URI to open.</param>
    /// <param name="progress">The optional download progress receiver. A report of -1 means the download size is unknown.</param>
    /// <param name="create">The factory that receives the open stream and parsed metadata.</param>
    /// <returns>A task that supplies the new animator. The stream stays open after a successful call.</returns>
    /// <remarks>If reading or construction fails, this method closes the stream.</remarks>
    internal static async Task<TAnimator> CreateAsyncCore<TAnimator>(
        Uri sourceUri,
        IProgress<int>? progress,
        Func<Stream, GifDataStream, TAnimator> create)
        where TAnimator : Animator
    {
        var stream = await UriLoader.GetStreamFromUriAsync(sourceUri, progress);
        try
        {
            // ReSharper disable once AccessToDisposedClosure
            return await CreateAsyncCore(stream, metadata => create(stream, metadata));
        }
        catch
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
            await stream.DisposeAsync().ConfigureAwait(false);
#else
            DisposeStream(stream);
#endif
            throw;
        }
    }

    /// <summary>Reads GIF metadata from the start of a stream, then calls an animator factory.</summary>
    /// <typeparam name="TAnimator">The animator type that the factory creates.</typeparam>
    /// <param name="sourceStream">The GIF stream. It must support seeking and remains open after the call.</param>
    /// <param name="create">The factory that receives the parsed GIF metadata.</param>
    /// <returns>A task that supplies the animator made by the factory.</returns>
    /// <exception cref="ArgumentException">The source stream does not support seeking.</exception>
    internal static async Task<TAnimator> CreateAsyncCore<TAnimator>(
        Stream sourceStream,
        Func<GifDataStream, TAnimator> create)
        where TAnimator : Animator
    {
        if (!sourceStream.CanSeek)
        {
            throw new ArgumentException("The stream is not seekable");
        }

        _ = sourceStream.Seek(0, SeekOrigin.Begin);
        var metadata = await GifDataStream.ReadAsync(sourceStream);
        return create(metadata);
    }

    /// <summary>Updates playback timing and rewinds only when the effective repeat behavior changes.</summary>
    internal void OnRepeatBehaviorChanged()
    {
        if (_timingManager is null)
        {
            return;
        }

        var newValue = GetSpecifiedRepeatBehavior();
        var newActualValue = GetActualRepeatBehavior(_metadata, newValue);
        if (_timingManager.RepeatBehavior == newActualValue)
        {
            return;
        }

        _timingManager.RepeatBehavior = newActualValue;
        Rewind();
    }

    /// <summary>Draws and pauses on the first frame. Rendering failures raise <see cref="Error"/>.</summary>
    /// <returns>A task that completes after the first-frame attempt.</returns>
    internal async Task ShowFirstFrameAsync()
    {
        try
        {
            if (_loadFramesDataTask is not null)
            {
                await _loadFramesDataTask;
            }

            await RenderFrameAsync(0, CancellationToken.None);
            CurrentFrameIndex = 0;
            _timingManager.Pause();
        }
        catch (Exception ex)
        {
            OnError(ex, AnimationErrorKind.Rendering);
        }
    }

    /// <summary>Cancels playback, removes the timer callback, and closes the source stream if owned.</summary>
    /// <param name="disposing">True for an explicit dispose call. False when invoked by the finalizer.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _disposing = true;
        if (_timingManager is not null)
        {
            _timingManager.Completed -= TimingManagerCompleted;
        }

        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        if (_isSourceStreamOwner)
        {
            try
            {
                _sourceStream?.Dispose();
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
            }
        }
    }

    /// <summary>Reads the playback repeat setting from the animation target.</summary>
    /// <returns>The requested repeat behavior. The default lets the GIF choose.</returns>
    protected abstract RepeatBehavior GetSpecifiedRepeatBehavior();

    /// <summary>Reports that the animation has reached its repeat limit.</summary>
    protected virtual void OnAnimationCompleted() =>
        AnimationCompleted?.Invoke(this, new AnimationCompletedEventArgs(AnimationSource));

    /// <summary>Reports that a new playback run has started.</summary>
    protected virtual void OnAnimationStarted() =>
        AnimationStarted?.Invoke(this, new AnimationStartedEventArgs(AnimationSource));

    /// <summary>Reports an assignment to the current frame index.</summary>
    protected virtual void OnCurrentFrameChanged() => CurrentFrameChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>Reports an animation failure and identifies the affected target.</summary>
    /// <param name="ex">The exception that caused the failure.</param>
    /// <param name="kind">The stage at which the failure occurred.</param>
    protected virtual void OnError(Exception ex, AnimationErrorKind kind) =>
        Error?.Invoke(this, new AnimationErrorEventArgs(AnimationSource, ex, kind));

    /// <summary>Starts a playback loop or resumes the timer for the existing loop.</summary>
    /// <returns>A task that waits for any run it starts. It completes after resuming an existing run.</returns>
    private async Task PlayAsync()
    {
        try
        {
            if (_timingManager.IsComplete)
            {
                _timingManager.Reset();
                _isStarted = false;
            }

            if (!_isStarted)
            {
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = new();
                _isStarted = true;
                OnAnimationStarted();
                if (_timingManager.IsPaused)
                {
                    _timingManager.Resume();
                }

                await RunAsync(_cancellationTokenSource.Token);
            }
            else if (_timingManager.IsPaused)
            {
                _timingManager.Resume();
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            // ignore errors that might occur during Dispose
            if (!_disposing)
            {
                OnError(ex, AnimationErrorKind.Rendering);
            }
        }
    }

    /// <summary>Resets the frame index and timer. It redraws the first frame if playback was stopped.</summary>
    /// <returns>A task that completes once the reset and any first-frame draw finish.</returns>
    private async Task RewindAsync()
    {
        CurrentFrameIndex = 0;
        var isStopped = _timingManager.IsPaused || _timingManager.IsComplete;
        _timingManager.Reset();
        if (!isStopped)
        {
            return;
        }

        _timingManager.Pause();
        _isStarted = false;
        try
        {
            await RenderFrameAsync(0, CancellationToken.None);
        }
        catch (Exception ex)
        {
            OnError(ex, AnimationErrorKind.Rendering);
        }
    }
}
