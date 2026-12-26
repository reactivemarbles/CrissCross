// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Decodes common GIF data such as text, palettes, and application repeat settings.</summary>
internal static class GifHelpers
{
    /// <summary>The maximum GIF data sub-block size in bytes.</summary>
    private const int MaxDataSubBlockByteCount = 255;

    /// <summary>The factor by which a full compressed-data buffer grows.</summary>
    private const int BufferGrowthFactor = 2;

    /// <summary>The GIF color byte count.</summary>
    private const int GifColorByteCount = 3;

    /// <summary>The green byte offset in a GIF color.</summary>
    private const int GifColorGreenOffset = 1;

    /// <summary>The blue byte offset in a GIF color.</summary>
    private const int GifColorBlueOffset = 2;

    /// <summary>The Netscape repeat count minimum data length.</summary>
    private const int NetscapeRepeatCountDataLength = 3;

    /// <summary>The Netscape repeat count offset.</summary>
    private const int NetscapeRepeatCountOffset = 1;

    /// <summary>Reads a fixed number of bytes and decodes them as UTF-8 text.</summary>
    /// <param name="stream">The stream at the start of the text.</param>
    /// <param name="length">The number of bytes to read, not the number of characters.</param>
    /// <returns>A task that supplies the decoded string.</returns>
    /// <exception cref="EndOfStreamException">The stream does not contain the requested number of bytes.</exception>
    internal static async Task<string> ReadStringAsync(Stream stream, int length)
    {
        var bytes = new byte[length];
        await GifStreamOperations.ReadAllAsync(stream, bytes, 0, length).ConfigureAwait(false);
        return GetString(bytes);
    }

