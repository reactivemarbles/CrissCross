// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Writes small GIF files one block at a time.</summary>
internal sealed class GifBuilder
{
    /// <summary>The number of colors in the shared palette.</summary>
    internal const int ColorCount = 4;

    /// <summary>The distance between two color values of the palette.</summary>
    internal const int ColorStep = 10;

    /// <summary>The distance between the red and the blue value of a color.</summary>
    internal const int BlueOffset = 2;

    /// <summary>The flags of a palette with two colors.</summary>
    private const byte SmallPaletteFlags = 0x80;

    /// <summary>The smallest code size of the frames.</summary>
    private const byte CodeSize = 2;

    /// <summary>The code that resets the decoder.</summary>
    private const int ClearCode = 4;

    /// <summary>The code that ends a frame.</summary>
    private const int StopCode = 5;

    /// <summary>The width of the codes. The table never grows, because each pixel follows a reset.</summary>
    private const int CodeWidth = 3;

    /// <summary>The number of bits in a byte.</summary>
    private const int BitsPerByte = 8;

    /// <summary>The longest data block.</summary>
    private const int BlockLength = 255;

    /// <summary>The flags of a palette with four colors.</summary>
    private const byte PaletteFlags = 0x81;

    /// <summary>The flag of a frame that stores its rows in four passes.</summary>
    private const byte InterlaceFlag = 0x40;

    /// <summary>The number of bits before the disposal method.</summary>
    private const int DisposalShift = 2;

    /// <summary>The bytes so far.</summary>
    private readonly List<byte> _bytes = [];

    /// <summary>Initializes a new instance of the <see cref="GifBuilder"/> class.</summary>
    /// <param name="canvas">A drawing of the canvas, with one letter for each pixel and a slash between rows.</param>
    /// <param name="hasColors">Whether the file has a shared palette.</param>
    internal GifBuilder(string canvas, bool hasColors = true)
    {
        var rows = canvas.Split('/');
        _bytes.AddRange("GIF89a"u8);
        WriteNumber(rows[0].Length);
        WriteNumber(rows.Length);
        _ = Raw(hasColors ? PaletteFlags : (byte)0, 0, 0);
        if (!hasColors)
        {
            return;
        }

        for (var color = 1; color <= ColorCount; color++)
        {
            var red = color * ColorStep;
            _ = Raw((byte)red, (byte)(red + 1), (byte)(red + BlueOffset));
        }
    }

    /// <summary>Adds bytes as they are.</summary>
    /// <param name="bytes">The bytes.</param>
    /// <returns>The builder.</returns>
    internal GifBuilder Raw(params ReadOnlySpan<byte> bytes)
    {
        _bytes.AddRange(bytes);
        return this;
    }

    /// <summary>Adds the settings of the next frame.</summary>
    /// <param name="disposal">What happens to the frame afterwards.</param>
    /// <param name="delay">The delay in hundredths of a second.</param>
    /// <param name="transparentIndex">The index of the transparent color, or null for none.</param>
    /// <returns>The builder.</returns>
    internal GifBuilder Control(GifFrameDisposalMethod disposal, int delay = 0, byte? transparentIndex = null)
    {
        var flags = ((int)disposal << DisposalShift) | (transparentIndex.HasValue ? 1 : 0);
        _ = Raw(0x21, 0xF9, 0x04, (byte)flags);
        WriteNumber(delay);
        return Raw(transparentIndex ?? 0, 0);
    }

    /// <summary>Adds the data of an application, such as the number of passes.</summary>
    /// <param name="application">The eleven letters that name the application.</param>
    /// <param name="data">The data block.</param>
    /// <returns>The builder.</returns>
    internal GifBuilder Application(string application, params ReadOnlySpan<byte> data)
    {
        _ = Raw(0x21, 0xFF, (byte)application.Length).Raw(Encoding.ASCII.GetBytes(application));
        WriteBlocks(data);
        return this;
    }

    /// <summary>Adds a comment.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The builder.</returns>
    internal GifBuilder Comment(string text)
    {
        _ = Raw(0x21, 0xFE);
        WriteBlocks(Encoding.UTF8.GetBytes(text));
        return this;
    }

