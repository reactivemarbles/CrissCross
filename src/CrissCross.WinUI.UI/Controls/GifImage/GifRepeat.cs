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

/// <summary>Limits how long a GIF plays. The default plays without end.</summary>
/// <param name="Count">The number of passes through the frames, or null for no limit.</param>
/// <param name="Duration">The playback time, or null for no limit.</param>
internal readonly record struct GifRepeat(double? Count, TimeSpan? Duration)
{
    /// <summary>Gets the limit that the GIF file asks for.</summary>
    /// <param name="metadata">The metadata that holds the repeat count. Zero stands for no limit.</param>
    /// <returns>The limit.</returns>
    internal static GifRepeat FromGif(GifDataStream metadata) =>
        metadata.RepeatCount == 0 ? default : new(metadata.RepeatCount, null);
}
