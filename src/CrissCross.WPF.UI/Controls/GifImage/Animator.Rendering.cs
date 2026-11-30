// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
using CrissCross.WPF.UI.Controls.Decompression;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Extensions;
#else
using CrissCross.WPF.UI.Controls.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains GIF frame decoding and rendering operations.</summary>
public abstract partial class Animator
{
#if !(NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER)

    /// <summary>Disposes a stream synchronously for targets without async disposal.</summary>
    /// <param name="stream">The stream.</param>
    private static void DisposeStream(Stream stream) => stream.Dispose();
#endif

    /// <summary>Copies bytes from a locked bitmap into the start of a managed buffer.</summary>
    /// <param name="buffer">The destination array. It must hold the requested byte count.</param>
    /// <param name="bitmap">The locked bitmap to read.</param>
    /// <param name="offset">The byte offset in the bitmap's backing memory.</param>
    /// <param name="length">The number of bytes to copy.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CopyFromBitmap(byte[] buffer, WriteableBitmap bitmap, int offset, int length) =>
        Marshal.Copy(bitmap.BackBuffer + offset, buffer, 0, length);

    /// <summary>Copies bytes from the start of a managed buffer into a locked bitmap.</summary>
    /// <param name="buffer">The array that holds the bytes to write.</param>
    /// <param name="bitmap">The locked bitmap to update.</param>
    /// <param name="offset">The destination byte offset in the bitmap's backing memory.</param>
    /// <param name="length">The number of bytes to copy.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CopyToBitmap(byte[] buffer, WriteableBitmap bitmap, int offset, int length) =>
        Marshal.Copy(buffer, 0, bitmap.BackBuffer + offset, length);

    /// <summary>Creates a 96 DPI bitmap with four bytes per pixel for blue, green, red, and opacity.</summary>
    /// <param name="metadata">The GIF metadata that supplies the canvas dimensions.</param>
    /// <returns>A writable bitmap the size of the GIF canvas.</returns>
    private static WriteableBitmap CreateBitmap(GifDataStream metadata)
    {
        var desc = metadata.Header?.LogicalScreenDescriptor;
        return new(desc!.Width, desc.Height, BitmapDpi, BitmapDpi, PixelFormats.Bgra32, null);
    }

    /// <summary>Allocates a reusable buffer large enough for any frame's compressed data.</summary>
    /// <param name="metadata">The compressed data offsets for all frames.</param>
    /// <param name="stream">The GIF stream, whose length bounds the final frame.</param>
    /// <returns>A byte buffer with four extra bytes for the decoder to read ahead.</returns>
    private static byte[] CreateIndexStreamBuffer(GifDataStream metadata, Stream stream)
    {
        // Find the size of the largest frame pixel data
        // (ignoring the fact that we include the next frame's header)
        var maxSize = stream.Length - metadata.Frames![^1].ImageData!.CompressedDataStartOffset;
        if (metadata.Frames is { Count: > 1 } frames)
        {
            for (var index = 1; index < frames.Count; index++)
            {
                var size = frames[index].ImageData!.CompressedDataStartOffset - frames[index - 1].ImageData!.CompressedDataStartOffset;
                if (size > maxSize)
                {
                    maxSize = size;
                }
            }
        }

        return new byte[maxSize + BitReaderLookaheadPaddingBytes];
    }

    /// <summary>Collects the color table and transparency index required for each frame.</summary>
    /// <param name="metadata">The frames and any local or global color tables.</param>
    /// <returns>A palette for each zero-based frame index.</returns>
    private static Dictionary<int, GifPalette> CreatePalettes(GifDataStream metadata)
    {
        var palettes = new Dictionary<int, GifPalette>();
        Color[]? globalColorTable = null;
        if (metadata.Header?.LogicalScreenDescriptor?.HasGlobalColorTable == true)
        {
            globalColorTable = ConvertColorTable(metadata.GlobalColorTable);
        }

        for (var i = 0; i < metadata.Frames?.Count; i++)
        {
            var frame = metadata.Frames[i];
            palettes[i] = new(GetTransparencyIndex(frame), GetFrameColorTable(frame, globalColorTable)!);
        }

        return palettes;
    }

