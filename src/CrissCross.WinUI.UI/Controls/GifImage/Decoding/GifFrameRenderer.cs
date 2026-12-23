// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#else
using CrissCross.WinUI.UI.Controls.Decompression;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
namespace CrissCross.WinUI.UI.Controls.Decoding;
#endif

/// <summary>Draws the frames of a GIF on a canvas in memory.</summary>
/// <remarks>
/// The canvas holds four bytes for each pixel: blue, green, red and opacity. A pixel is either opaque or fully
/// transparent, so the bytes are the same with and without multiplied opacity. The renderer is not safe for use by two
/// threads at the same time.
/// </remarks>
internal sealed class GifFrameRenderer
{
    /// <summary>The number of bytes in one pixel.</summary>
    internal const int BytesPerPixel = 4;

    /// <summary>The most pixels that one compressed byte can stand for: four codes, each with the longest sequence.</summary>
    private const int MaximumPixelsPerByte = 4 * 4096;

    /// <summary>The offset of the green byte in a pixel.</summary>
    private const int GreenOffset = 1;

    /// <summary>The offset of the red byte in a pixel.</summary>
    private const int RedOffset = 2;

    /// <summary>The offset of the opacity byte in a pixel.</summary>
    private const int OpacityOffset = 3;

    /// <summary>The first row and the row step of each interlace pass.</summary>
    private static readonly (int Start, int Step)[] InterlacePasses = [(0, 8), (4, 8), (2, 4), (1, 2)];

    /// <summary>The frames in playback order.</summary>
    private readonly IList<GifFrame> _frames;

    /// <summary>The colors of the frames that have no colors of their own.</summary>
    private readonly GifColor[]? _globalColors;

    /// <summary>The seekable stream that holds the GIF.</summary>
    private readonly Stream _source;

    /// <summary>The decoded color indexes of each frame, or null if frames are decoded when needed.</summary>
    private readonly byte[][]? _cachedIndexes;

    /// <summary>The compressed data of the frame being decoded.</summary>
    private byte[] _compressed = [];

    /// <summary>The color indexes of the last decoded frame. They are reused for the next frame.</summary>
    private byte[] _indexes = [];

    /// <summary>The canvas before a frame that asks for its removal.</summary>
    private byte[]? _savedPixels;

    /// <summary>The frame that the canvas shows, or -1 for an empty canvas.</summary>
    private int _shownFrame = -1;

    /// <summary>Initializes a new instance of the <see cref="GifFrameRenderer"/> class.</summary>
    /// <param name="metadata">The header, colors and frames of the GIF.</param>
    /// <param name="source">The seekable stream that the metadata came from.</param>
    /// <param name="cacheFrames">True to keep the decoded color indexes of every frame.</param>
    /// <exception cref="GifDecoderException">The GIF holds no frame.</exception>
    internal GifFrameRenderer(GifDataStream metadata, Stream source, bool cacheFrames)
    {
        if (metadata is not { Frames: { Count: > 0 } frames, Header.LogicalScreenDescriptor: { } screen })
        {
            throw new GifDecoderException("The GIF has no frames.");
        }

        _frames = frames;
        _globalColors = metadata.GlobalColorTable;
        _source = source;
        _cachedIndexes = cacheFrames ? new byte[frames.Count][] : null;
        Width = screen.Width;
        Height = screen.Height;
        Stride = Width * BytesPerPixel;
        Pixels = new byte[Stride * Height];
    }

    /// <summary>Gets the width of the canvas in pixels.</summary>
    internal int Width { get; }

    /// <summary>Gets the height of the canvas in pixels.</summary>
    internal int Height { get; }

    /// <summary>Gets the number of bytes in one row of the canvas.</summary>
    internal int Stride { get; }

    /// <summary>Gets the canvas, from the top left pixel to the bottom right one.</summary>
    internal byte[] Pixels { get; }

