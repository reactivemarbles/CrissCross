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

/// <summary>Provides portable exact reads for GIF metadata and compressed data.</summary>
internal static class GifStreamOperations
{
    /// <summary>Reads an entire range, retrying partial reads.</summary>
    /// <param name="stream">The source stream.</param>
    /// <param name="buffer">The destination buffer.</param>
    /// <param name="offset">The destination offset.</param>
    /// <param name="count">The byte count.</param>
    /// <exception cref="EndOfStreamException">The source ends before the range is filled.</exception>
    internal static void ReadAll(Stream stream, byte[] buffer, int offset, int count)
    {
        while (count > 0)
        {
            var read = stream.Read(buffer, offset, count);
            if (read == 0)
            {
                throw new EndOfStreamException();
            }

            offset += read;
            count -= read;
        }
    }

    /// <summary>Reads an entire range asynchronously, retrying partial reads.</summary>
    /// <param name="stream">The source stream.</param>
    /// <param name="buffer">The destination buffer.</param>
    /// <param name="offset">The destination offset.</param>
    /// <param name="count">The byte count.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>A task that completes when the range is filled.</returns>
    /// <exception cref="EndOfStreamException">The source ends before the range is filled.</exception>
    internal static async Task ReadAllAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken = default)
    {
        while (count > 0)
        {
            var read = await ReadBufferAsync(stream, buffer, offset, count, cancellationToken).ConfigureAwait(false);
            if (read == 0)
            {
                throw new EndOfStreamException();
            }

            offset += read;
            count -= read;
        }
    }

    /// <summary>Reads one byte asynchronously.</summary>
    /// <param name="stream">The source stream.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The byte, or -1 at the end of the stream.</returns>
    internal static async Task<int> ReadByteAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        var buffer = new byte[1];
        return await ReadBufferAsync(stream, buffer, 0, 1, cancellationToken).ConfigureAwait(false) == 0 ? -1 : buffer[0];
    }

    /// <summary>Writes a buffer range asynchronously.</summary>
    /// <param name="stream">The destination stream.</param>
    /// <param name="buffer">The source buffer.</param>
    /// <param name="offset">The source offset.</param>
    /// <param name="count">The byte count.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <returns>A task that completes when the bytes are written.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task WriteBufferAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
#if NET6_0_OR_GREATER
        stream.WriteAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
#else
        stream.WriteAsync(buffer, offset, count, cancellationToken);
#endif

    /// <summary>Reads a buffer range with the APIs available on the target framework.</summary>
    /// <param name="stream">The source stream.</param>
    /// <param name="buffer">The destination buffer.</param>
    /// <param name="offset">The destination offset.</param>
    /// <param name="count">The byte count.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>A task that supplies the number of bytes read.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task<int> ReadBufferAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
#if NET6_0_OR_GREATER
        stream.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
#else
        stream.ReadAsync(buffer, offset, count, cancellationToken);
#endif
}
