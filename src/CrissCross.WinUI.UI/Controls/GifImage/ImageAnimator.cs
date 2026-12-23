// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media.Animation;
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

/// <summary>Runs a GIF animation for an image and uses that image's repeat setting.</summary>
internal sealed partial class ImageAnimator : Animator
{
    /// <summary>The image that displays the frames and receives playback notifications.</summary>
    private readonly Microsoft.UI.Xaml.Controls.Image _image;

    /// <summary>Initializes a new instance of the <see cref="ImageAnimator"/> class.</summary>
    /// <param name="sourceStream">The seekable stream containing the GIF.</param>
    /// <param name="sourceUri">The URI used to open the stream. The animator disposes the stream when a URI is supplied.</param>
    /// <param name="metadata">The parsed header and frames for this stream.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="image">The image that displays the animation.</param>
    /// <param name="cacheFrameDataInMemory">True to cache each frame's decoded palette indices; false to decode on demand.</param>
    internal ImageAnimator(
        Stream sourceStream,
        Uri? sourceUri,
        GifDataStream metadata,
        RepeatBehavior repeatBehavior,
        Microsoft.UI.Xaml.Controls.Image image,
        bool cacheFrameDataInMemory)
        : base(sourceStream, sourceUri, metadata, repeatBehavior, cacheFrameDataInMemory)
    {
        _image = image;
        OnRepeatBehaviorChanged(); // in case the value has changed during creation
    }

    protected override object AnimationSource => _image;

    /// <summary>Opens a GIF by URI and creates an animator with optional frame caching.</summary>
    /// <param name="sourceUri">The file, application or web URI to open.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="progress">Receives the download percentage, or -1 if the download size is unknown.</param>
    /// <param name="image">The image that displays the animation.</param>
    /// <param name="cacheFrameDataInMemory">True to cache each frame's decoded palette indices; false to decode on demand.</param>
    /// <returns>A task that yields the animator. The animator owns the stream it opens.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<ImageAnimator> CreateAsync(
        Uri sourceUri,
        RepeatBehavior repeatBehavior,
        IProgress<int>? progress,
        Microsoft.UI.Xaml.Controls.Image image,
        bool cacheFrameDataInMemory) =>
        CreateAsyncCore(
            sourceUri,
            progress,
            (stream, metadata) =>
                new ImageAnimator(stream, sourceUri, metadata, repeatBehavior, image, cacheFrameDataInMemory));

    /// <summary>Creates an animator from a GIF stream with optional frame caching.</summary>
    /// <param name="sourceStream">The GIF stream. It must support seeking and remains owned by the caller.</param>
    /// <param name="repeatBehavior">The initial repeat setting, or the default to follow the GIF.</param>
    /// <param name="image">The image that displays the animation.</param>
    /// <param name="cacheFrameDataInMemory">True to cache each frame's decoded palette indices; false to decode on demand.</param>
    /// <returns>A task that yields the animator without closing the source stream.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<ImageAnimator> CreateAsync(
        Stream sourceStream,
        RepeatBehavior repeatBehavior,
        Microsoft.UI.Xaml.Controls.Image image,
        bool cacheFrameDataInMemory) =>
        CreateAsyncCore(
            sourceStream,
            metadata =>
                new ImageAnimator(sourceStream, null, metadata, repeatBehavior, image, cacheFrameDataInMemory));

    protected override RepeatBehavior GetSpecifiedRepeatBehavior() => AnimationBehavior.GetRepeatBehavior(_image);
}