    /// <summary>Maps stored rows to display rows for a GIF that stores its rows in four passes.</summary>
    /// <param name="height">The number of rows.</param>
    /// <returns>The display row of each stored row.</returns>
    internal static int[] GetInterlacedRows(int height)
    {
        var rows = new int[height];
        var stored = 0;
        foreach (var (start, step) in InterlacePasses)
        {
            for (var row = start; row < height; row += step)
            {
                rows[stored] = row;
                stored++;
            }
        }

        return rows;
    }

    /// <summary>Gets how many pixels a frame can have at most, so that a damaged size does not take all memory.</summary>
    /// <param name="width">The width of the frame.</param>
    /// <param name="height">The height of the frame.</param>
    /// <param name="compressedLength">The number of compressed bytes.</param>
    /// <returns>The number of pixels in the frame, or fewer if the compressed data cannot hold that many.</returns>
    internal static int GetPixelLimit(int width, int height, int compressedLength) =>
        (int)Math.Min(Math.Min((long)width * height, (long)compressedLength * MaximumPixelsPerByte), Array.MaxLength);

    /// <summary>Decodes every frame that is not in the cache yet. It does nothing without a cache.</summary>
    internal void CacheFrames()
    {
        for (var index = 0; index < _cachedIndexes?.Length; index++)
        {
            _ = GetIndexes(index);
        }
    }

    /// <summary>Makes the canvas show a frame.</summary>
    /// <param name="frameIndex">The zero-based number of the frame.</param>
    /// <returns>The area of the canvas that changed. It is empty if the canvas already shows the frame.</returns>
    /// <remarks>
    /// A frame builds on the frames before it. The next frame needs one drawing step, and any other frame starts again
    /// with an empty canvas.
    /// </remarks>
    internal GifRect Render(int frameIndex)
    {
        if (frameIndex < 0 || frameIndex >= _frames.Count || frameIndex == _shownFrame)
        {
            return default;
        }

        var changed = default(GifRect);
        if (frameIndex != _shownFrame + 1)
        {
            Array.Clear(Pixels);
            _shownFrame = -1;
            changed = new(0, 0, Width, Height);
        }

        while (_shownFrame < frameIndex)
        {
            changed = changed.Union(DrawNextFrame());
        }

        return changed;
    }

    /// <summary>Writes one row of pixels.</summary>
    /// <param name="indexes">The color index of each pixel in the row.</param>
    /// <param name="target">The canvas bytes of the row.</param>
    /// <param name="colors">The colors that the indexes name.</param>
    /// <param name="transparentIndex">The index of a transparent pixel, or -1 if there is none.</param>
    private static void DrawLine(ReadOnlySpan<byte> indexes, Span<byte> target, GifColor[] colors, int transparentIndex)
    {
        for (var column = 0; column < indexes.Length; column++)
        {
            var index = indexes[column];
            if (index == transparentIndex || index >= colors.Length)
            {
                continue;
            }

            var color = colors[index];
            var pixel = target.Slice(column * BytesPerPixel, BytesPerPixel);
            pixel[0] = color.B;
            pixel[GreenOffset] = color.G;
            pixel[RedOffset] = color.R;
            pixel[OpacityOffset] = byte.MaxValue;
        }
    }

    /// <summary>Gets the area of a frame that lies on the canvas.</summary>
    /// <param name="frame">The frame.</param>
    /// <returns>The visible area.</returns>
    private GifRect GetFrameArea(GifFrame frame)
    {
        var descriptor = frame.Descriptor!;
        return GifRect.Clip(new(descriptor.Left, descriptor.Top, descriptor.Width, descriptor.Height), Width, Height);
    }

    /// <summary>Removes the shown frame as it asks for, and draws the frame after it.</summary>
    /// <returns>The area of the canvas that changed.</returns>
    private GifRect DrawNextFrame()
    {
        var next = _shownFrame + 1;
        var frame = _frames[next];
        var indexes = GetIndexes(next);
        var changed = RemoveShownFrame();
        if (frame.GraphicControl is { DisposalMethod: GifFrameDisposalMethod.RestorePrevious })
        {
            _savedPixels ??= new byte[Pixels.Length];
            Pixels.CopyTo(_savedPixels, 0);
        }

        DrawIndexes(frame, indexes);
        _shownFrame = next;
        return changed.Union(GetFrameArea(frame));
    }

