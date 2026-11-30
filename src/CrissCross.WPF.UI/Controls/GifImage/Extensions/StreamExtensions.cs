// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Extensions;
#else
namespace CrissCross.WPF.UI.Controls.Extensions;
#endif

/// <summary>Provides stream operations used to load and decode GIF images.</summary>
internal static class StreamExtensions
{
    /// <summary>Adds exact reads and copy progress reporting to streams.</summary>
    /// <param name="stream">The stream to read, write or wrap, depending on the operation.</param>
    extension(Stream stream)
    {
        /// <summary>Reads exactly the requested number of bytes, retrying partial reads.</summary>
        /// <param name="buffer">The array that receives the bytes.</param>
        /// <param name="offset">The zero-based starting index in the array.</param>
        /// <param name="count">The number of bytes to read.</param>
        /// <param name="cancellationToken">Cancels a pending read.</param>
        /// <returns>A task that completes when the requested range is filled.</returns>
        /// <exception cref="EndOfStreamException">The stream ends before the requested number of bytes is read.</exception>
        internal async Task ReadAllAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken = default)
        {
            var n = 0;
            for (var totalRead = 0; totalRead < count; totalRead += n)
            {
                n = await stream.ReadBufferAsync(buffer, offset + totalRead, count - totalRead, cancellationToken);
                if (n == 0)
                {
                    throw new EndOfStreamException();
                }
            }
        }

        /// <summary>Reads exactly the requested number of bytes before returning.</summary>
        /// <param name="buffer">The array that receives the bytes.</param>
        /// <param name="offset">The zero-based starting index in the array.</param>
        /// <param name="count">The number of bytes to read.</param>
        /// <exception cref="EndOfStreamException">The stream ends before the requested number of bytes is read.</exception>
        internal void ReadAll(byte[] buffer, int offset, int count)
        {
            var n = 0;
            for (var totalRead = 0; totalRead < count; totalRead += n)
            {
                n = stream.Read(buffer, offset + totalRead, count - totalRead);
                if (n == 0)
                {
                    throw new EndOfStreamException();
                }
            }
        }

        /// <summary>Reads one byte asynchronously.</summary>
        /// <param name="cancellationToken">Cancels a pending read.</param>
        /// <returns>A task that yields the byte from 0 to 255, or -1 at the end of the stream.</returns>
        internal async Task<int> ReadByteAsync(CancellationToken cancellationToken = default)
        {
            var buffer = new byte[1];
            var n = await stream.ReadBufferAsync(buffer, 0, 1, cancellationToken);
            return n switch
            {
                0 => -1,
                _ => buffer[0],
            };
        }

        /// <summary>Wraps the source in a buffered stream if needed.</summary>
        /// <returns>The source if buffered, or a wrapper that closes the source when disposed.</returns>
        internal Stream AsBuffered() => stream is BufferedStream bs ? bs : new BufferedStream(stream);

        /// <summary>Copies the remaining bytes to another stream without closing either stream.</summary>
        /// <param name="destination">The stream that receives the copied bytes at its current position.</param>
        /// <param name="progress">Receives the total number of bytes copied after each write. May be null.</param>
        /// <param name="bufferSize">The copy buffer size in bytes. The default is 81,920.</param>
        /// <param name="cancellationToken">Cancels pending reads or writes.</param>
        /// <returns>A task that completes after the last write.</returns>
        internal async Task CopyToAsync(
            Stream destination,
            IProgress<long> progress,
            int bufferSize = 81_920,
            CancellationToken cancellationToken = default)
        {
            var buffer = new byte[bufferSize];
            int bytesRead;
            long bytesCopied = 0;
            while (
                (
                    bytesRead = await stream
                        .ReadBufferAsync(buffer, 0, buffer.Length, cancellationToken)
                        .ConfigureAwait(false)) != 0)
            {
                await destination.WriteBufferAsync(buffer, 0, bytesRead, cancellationToken).ConfigureAwait(false);
                bytesCopied += bytesRead;
                progress?.Report(bytesCopied);
            }
        }

        /// <summary>Makes a single asynchronous read into the requested array range.</summary>
        /// <param name="buffer">The array that receives the bytes.</param>
        /// <param name="offset">The zero-based starting index in the array.</param>
        /// <param name="count">The maximum number of bytes to read.</param>
        /// <param name="cancellationToken">Cancels a pending read.</param>
        /// <returns>A task that yields the number of bytes read. A read can return less than requested.</returns>
#if NET472 || NET48 || NET481
        internal Task<int> ReadBufferAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken = default) => stream.ReadAsync(buffer, offset, count, cancellationToken);
#else
        internal Task<int> ReadBufferAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken = default) => stream.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
#endif

        /// <summary>Writes an array range to the current stream position.</summary>
        /// <param name="buffer">The source array containing the bytes to write.</param>
        /// <param name="offset">The zero-based index of the first byte to write.</param>
        /// <param name="count">The number of bytes to write.</param>
        /// <param name="cancellationToken">Cancels a pending write.</param>
        /// <returns>A task that completes when the range has been written.</returns>
#if NET472 || NET48 || NET481
        internal Task WriteBufferAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken = default) => stream.WriteAsync(buffer, offset, count, cancellationToken);
#else
        internal Task WriteBufferAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken = default) => stream.WriteAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
#endif
    }
}
