// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decompression;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
namespace CrissCross.WPF.UI.Controls.Decompression;
#endif

/// <summary>Reads packed GIF codes from the least significant bit first.</summary>
/// <param name="buffer">The bytes containing the packed codes.</param>
/// <param name="length">The number of bytes that hold codes. The array can be longer.</param>
internal sealed class BitReader(byte[] buffer, int length)
{
    /// <summary>The number of bits in the local read window.</summary>
    private const int ReadWindowBitCount = 32;

    /// <summary>The number of bytes in the local read window.</summary>
    private const int ReadWindowByteCount = 4;

    /// <summary>The byte shift for bit-to-byte conversion.</summary>
    private const int ByteShift = 3;

    /// <summary>The byte-aligned bit position mask.</summary>
    private const int ByteAlignedBitPositionMask = 0x07;

    /// <summary>The result of a read after the last byte.</summary>
    private const int EndOfData = -1;

    /// <summary>The offset of the first byte in the current read window, or -1 before the first read.</summary>
    private int _bytePosition = -1;

    /// <summary>The number of bits consumed from the current read window.</summary>
    private int _bitPosition;

    /// <summary>The unread bits of the current window, shifted down to start at bit zero.</summary>
    private int _currentValue = -1;

    /// <summary>Reads the next packed code and advances by its bit width.</summary>
    /// <param name="bitCount">The code width in bits. GIF codes are at most 12 bits wide.</param>
    /// <returns>The bits as a nonnegative integer, or -1 after the last byte. Bits that a last code lacks are zero.</returns>
    internal int ReadBits(int bitCount)
    {
        if (GifDecoderCompatibility.ValidateData && ((long)Math.Max(_bytePosition, 0) << ByteShift) + _bitPosition >= (long)length << ByteShift)
        {
            return EndOfData;
        }

        // The following code assumes it's running on a little-endian architecture.
        // It's probably safe to assume it will always be the case, because:
        // - Windows only supports little-endian architectures: x86/x64 and ARM (which supports
        //   both endiannesses, but Windows on ARM is always in little-endian mode)
        // - No platforms other than Windows support XAML applications
        // If the situation changes, this code will have to be updated.
        if (_bytePosition == -1)
        {
            _bytePosition = 0;
            _bitPosition = 0;
            _currentValue = ReadInt32();
        }
        else if (bitCount > ReadWindowBitCount - _bitPosition)
        {
            _bytePosition += _bitPosition >> ByteShift;
            _bitPosition &= ByteAlignedBitPositionMask;
            _currentValue = ReadInt32() >> _bitPosition;
        }

        var value = _currentValue & ((1 << bitCount) - 1);
        _currentValue >>= bitCount;
        _bitPosition += bitCount;
        return value;
    }

    /// <summary>Loads up to four bytes at the current byte offset, least significant byte first.</summary>
    /// <returns>The packed window, with missing bytes left as zero.</returns>
    private int ReadInt32()
    {
        var value = 0;
        for (var i = 0; i < ReadWindowByteCount; i++)
        {
            if (_bytePosition + i >= length)
            {
                break;
            }

            value |= buffer[_bytePosition + i] << (i << ByteShift);
        }

        return value;
    }
}