    /// <summary>Applies the shown frame's rule for what stays on the canvas.</summary>
    /// <returns>The area of the canvas that changed.</returns>
    private GifRect RemoveShownFrame()
    {
        if (_shownFrame < 0)
        {
            return default;
        }

        var frame = _frames[_shownFrame];
        var area = GetFrameArea(frame);
        switch (frame.GraphicControl?.DisposalMethod)
        {
            case GifFrameDisposalMethod.RestoreBackground:
            {
                for (var row = area.Y; row < area.Y + area.Height; row++)
                {
                    Array.Clear(Pixels, (row * Stride) + (area.X * BytesPerPixel), area.Width * BytesPerPixel);
                }

                return area;
            }

            case GifFrameDisposalMethod.RestorePrevious when _savedPixels is not null:
            {
                _savedPixels.CopyTo(Pixels, 0);
                return area;
            }

            default:
                return default;
        }
    }

    /// <summary>Gets the color index of each pixel of a frame, from the cache or from the stream.</summary>
    /// <param name="frameIndex">The zero-based number of the frame.</param>
    /// <returns>The indexes in stored row order. The data can be longer or shorter than the frame.</returns>
    private ReadOnlySpan<byte> GetIndexes(int frameIndex)
    {
        if (_cachedIndexes?[frameIndex] is { } cached)
        {
            return cached;
        }

        var count = Decode(_frames[frameIndex]);
        var indexes = _indexes.AsSpan(0, count);
        if (_cachedIndexes is not null)
        {
            _cachedIndexes[frameIndex] = indexes.ToArray();
        }

        return indexes;
    }

    /// <summary>Decompresses a frame.</summary>
    /// <param name="frame">The frame.</param>
    /// <returns>The number of decoded pixels. It is lower than the pixel count if the data is damaged.</returns>
    private int Decode(GifFrame frame)
    {
        var data = frame.ImageData!;
        _ = _source.Seek(data.CompressedDataStartOffset, SeekOrigin.Begin);
        var length = GifHelpers.ReadDataBlocks(_source, ref _compressed);
        var count = GetPixelLimit(frame.Descriptor!.Width, frame.Descriptor.Height, length);
        if (count == 0)
        {
            return 0;
        }

        if (_indexes.Length < count)
        {
            _indexes = new byte[count];
        }

        using var decoder = new LzwDecompressStream(_compressed, length, data.LzwMinimumCodeSize);
        return decoder.ReadAtLeast(_indexes.AsSpan(0, count), count, throwOnEndOfStream: false);
    }

    /// <summary>Writes a frame's colors to the canvas. A transparent pixel keeps the color under it.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="indexes">The color index of each pixel, in stored row order.</param>
    private void DrawIndexes(GifFrame frame, ReadOnlySpan<byte> indexes)
    {
        var descriptor = frame.Descriptor!;
        var area = GetFrameArea(frame);
        var colors = frame.LocalColorTable ?? _globalColors;
        if (colors is null || area.IsEmpty)
        {
            return;
        }

        var transparentIndex = frame.GraphicControl is { HasTransparency: true } control ? control.TransparencyIndex : -1;
        var rows = descriptor.Interlace ? GetInterlacedRows(descriptor.Height) : null;
        for (var stored = 0; stored < descriptor.Height && stored * descriptor.Width < indexes.Length; stored++)
        {
            var row = rows is null ? stored : rows[stored];
            if (row >= area.Height)
            {
                continue;
            }

            var line = indexes[(stored * descriptor.Width)..];
            var target = Pixels.AsSpan(((area.Y + row) * Stride) + (area.X * BytesPerPixel), area.Width * BytesPerPixel);
            DrawLine(line[..Math.Min(line.Length, area.Width)], target, colors, transparentIndex);
        }
    }
}
