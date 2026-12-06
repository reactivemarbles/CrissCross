// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Extensions;
#else
using CrissCross.WPF.UI.Controls.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Represents a part of a GIF stream, such as an image, extension, or end marker.</summary>
#if NETFRAMEWORK || NET11_0_OR_GREATER
internal closed class GifBlock
#else
internal abstract class GifBlock
#endif
{
    /// <summary>Gets the block category that tells the decoder how to use it.</summary>
    internal abstract GifBlockKind Kind { get; }

    /// <summary>Reads the next image, extension, or end marker from its starting byte.</summary>
    /// <param name="stream">The GIF stream at the next block's starting byte.</param>
    /// <param name="controlExtensions">The control blocks waiting to be applied to the next image or plain-text block.</param>
    /// <returns>A task that supplies the parsed block.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the block's starting byte can be read.</exception>
    /// <exception cref="UnknownBlockTypeException">The starting byte does not identify a recognized GIF block.</exception>
    internal static async Task<GifBlock> ReadAsync(Stream stream, IEnumerable<GifExtension> controlExtensions)
    {
        var blockId = await stream.ReadByteAsync().ConfigureAwait(false);
        if (blockId < 0)
        {
            throw new EndOfStreamException();
        }

        return blockId switch
        {
            GifExtension.ExtensionIntroducer => await GifExtension
                .ReadAsync(stream, controlExtensions)
                .ConfigureAwait(false),
            GifFrame.ImageSeparator => await GifFrame.ReadAsync(stream, controlExtensions).ConfigureAwait(false),
            GifTrailer.TrailerByte => await GifTrailer.ReadAsync().ConfigureAwait(false),
            _ => throw GifHelpers.UnknownBlockTypeException(blockId),
        };
    }
}