    /// <summary>Gets the color table for a GIF frame.</summary>
    /// <param name="frame">The GIF frame.</param>
    /// <param name="globalColorTable">The fallback color table, or null if the GIF has no global table.</param>
    /// <returns>The frame's local table if declared. Otherwise, the supplied global table.</returns>
    private static Color[]? GetFrameColorTable(GifFrame frame, Color[]? globalColorTable) => frame.Descriptor?.HasLocalColorTable == true
        ? ConvertColorTable(frame.LocalColorTable)
        : globalColorTable;

    /// <summary>Converts GIF palette entries to WPF colors.</summary>
    /// <param name="colors">The GIF palette entries.</param>
    /// <returns>The converted color table, or <see langword="null"/>.</returns>
    private static Color[]? ConvertColorTable(GifColor[]? colors)
    {
        if (colors is null)
        {
            return null;
        }

        var converted = new Color[colors.Length];
        for (var index = 0; index < colors.Length; index++)
        {
            var color = colors[index];
            converted[index] = Color.FromArgb(0xFF, color.R, color.G, color.B);
        }

        return converted;
    }

    /// <summary>Gets the transparency index for a GIF frame.</summary>
    /// <param name="frame">The GIF frame.</param>
    /// <returns>The transparency index, or <see langword="null"/>.</returns>
    private static int? GetTransparencyIndex(GifFrame frame) =>
        frame.GraphicControl is { HasTransparency: true } gce ? gce.TransparencyIndex : null;

    /// <summary>Resolves the requested repeat setting against the GIF's stored repeat count.</summary>
    /// <param name="metadata">The GIF metadata that supplies the fallback repeat count.</param>
    /// <param name="repeatBehavior">A caller override, or the default setting to follow the GIF.</param>
    /// <returns>The caller override if supplied. Otherwise, the repeat behavior from the GIF.</returns>
    private static RepeatBehavior GetActualRepeatBehavior(GifDataStream metadata, RepeatBehavior repeatBehavior) =>
        repeatBehavior == default ? GetRepeatBehaviorFromGif(metadata) : repeatBehavior;

    /// <summary>Reads the delay for one frame.</summary>
    /// <param name="frame">The frame whose graphic control may specify a delay.</param>
    /// <returns>The frame's delay, or 100 milliseconds if the delay is absent or zero.</returns>
    private static TimeSpan GetFrameDelay(GifFrame frame)
    {
        var gce = frame.GraphicControl;
        return gce is not null && gce.Delay != 0
            ? TimeSpan.FromMilliseconds(gce.Delay)
            : TimeSpan.FromMilliseconds(DefaultFrameDelayMilliseconds);
    }

    /// <summary>Converts the GIF's loop count to WPF repeat behavior.</summary>
    /// <param name="metadata">The GIF metadata containing the loop count.</param>
    /// <returns>Infinite playback when the count is zero, or the specified number of runs.</returns>
    private static RepeatBehavior GetRepeatBehaviorFromGif(GifDataStream metadata) => metadata.RepeatCount == 0 ? RepeatBehavior.Forever : new RepeatBehavior(metadata.RepeatCount);

    /// <summary>Maps stored rows to display rows for a GIF that encodes its rows in four passes.</summary>
    /// <param name="height">The number of rows to map.</param>
    /// <returns>The zero-based display row for each row in the encoded order.</returns>
    private static int[] InterlacedRows(int height)
    {
        /*
         * 4 passes:
         * Pass 1: rows 0, 8, 16, 24...
         * Pass 2: rows 4, 12, 20, 28...
         * Pass 3: rows 2, 6, 10, 14...
         * Pass 4: rows 1, 3, 5, 7...
         * */
        var rows = new int[height];
        var rowIndex = 0;
        var starts = new[] { InterlaceFirstPassStart, InterlaceSecondPassStart, InterlaceThirdPassStart, InterlaceFourthPassStart };
        var steps = new[] { InterlaceCoarseStep, InterlaceCoarseStep, InterlaceMediumStep, InterlaceFineStep };
        for (var passIndex = 0; passIndex < starts.Length; passIndex++)
        {
            for (var y = starts[passIndex]; y < height; y += steps[passIndex])
            {
                rows[rowIndex] = y;
                rowIndex++;
            }
        }

        return rows;
    }

