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

/// <summary>Locates the compressed pixels for a GIF frame and records how to start decoding them.</summary>
internal sealed class GifImageData
{
    /// <summary>Initializes a new instance of the <see cref="GifImageData"/> class.</summary>
    private GifImageData() { }

    /// <summary>Gets or sets the minimum code size, in bits, for the GIF's Lempel-Ziv-Welch compression.</summary>
    internal byte LzwMinimumCodeSize { get; set; }

    /// <summary>Gets or sets the byte offset from the start of the stream to the first compressed data block.</summary>
    internal long CompressedDataStartOffset { get; set; }

    /// <summary>Reads the initial decoder setting and skips the frame's compressed data blocks.</summary>
    /// <param name="stream">The seekable GIF stream positioned at the image data's minimum code size byte.</param>
    /// <returns>A task that supplies the minimum code size and compressed data location.</returns>
    internal static async Task<GifImageData> ReadAsync(Stream stream)
    {
        var imgData = new GifImageData();
        await imgData.ReadInternalAsync(stream).ConfigureAwait(false);
        return imgData;
    }

    /// <summary>Saves the code size and stream position before consuming the compressed blocks.</summary>
    /// <param name="stream">The source positioned just before the minimum code size byte.</param>
    /// <returns>A task that completes after advancing past the compressed data.</returns>
    private async Task ReadInternalAsync(Stream stream)
    {
        LzwMinimumCodeSize = (byte)stream.ReadByte();
        CompressedDataStartOffset = stream.Position;
        await GifHelpers.ConsumeDataBlocksAsync(stream).ConfigureAwait(false);
    }
}
