// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Represents a part of a GIF stream, such as an image, extension, or end marker.</summary>
internal closed class GifBlock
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
        var blockId = await GifStreamOperations.ReadByteAsync(stream).ConfigureAwait(false);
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