    /// <summary>Maps stored rows directly to display rows for a GIF stored from top to bottom.</summary>
    /// <param name="height">The number of rows to map.</param>
    /// <returns>The row indexes from zero up to, but not including, the height.</returns>
    private static int[] NormalRows(int height)
    {
        var rows = new int[height];
        for (var index = 0; index < rows.Length; index++)
        {
            rows[index] = index;
        }

        return rows;
    }

    /// <summary>Writes one pixel in blue, green, red, and opacity byte order.</summary>
    /// <param name="lineBuffer">The array holding the row's pixels.</param>
    /// <param name="color">The color to write, including opacity.</param>
    /// <param name="startIndex">The byte offset at which the pixel starts.</param>
    private static void WriteColor(byte[] lineBuffer, Color color, int startIndex)
    {
        lineBuffer[startIndex] = color.B;
        lineBuffer[startIndex + BgraGreenOffset] = color.G;
        lineBuffer[startIndex + BgraRedOffset] = color.R;
        lineBuffer[startIndex + BgraAlphaOffset] = color.A;
    }

    /// <summary>Clears the bitmap area described by a GIF rectangle.</summary>
    /// <param name="rect">The GIF rectangle to clear. The caller must supply a rectangle.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ClearArea(IGifRect? rect) => ClearArea(new Int32Rect(rect!.Left, rect.Top, rect.Width, rect.Height));

    /// <summary>Clears the given bitmap area to transparent black and marks it for redraw.</summary>
    /// <param name="rect">The area to clear, in bitmap pixels.</param>
    private void ClearArea(Int32Rect rect)
    {
        var bufferLength = BgraBytesPerPixel * rect.Width;
        var lineBuffer = new byte[bufferLength];
        for (var y = 0; y < rect.Height; y++)
        {
            var offset = ((rect.Y + y) * _stride) + (BgraBytesPerPixel * rect.X);
            CopyToBitmap(lineBuffer, _bitmap, offset, bufferLength);
        }

        _bitmap.AddDirtyRect(new(rect.X, rect.Y, rect.Width, rect.Height));
    }

    /// <summary>Builds a timer from the frame delays and the effective repeat setting.</summary>
    /// <param name="metadata">The frames and their delay settings.</param>
    /// <param name="repeatBehavior">A caller override, or the default setting to use the GIF's count.</param>
    /// <returns>A timer configured to report when the animation completes.</returns>
    private TimingManager CreateTimingManager(GifDataStream metadata, RepeatBehavior repeatBehavior)
    {
        var actualRepeatBehavior = GetActualRepeatBehavior(metadata, repeatBehavior);

        var manager = new TimingManager(actualRepeatBehavior);
        foreach (var frame in metadata.Frames!)
        {
            manager.Add(GetFrameDelay(frame));
        }

        manager.Completed += TimingManagerCompleted;
        return manager;
    }

    /// <summary>Applies the last frame's disposal rule and saves the canvas if the next frame needs it.</summary>
    /// <param name="currentFrame">The frame about to be drawn, whose rule may require saving the canvas.</param>
    private void DisposePreviousFrame(GifFrame currentFrame)
    {
        var pgce = _previousFrame?.GraphicControl;
        if (pgce is not null)
        {
            Action disposePreviousFrame = pgce.DisposalMethod switch
            {
                GifFrameDisposalMethod.None or GifFrameDisposalMethod.DoNotDispose => static () => { },
                GifFrameDisposalMethod.RestoreBackground => () =>
                    ClearArea(GetFixedUpFrameRect(_previousFrame?.Descriptor)),
                GifFrameDisposalMethod.RestorePrevious => RestorePreviousFrame,
                _ => static () => { },
            };

            disposePreviousFrame();
        }

        if (currentFrame.GraphicControl is not { DisposalMethod: GifFrameDisposalMethod.RestorePrevious })
        {
            return;
        }

        CopyFromBitmap(_previousBackBuffer, _bitmap, 0, _previousBackBuffer.Length);
    }

