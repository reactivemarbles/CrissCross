// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Media.Animation;
#else
using System.Windows.Media.Animation;
#endif
#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

#if CRISSCROSS_WINUI
/// <summary>Provides an image brush that shows each frame of an animated GIF.</summary>
/// <seealso cref="Animator" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class BrushAnimator : Animator
#else
/// <summary>Provides an image brush that shows each frame of an animated GIF.</summary>
/// <seealso cref="Animator" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class BrushAnimator : Animator
#endif
{
    /// <summary>The repeat setting exposed to callers.</summary>
    private RepeatBehavior _repeatBehavior;

    /// <summary>Initializes a new instance of the <see cref="BrushAnimator"/> class.</summary>
    /// <param name="sourceStream">The stream that holds the GIF.</param>
    /// <param name="sourceUri">The URI that provided the stream, or null if the caller owns it.</param>
    /// <param name="metadata">The parsed GIF header and frame information.</param>
    /// <param name="repeatBehavior">The repeat behavior passed to the initial playback timer.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data in memory. False to decode each frame on demand.</param>
    private BrushAnimator(
        Stream sourceStream,
        Uri? sourceUri,
        GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory)
        : base(sourceStream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory)
    {
        Brush = new ImageBrush { ImageSource = Bitmap };
#if CRISSCROSS_WINUI
        _repeatBehavior = repeatBehavior;
#else
        RepeatBehavior = _repeatBehavior;
#endif
    }

    /// <summary>Gets the brush that displays the animator's current bitmap.</summary>
    public ImageBrush Brush { get; }

    /// <summary>Gets or sets how often to play. A change to the effective repeat behavior rewinds playback.</summary>
    /// <value>A repeat setting, or the default to follow the GIF's repeat count.</value>
    public RepeatBehavior RepeatBehavior
    {
        get => _repeatBehavior;
        set
        {
            _repeatBehavior = value;
            OnRepeatBehaviorChanged();
        }
    }

    /// <summary>Gets the brush reported as the source in playback events.</summary>
    protected override object AnimationSource => Brush;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Opens a GIF by URI and creates a brush that decodes frames on demand.</summary>
    /// <param name="sourceUri">The file, platform resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(Uri sourceUri, RepeatBehavior repeatBehavior) =>
        CreateAsync(sourceUri, repeatBehavior, false, null);

    /// <summary>Opens a GIF by URI, reports download progress, and creates a brush that decodes frames on demand.</summary>
    /// <param name="sourceUri">The file, platform resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="progress">An optional receiver for download percentages. A report of -1 means the download size is unknown.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        IProgress<int>? progress) => CreateAsync(sourceUri, repeatBehavior, false, progress);

    /// <summary>Creates a brush animator from a GIF URI, with optional in-memory frame caching.</summary>
    /// <param name="sourceUri">The file, platform resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data. False to decode frames on demand.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory) => CreateAsync(sourceUri, repeatBehavior, cacheFrameDataInMemory, null);

    /// <summary>Creates a brush animator from a GIF URI. Disposing the animator closes its stream.</summary>
    /// <param name="sourceUri">The file, platform resource, or web URI of the GIF.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data. False to decode frames on demand.</param>
    /// <param name="progress">An optional receiver for download percentages. A report of -1 means the download size is unknown.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory,
        IProgress<int>? progress) =>
        CreateAsyncCore(
            sourceUri,
            progress,
            (stream, metadata) =>
                new BrushAnimator(stream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory));

    /// <summary>Creates a brush animator that decodes frames on demand from the caller's stream.</summary>
    /// <param name="sourceStream">A seekable GIF stream. Keep it open for the lifetime of the animator.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    /// <exception cref="ArgumentNullException">The source stream is null.</exception>
    /// <exception cref="ArgumentException">The source stream does not support seeking.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Task<BrushAnimator> CreateAsync(Stream sourceStream, RepeatBehavior repeatBehavior) =>
        CreateAsync(sourceStream, repeatBehavior, false);

    /// <summary>Creates a brush animator with optional frame caching. The caller retains ownership of the stream.</summary>
    /// <param name="sourceStream">A seekable stream with a GIF at its start. Keep it open for the lifetime of the animator.</param>
    /// <param name="repeatBehavior">The requested repeat setting. Use the default to follow the GIF's count.</param>
    /// <param name="cacheFrameDataInMemory">True to keep decoded frame data. False to decode frames on demand.</param>
    /// <returns>A task that supplies the new brush animator.</returns>
    /// <exception cref="ArgumentNullException">The source stream is null.</exception>
    /// <exception cref="ArgumentException">The source stream does not support seeking.</exception>
    public static Task<BrushAnimator> CreateAsync(
        Stream sourceStream,
        RepeatBehavior repeatBehavior,
        bool cacheFrameDataInMemory)
    {
        ArgumentExceptionHelper.ThrowIfNull(sourceStream);

        return CreateAsyncCore(
            sourceStream,
            metadata => new BrushAnimator(sourceStream, null, metadata, repeatBehavior, cacheFrameDataInMemory));
    }

    /// <summary>Reads the brush animator's repeat setting.</summary>
    /// <returns>The current setting, which may be the default that follows the GIF.</returns>
    protected override RepeatBehavior GetSpecifiedRepeatBehavior() => RepeatBehavior;
}
