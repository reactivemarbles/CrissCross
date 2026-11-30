// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;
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

/// <summary>Runs a GIF animation for a WPF image and uses that image's repeat setting.</summary>
internal sealed class ImageAnimator : Animator
{
    /// <summary>The image that displays the frames and receives playback notifications.</summary>
    private readonly System.Windows.Controls.Image _image;

    /// <summary>Initializes a new instance of the <see cref="ImageAnimator"/> class.</summary>
    /// <param name="sourceStream">The seekable stream containing the GIF. Frames are decoded on demand.</param>
    /// <param name="sourceUri">The URI used to open the stream. The animator disposes the stream when a URI is supplied.</param>
    /// <param name="metadata">The parsed header and frames for this stream.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="image">The WPF image that displays the animation.</param>
    internal ImageAnimator(
        Stream sourceStream,
        Uri sourceUri,
        GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        System.Windows.Controls.Image image)
        : this(sourceStream, sourceUri, metadata, repeatBehavior, image, false) { }

    /// <summary>Initializes a new instance of the <see cref="ImageAnimator"/> class.</summary>
    /// <param name="sourceStream">The seekable stream containing the GIF.</param>
    /// <param name="sourceUri">The URI used to open the stream. The animator disposes the stream when a URI is supplied.</param>
    /// <param name="metadata">The parsed header and frames for this stream.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="image">The WPF image that displays the animation.</param>
    /// <param name="cacheFrameDataInMemory">True to cache each frame's decoded palette indices; false to decode on demand.</param>
    internal ImageAnimator(
        Stream sourceStream,
        Uri sourceUri,
        GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        System.Windows.Controls.Image image,
        bool cacheFrameDataInMemory)
        : base(sourceStream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory)
    {
        _image = image;
        OnRepeatBehaviorChanged(); // in case the value has changed during creation
    }

    protected override object AnimationSource => _image;

    /// <summary>Opens a GIF by URI and creates an animator that decodes frames on demand.</summary>
    /// <param name="sourceUri">The file, application resource or web URI to open.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="progress">Receives the download percentage, or -1 if the download size is unknown.</param>
    /// <param name="image">The WPF image that displays the animation.</param>
    /// <returns>A task that yields the animator. The animator owns the stream it opens.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<ImageAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        IProgress<int> progress,
        System.Windows.Controls.Image image) => CreateAsync(sourceUri, repeatBehavior, progress, image, false);

    /// <summary>Opens a GIF by URI and creates an animator with optional frame caching.</summary>
    /// <param name="sourceUri">The file, application resource or web URI to open.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="progress">Receives the download percentage, or -1 if the download size is unknown.</param>
    /// <param name="image">The WPF image that displays the animation.</param>
    /// <param name="cacheFrameDataInMemory">True to cache each frame's decoded palette indices; false to decode on demand.</param>
    /// <returns>A task that yields the animator. The animator owns the stream it opens.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<ImageAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        IProgress<int> progress,
        System.Windows.Controls.Image image,
        bool cacheFrameDataInMemory) =>
        CreateAsyncCore(
            sourceUri,
            progress,
            (stream, metadata) =>
                new ImageAnimator(stream, sourceUri, metadata, repeatBehavior, image, cacheFrameDataInMemory));

    /// <summary>Creates an animator that decodes frames from the supplied stream on demand.</summary>
    /// <param name="sourceStream">The GIF stream. It must support seeking and remains owned by the caller.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="image">The WPF image that displays the animation.</param>
    /// <returns>A task that yields the animator without closing the source stream.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<ImageAnimator> CreateAsync(
        Stream sourceStream,
        RepeatBehavior repeatBehavior,
        System.Windows.Controls.Image image) => CreateAsync(sourceStream, repeatBehavior, image, false);

    /// <summary>Creates an animator from a GIF stream with optional frame caching.</summary>
    /// <param name="sourceStream">The GIF stream. It must support seeking and remains owned by the caller.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="image">The WPF image that displays the animation.</param>
    /// <param name="cacheFrameDataInMemory">True to cache each frame's decoded palette indices; false to decode on demand.</param>
    /// <returns>A task that yields the animator without closing the source stream.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<ImageAnimator> CreateAsync(
        Stream sourceStream,
        RepeatBehavior repeatBehavior,
        System.Windows.Controls.Image image,
        bool cacheFrameDataInMemory) =>
        CreateAsyncCore(
            sourceStream,
            metadata =>
                new ImageAnimator(sourceStream, null!, metadata, repeatBehavior, image, cacheFrameDataInMemory));

    protected override RepeatBehavior GetSpecifiedRepeatBehavior() => AnimationBehavior.GetRepeatBehavior(_image);
}