    /// <summary>Limits the frame's width and height to the remaining area of the canvas.</summary>
    /// <param name="desc">The frame's declared position and size. The caller must supply a descriptor.</param>
    /// <returns>The frame rectangle with its right and bottom edges limited to the canvas.</returns>
    private Int32Rect GetFixedUpFrameRect(GifImageDescriptor? desc)
    {
        var width = Math.Min(desc!.Width, _bitmap.PixelWidth - desc.Left);
        var height = Math.Min(desc.Height, _bitmap.PixelHeight - desc.Top);
        return new(desc.Left, desc.Top, width, height);
    }

    /// <summary>Copies a frame's compressed palette indexes into an existing buffer.</summary>
    /// <param name="frameIndex">The zero-based index of the frame to read.</param>
    /// <param name="buffer">The destination array, large enough for the compressed frame data.</param>
    /// <returns>A task that completes when the frame's data blocks have been copied.</returns>
    private async Task GetIndexBytesAsync(int frameIndex, byte[] buffer)
    {
        var startPosition = _metadata.Frames![frameIndex].ImageData!.CompressedDataStartOffset;

        _ = _sourceStream.Seek(startPosition, SeekOrigin.Begin);
#if NET8_0_OR_GREATER
        await using var memoryStream = new MemoryStream(buffer);
#else
        using var memoryStream = new MemoryStream(buffer);
#endif
        await GifHelpers.CopyDataBlocksToStreamAsync(_sourceStream, memoryStream).ConfigureAwait(false);
    }

    /// <summary>Reads a frame's compressed blocks and opens a stream that decodes them into palette indexes.</summary>
    /// <param name="frame">The frame whose data offset and decoder settings to use.</param>
    /// <param name="cancellationToken">A token that cancels reading the compressed blocks.</param>
    /// <returns>A task that supplies a stream over the reusable buffer. Read it before loading another frame.</returns>
    /// <exception cref="OperationCanceledException">The caller cancels the read.</exception>
    private async Task<Stream> GetIndexStreamAsync(GifFrame frame, CancellationToken cancellationToken)
    {
        var data = frame.ImageData;
        cancellationToken.ThrowIfCancellationRequested();
        _ = _sourceStream.Seek(data!.CompressedDataStartOffset, SeekOrigin.Begin);
#if NET8_0_OR_GREATER
        await using (var ms = new MemoryStream(_indexStreamBuffer))
#else
        using (var ms = new MemoryStream(_indexStreamBuffer))
#endif
        {
            await GifHelpers.CopyDataBlocksToStreamAsync(_sourceStream, ms, cancellationToken).ConfigureAwait(false);
        }

        return new LzwDecompressStream(_indexStreamBuffer, data.LzwMinimumCodeSize);
    }