    /// <summary>Advances past a sequence of GIF data blocks without keeping their contents.</summary>
    /// <param name="sourceStream">The GIF stream at the first block's length byte.</param>
    /// <param name="cancellationToken">A token that cancels the read.</param>
    /// <returns>A task that completes at a zero-length block or end of stream.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task ConsumeDataBlocksAsync(
        Stream sourceStream,
        CancellationToken cancellationToken = default) =>
        CopyDataBlocksToStreamAsync(sourceStream, Stream.Null, cancellationToken);

    /// <summary>Joins consecutive GIF data block payloads into one byte array.</summary>
    /// <param name="stream">The GIF stream at the first block's length byte.</param>
    /// <param name="cancellationToken">A token that cancels reading or copying the data.</param>
    /// <returns>A task that supplies the bytes without the length markers. It returns an empty array if there is no payload.</returns>
    internal static async Task<byte[]> ReadDataBlocksAsync(Stream stream, CancellationToken cancellationToken = default)
    {
#if NET8_0_OR_GREATER
        await using var ms = new MemoryStream();
#else
        using var ms = new MemoryStream();
#endif
        await CopyDataBlocksToStreamAsync(stream, ms, cancellationToken);
        return ms.ToArray();
    }

    /// <summary>Copies GIF data block payloads until a zero-length marker or the end of the source.</summary>
    /// <param name="sourceStream">The GIF stream at the first block's length byte.</param>
    /// <param name="targetStream">The destination at the position where the first payload byte should go.</param>
    /// <param name="cancellationToken">A token that cancels pending reads or writes.</param>
    /// <returns>A task that completes after the last payload has been copied. Neither stream is closed.</returns>
    /// <exception cref="EndOfStreamException">The source ends before a declared block payload is complete.</exception>
    internal static async Task CopyDataBlocksToStreamAsync(
        Stream sourceStream,
        Stream targetStream,
        CancellationToken cancellationToken = default)
    {
        int len;

        var buffer = new byte[MaxDataSubBlockByteCount];
        while ((len = await GifStreamOperations.ReadByteAsync(sourceStream, cancellationToken)) > 0)
        {
            await GifStreamOperations.ReadAllAsync(sourceStream, buffer, 0, len, cancellationToken).ConfigureAwait(false);
            await GifStreamOperations.WriteBufferAsync(targetStream, buffer, 0, len, cancellationToken);
        }
    }

    /// <summary>Joins the payloads of consecutive GIF data blocks without waiting for other work.</summary>
    /// <param name="sourceStream">The GIF stream at the first block's length byte.</param>
    /// <param name="buffer">The array that receives the payloads. A larger array replaces it when they do not fit.</param>
    /// <returns>The number of payload bytes. The rest of the array holds zeros, because the decoder reads past the last code.</returns>
    /// <exception cref="EndOfStreamException">The source ends before a declared block payload is complete.</exception>
    internal static int ReadDataBlocks(Stream sourceStream, ref byte[] buffer)
    {
        var count = 0;
        for (var length = sourceStream.ReadByte(); length > 0; length = sourceStream.ReadByte())
        {
            if (count + length > buffer.Length)
            {
                Array.Resize(ref buffer, Math.Max(count + length, buffer.Length * BufferGrowthFactor));
            }

            GifStreamOperations.ReadAll(sourceStream, buffer, count, length);
            count += length;
        }

        Array.Clear(buffer, count, buffer.Length - count);
        return count;
    }

    /// <summary>Reads a palette of three-byte red, green, and blue entries.</summary>
    /// <param name="stream">The GIF stream at the start of the palette.</param>
    /// <param name="size">The number of palette entries to read.</param>
    /// <returns>A task that supplies the colors in the order stored in the file.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before all palette entries have been read.</exception>
    internal static async Task<GifColor[]> ReadColorTableAsync(Stream stream, int size)
    {
        var length = GifColorByteCount * size;
        var bytes = new byte[length];
        await GifStreamOperations.ReadAllAsync(stream, bytes, 0, length).ConfigureAwait(false);
        var colorTable = new GifColor[size];
        for (var i = 0; i < size; i++)
        {
            var colorOffset = GifColorByteCount * i;
            var r = bytes[colorOffset];
            var g = bytes[colorOffset + GifColorGreenOffset];
            var b = bytes[colorOffset + GifColorBlueOffset];
            colorTable[i] = new(r, g, b);
        }

        return colorTable;
    }

    /// <summary>Checks whether an application extension carries Netscape loop information.</summary>
    /// <param name="ext">The application extension to inspect.</param>
    /// <returns>True if the identifier is <c>NETSCAPE</c> and the authentication code is <c>2.0</c>. Otherwise, false.</returns>
    internal static bool IsNetscapeExtension(GifApplicationExtension ext) =>
        ext.ApplicationIdentifier == "NETSCAPE" && GetString(ext.AuthenticationCode) == "2.0";

    /// <summary>Reads the repeat count from a Netscape extension payload.</summary>
    /// <param name="ext">The Netscape application extension.</param>
    /// <returns>The stored count, with zero meaning indefinite repeat. If the payload is too short, returns one.</returns>
    internal static ushort GetRepeatCount(GifApplicationExtension ext) => ext.Data is { Length: >= NetscapeRepeatCountDataLength } data
        ? BitConverter.ToUInt16(data, NetscapeRepeatCountOffset)
        : (ushort)1;

    /// <summary>Creates an error for an unrecognized GIF block.</summary>
    /// <param name="blockId">The starting byte of the unknown block.</param>
    /// <returns>An exception that includes the byte in hexadecimal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Exception UnknownBlockTypeException(int blockId) =>
        new UnknownBlockTypeException($"Unknown block type: 0x{blockId:x2}");

    /// <summary>Creates an error for an unrecognized GIF extension.</summary>
    /// <param name="extensionLabel">The label byte that the decoder could not identify.</param>
    /// <returns>An exception that includes the unknown label in hexadecimal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Exception UnknownExtensionTypeException(int extensionLabel) =>
        new UnknownExtensionTypeException($"Unknown extension type: 0x{extensionLabel:x2}");

    /// <summary>Creates an error when a block declares the wrong size.</summary>
    /// <param name="blockName">The name of the block being decoded.</param>
    /// <param name="expectedBlockSize">The required size in bytes.</param>
    /// <param name="actualBlockSize">The size in bytes declared in the file.</param>
    /// <returns>An exception that identifies the block and both sizes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Exception InvalidBlockSizeException(string blockName, int expectedBlockSize, int actualBlockSize) =>
        new InvalidBlockSizeException(
            $"Invalid block size for {blockName}. Expected {expectedBlockSize}, but was {actualBlockSize}");

    /// <summary>Creates an error when the file does not begin with the GIF signature.</summary>
    /// <param name="signature">The signature text read from the file.</param>
    /// <returns>An exception that includes the unexpected signature.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Exception InvalidSignatureException(string signature) =>
        new InvalidSignatureException($"Invalid file signature: {signature}");

    /// <summary>Creates an error when the decoder does not support the GIF version.</summary>
    /// <param name="version">The version text read from the header.</param>
    /// <returns>An exception that includes the unsupported version.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Exception UnsupportedVersionException(string version) =>
        new UnsupportedGifVersionException($"Unsupported version: {version}");

    /// <summary>Decodes an entire byte array as UTF-8 text.</summary>
    /// <param name="bytes">The encoded text, or null when there is no text.</param>
    /// <returns>The decoded string, or an empty string for null or empty input.</returns>
    internal static string GetString(byte[]? bytes) => bytes is null ? string.Empty : GetString(bytes, 0, bytes.Length);

    /// <summary>Decodes part of a byte array as UTF-8 text.</summary>
    /// <param name="bytes">The array that holds the encoded text.</param>
    /// <param name="index">The zero-based offset of the first byte to decode.</param>
    /// <param name="count">The number of bytes to decode from that offset.</param>
    /// <returns>The text decoded from the selected bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetString(byte[] bytes, int index, int count) => Encoding.UTF8.GetString(bytes, index, count);
}