    /// <summary>Adds a frame.</summary>
    /// <param name="drawing">
    /// The frame from the top left corner of the canvas, with a slash between stored rows. Digits are color indexes, dots
    /// are the space before the frame, and dashes are pixels that the data lacks.
    /// </param>
    /// <param name="isInterlaced">Whether the rows are stored in four passes.</param>
    /// <param name="isComplete">Whether the data ends with a stop code.</param>
    /// <returns>The builder.</returns>
    internal GifBuilder Frame(string drawing, bool isInterlaced = false, bool isComplete = true)
    {
        WriteDescriptor(drawing, isInterlaced ? InterlaceFlag : (byte)0);
        WritePixels(drawing, isComplete);
        return this;
    }

    /// <summary>Adds a frame with a palette of two colors.</summary>
    /// <param name="drawing">The frame.</param>
    /// <param name="colors">The red, green and blue values of both colors.</param>
    /// <returns>The builder.</returns>
    internal GifBuilder FrameWithColors(string drawing, ReadOnlySpan<byte> colors)
    {
        WriteDescriptor(drawing, SmallPaletteFlags);
        _bytes.AddRange(colors);
        WritePixels(drawing, true);
        return this;
    }

    /// <summary>Gets the bytes with an end marker.</summary>
    /// <returns>The file.</returns>
    internal byte[] ToArray() => [.. _bytes, 0x3B];

    /// <summary>Opens the file with an end marker.</summary>
    /// <returns>The stream.</returns>
    internal MemoryStream ToStream() => new(ToArray());

    /// <summary>Packs each pixel after a reset code, so that all codes have the same width.</summary>
    /// <param name="pixels">One digit for each color index.</param>
    /// <param name="isComplete">Whether the data ends with a stop code.</param>
    /// <returns>The compressed data.</returns>
    private static byte[] Compress(string pixels, bool isComplete)
    {
        List<byte> packed = [];
        var position = 0;
        foreach (var pixel in pixels)
        {
            WriteCode(packed, ref position, ClearCode);
            WriteCode(packed, ref position, pixel - '0');
        }

        if (isComplete)
        {
            WriteCode(packed, ref position, StopCode);
        }

        return [.. packed];
    }

    /// <summary>Packs a code after the codes so far.</summary>
    /// <param name="packed">The packed bytes.</param>
    /// <param name="position">The number of bits so far.</param>
    /// <param name="code">The code.</param>
    private static void WriteCode(List<byte> packed, ref int position, int code)
    {
        for (var bit = 0; bit < CodeWidth; bit++)
        {
            if (position % BitsPerByte == 0)
            {
                packed.Add(0);
            }

            packed[^1] |= (byte)(((code >> bit) & 1) << (position % BitsPerByte));
            position++;
        }
    }

    /// <summary>Writes a number as two bytes, the low one first.</summary>
    /// <param name="value">The number.</param>
    private void WriteNumber(int value) => _ = Raw((byte)value, (byte)(value >> BitsPerByte));

    /// <summary>Writes the start of a frame.</summary>
    /// <param name="drawing">The frame.</param>
    /// <param name="flags">The flags.</param>
    private void WriteDescriptor(string drawing, byte flags)
    {
        var rows = drawing.Split('/');
        var frameRow = rows[^1];
        var left = frameRow.Length - frameRow.TrimStart('.').Length;
        var top = Array.FindIndex(rows, static row => row.Trim('.').Length > 0);
        _bytes.Add(0x2C);
        WriteNumber(left);
        WriteNumber(top);
        WriteNumber(frameRow.Length - left);
        WriteNumber(rows.Length - top);
        _bytes.Add(flags);
    }

    /// <summary>Writes the compressed pixels of a frame.</summary>
    /// <param name="drawing">The frame.</param>
    /// <param name="isComplete">Whether the data ends with a stop code.</param>
    private void WritePixels(string drawing, bool isComplete)
    {
        _bytes.Add(CodeSize);
        WriteBlocks(Compress(string.Concat(drawing.Split('/', '.', '-')), isComplete));
    }

    /// <summary>Writes data in blocks of up to 255 bytes, and an empty block at the end.</summary>
    /// <param name="data">The data.</param>
    private void WriteBlocks(ReadOnlySpan<byte> data)
    {
        while (!data.IsEmpty)
        {
            var length = Math.Min(data.Length, BlockLength);
            _bytes.Add((byte)length);
            _bytes.AddRange(data[..length]);
            data = data[length..];
        }

        _bytes.Add(0);
    }
}