    /// <summary>Decodes all frames into the in-memory cache of palette indexes.</summary>
    /// <returns>A task that completes when every frame has been decoded and stored.</returns>
    private async Task LoadFrames()
    {
        var biggestFrameSize = 0L;
        for (var frameIndex = 0; frameIndex < _metadata.Frames!.Count; frameIndex++)
        {
            var startPosition = _metadata.Frames![frameIndex].ImageData!.CompressedDataStartOffset;
            var endPosition =
                _metadata.Frames.Count == frameIndex + 1
                    ? _sourceStream.Length
                    : _metadata.Frames![frameIndex + 1].ImageData!.CompressedDataStartOffset - 1;
            biggestFrameSize = Math.Max(endPosition - startPosition, biggestFrameSize);
        }

        var indexCompressedBytes = new byte[biggestFrameSize];
        for (var frameIndex = 0; frameIndex < _metadata.Frames.Count; frameIndex++)
        {
            var frame = _metadata.Frames[frameIndex];
            var frameDesc = _metadata.Frames[frameIndex].Descriptor;
            await GetIndexBytesAsync(frameIndex, indexCompressedBytes);
#if NET8_0_OR_GREATER
            await using var indexDecompressedStream = new LzwDecompressStream(
                indexCompressedBytes,
                frame.ImageData!.LzwMinimumCodeSize);
#else
            using var indexDecompressedStream = new LzwDecompressStream(
                indexCompressedBytes,
                frame.ImageData!.LzwMinimumCodeSize);
#endif
            _cachedFrameBytes![frameIndex] = new byte[frameDesc!.Width * frameDesc.Height];

            await indexDecompressedStream.ReadAllAsync(
                _cachedFrameBytes[frameIndex],
                0,
                frameDesc.Width * frameDesc.Height);
        }
    }

    /// <summary>Composes a frame over the existing canvas and marks the affected rectangle for redraw.</summary>
    /// <param name="frameIndex">The zero-based frame index. A negative index does nothing.</param>
    /// <param name="cancellationToken">A token that cancels reading a frame that is not cached.</param>
    /// <returns>A task that completes when the frame is drawn or skipped.</returns>
    private async Task RenderFrameAsync(int frameIndex, CancellationToken cancellationToken)
    {
        if (frameIndex < 0)
        {
            return;
        }

        var frame = _metadata.Frames![frameIndex];
        var desc = frame.Descriptor;
        var rect = GetFixedUpFrameRect(desc);

        Stream? indexStream = null;
        if (!_cacheFrameDataInMemory)
        {
            indexStream = await GetIndexStreamAsync(frame, cancellationToken);
        }

#if NET6_0_OR_GREATER
        await using (indexStream)
#else
        using (indexStream)
#endif
        using (_bitmap.LockInScope())
        {
            UpdatePreviousFrame(frameIndex, frame);
            var lineBuffer = new byte[(BgraBytesPerPixel * rect.Width)];

            var palette = _palettes[frameIndex];
            var transparencyIndex = palette.TransparencyIndex ?? -1;
            var rows = desc!.Interlace ? InterlacedRows(rect.Height) : NormalRows(rect.Height);
            var indexBuffer = await GetFrameIndexBufferAsync(frameIndex, frame, desc, indexStream, cancellationToken);

            RenderFrameRows(desc, rect, rows, indexBuffer, lineBuffer, palette, transparencyIndex);

            _bitmap.AddDirtyRect(rect);
        }

        _previousFrame = frame;
        _previousFrameIndex = frameIndex;
    }

    /// <summary>Gets a frame's decoded palette indexes from the cache or the decoding stream.</summary>
    /// <param name="frameIndex">The zero-based index to look up in the frame cache.</param>
    /// <param name="frame">The requested frame. The method reads its dimensions from the supplied descriptor.</param>
    /// <param name="desc">The descriptor that gives the number of decoded pixels to read.</param>
    /// <param name="indexStream">The decoding stream to read when caching is disabled. Otherwise, null is sufficient.</param>
    /// <param name="cancellationToken">A token that cancels a read from the decoding stream.</param>
    /// <returns>A task that supplies one palette index per decoded pixel.</returns>
    private async Task<byte[]> GetFrameIndexBufferAsync(
        int frameIndex,
        GifFrame frame,
        GifImageDescriptor desc,
        Stream? indexStream,
        CancellationToken cancellationToken)
    {
        _ = frame;
        if (_cacheFrameDataInMemory)
        {
            return _cachedFrameBytes![frameIndex];
        }

        var indexBuffer = new byte[desc.Width * desc.Height];
        await indexStream!.ReadAllAsync(indexBuffer, 0, indexBuffer.Length, cancellationToken);
        return indexBuffer;
    }

    /// <summary>Renders frame rows into the bitmap.</summary>
    /// <param name="desc">The frame descriptor.</param>
    /// <param name="rect">The frame rectangle.</param>
    /// <param name="rows">The rows to render.</param>
    /// <param name="indexBuffer">The index buffer.</param>
    /// <param name="lineBuffer">The line buffer.</param>
    /// <param name="palette">The GIF palette.</param>
    /// <param name="transparencyIndex">The transparency index.</param>
    private void RenderFrameRows(
        GifImageDescriptor desc,
        Int32Rect rect,
        int[] rows,
        byte[] indexBuffer,
        byte[] lineBuffer,
        GifPalette palette,
        int transparencyIndex)
    {
        for (var y = 0; y < rect.Height; y++)
        {
            var offset = ((desc.Top + rows[y]) * _stride) + (desc.Left * BgraBytesPerPixel);

            if (transparencyIndex >= 0)
            {
                CopyFromBitmap(lineBuffer, _bitmap, offset, lineBuffer.Length);
            }

            for (var x = 0; x < rect.Width; x++)
            {
                var index = indexBuffer[x + (y * desc.Width)];
                if (index != transparencyIndex)
                {
                    WriteColor(lineBuffer, palette[index], BgraBytesPerPixel * x);
                }
            }

            CopyToBitmap(lineBuffer, _bitmap, offset, lineBuffer.Length);
        }
    }

    /// <summary>Updates the previous frame state before rendering the next frame.</summary>
    /// <param name="frameIndex">The frame index.</param>
    /// <param name="frame">The frame.</param>
    private void UpdatePreviousFrame(int frameIndex, GifFrame frame)
    {
        if (frameIndex < _previousFrameIndex)
        {
            ClearArea(_metadata.Header?.LogicalScreenDescriptor);
            return;
        }

        DisposePreviousFrame(frame);
    }

    /// <summary>Restores the previous full bitmap buffer.</summary>
    private void RestorePreviousFrame()
    {
        CopyToBitmap(_previousBackBuffer, _bitmap, 0, _previousBackBuffer.Length);
        var desc = _metadata.Header?.LogicalScreenDescriptor;
        var rect = new Int32Rect(0, 0, desc!.Width, desc.Height);
        _bitmap.AddDirtyRect(rect);
    }

    /// <summary>Draws each frame while its timer runs. It waits for both operations before advancing.</summary>
    /// <param name="cancellationToken">A token that stops the playback loop and pending frame reads.</param>
    /// <returns>A task that completes when the timer reaches its repeat limit.</returns>
    /// <exception cref="OperationCanceledException">The playback token is canceled.</exception>
    private async Task RunAsync(CancellationToken cancellationToken)
    {
        if (_loadFramesDataTask is not null)
        {
            await _loadFramesDataTask;
        }

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var timing = _timingManager.NextAsync(cancellationToken);
            var rendering = RenderFrameAsync(CurrentFrameIndex, cancellationToken);
            await Task.WhenAll(timing, rendering);
            if (!await timing)
            {
                break;
            }

            CurrentFrameIndex = (CurrentFrameIndex + 1) % FrameCount;
        }
    }

    /// <summary>Forwards the timer's completion to the animation target.</summary>
    /// <param name="sender">The timer that reported completion.</param>
    /// <param name="e">The completion event data. The animator creates its own event data for listeners.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void TimingManagerCompleted(object? sender, EventArgs e) => OnAnimationCompleted();

    /// <summary>Maps GIF palette indexes to WPF colors for one frame.</summary>
    /// <param name="transparencyIndex">The index that leaves the previous pixel visible, or null if none.</param>
    /// <param name="colors">The color for each palette index.</param>
    internal sealed class GifPalette(int? transparencyIndex, Color[] colors)
    {
        /// <summary>Gets the index of a transparent pixel, or null if the frame has no transparent index.</summary>
        internal int? TransparencyIndex { get; } = transparencyIndex;

        /// <summary>Gets the color at a palette index.</summary>
        /// <param name="i">The zero-based palette index.</param>
        /// <value>The stored WPF color for that index.</value>
        internal Color this[int i] => colors[i];
    }
}
