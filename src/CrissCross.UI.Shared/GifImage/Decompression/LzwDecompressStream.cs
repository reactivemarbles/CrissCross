// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using Buffer = System.Buffer;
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

/// <summary>Reads GIF palette indices from data compressed with Lempel-Ziv-Welch (LZW) coding.</summary>
/// <remarks>The stream does not seek or accept writes.</remarks>
[System.Diagnostics.DebuggerDisplay("LzwDecompressStream: {CanRead}")]
public sealed class LzwDecompressStream : Stream
{
    /// <summary>Reads packed codes from the compressed data.</summary>
    private readonly BitReader _reader;

    /// <summary>Maps each code to its decoded byte sequence or a control marker.</summary>
    private readonly CodeTable _codeTable;

    /// <summary>The preceding data code, or -1 before the first data code or after a table reset.</summary>
    private int _prevCode = -1;

    /// <summary>Decoded bytes that did not fit in the caller's last read request.</summary>
    private byte[]? _remainingBytes;

    /// <summary>Records whether decoding reached the GIF stop code.</summary>
    private int _endOfStream;

    /// <summary>Initializes a new instance of the <see cref="LzwDecompressStream"/> class.</summary>
    /// <param name="compressedBuffer">The frame's compressed bytes with the GIF sub-block lengths removed.</param>
    /// <param name="minimumCodeLength">The initial code size from the GIF frame, in bits. The first codes use one additional bit.</param>
    public LzwDecompressStream(byte[] compressedBuffer, int minimumCodeLength)
        : this(compressedBuffer, compressedBuffer.Length, minimumCodeLength) { }

    /// <summary>Initializes a new instance of the <see cref="LzwDecompressStream"/> class.</summary>
    /// <param name="compressedBuffer">An array that starts with the frame's compressed bytes.</param>
    /// <param name="length">The number of compressed bytes. The rest of the array is not part of the frame.</param>
    /// <param name="minimumCodeLength">The initial code size from the GIF frame, in bits.</param>
    internal LzwDecompressStream(byte[] compressedBuffer, int length, int minimumCodeLength)
    {
        _reader = new(compressedBuffer, length);
        _codeTable = new(minimumCodeLength);
    }

    /// <inheritdoc />
    public override bool CanRead => true;

    /// <inheritdoc />
    public override bool CanSeek => false;

    /// <inheritdoc />
    public override bool CanWrite => !GifDecoderCompatibility.ValidateData;

    /// <inheritdoc />
    public override long Length => throw new NotSupportedException();

    /// <inheritdoc />
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    /// <inheritdoc />
    public override void Flush() { }

    /// <inheritdoc />
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    /// <inheritdoc />
    public override void SetLength(long value) => throw new NotSupportedException();

    /// <summary>Decodes GIF palette indices into a buffer.</summary>
    /// <param name="buffer">The array that receives the decoded indices.</param>
    /// <param name="offset">The zero-based index at which to start writing.</param>
    /// <param name="count">The maximum number of bytes to write.</param>
    /// <returns>The number of bytes written. The result is zero after the stop code or the end of the data.</returns>
    public override int Read(byte[] buffer, int offset, int count)
    {
        ValidateReadArgs(buffer, offset, count);

        if (Volatile.Read(ref _endOfStream) != 0)
        {
            return 0;
        }

        var read = 0;

        FlushRemainingBytes(buffer, offset, count, ref read);

        while (read < count)
        {
            var code = _reader.ReadBits(_codeTable.CodeLength);

            if (ProcessCode(code, buffer, offset, count, ref read))
            {
                continue;
            }

            Volatile.Write(ref _endOfStream, 1);
            break;
        }

        return read;
    }

    /// <summary>Rejects writes to the decompression stream.</summary>
    /// <param name="buffer">The input array. This method does not read it.</param>
    /// <param name="offset">The start index. This method does not use it.</param>
    /// <param name="count">The number of bytes to write. This method does not use it.</param>
    /// <exception cref="NotSupportedException">The decompression stream does not accept writes.</exception>
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    /// <summary>Fills as much of the requested buffer range as possible from a decoded sequence.</summary>
    /// <param name="sequence">The decoded bytes to copy. Must not be null.</param>
    /// <param name="buffer">The array that receives the decoded bytes.</param>
    /// <param name="offset">The zero-based start of the requested range in the array.</param>
    /// <param name="count">The maximum number of bytes the range can receive.</param>
    /// <param name="read">The count written so far. The method adds the copied byte count to it.</param>
    /// <returns>A copy of the bytes that did not fit, or null if all bytes fit.</returns>
    private static byte[]? CopySequenceToBuffer(byte[]? sequence, byte[] buffer, int offset, int count, ref int read)
    {
        var bytesToRead = Math.Min(sequence!.Length, count - read);
        Buffer.BlockCopy(sequence, 0, buffer, offset + read, bytesToRead);
        read += bytesToRead;
        byte[]? remainingBytes = null;
        if (bytesToRead < sequence.Length)
        {
            var remainingBytesCount = sequence.Length - bytesToRead;
            remainingBytes = new byte[remainingBytesCount];
            Buffer.BlockCopy(sequence, bytesToRead, remainingBytes, 0, remainingBytesCount);
        }

        return remainingBytes;
    }

    /// <summary>Checks that the requested output range fits in the buffer.</summary>
    /// <param name="buffer">The destination array.</param>
    /// <param name="offset">The zero-based start of the output range.</param>
    /// <param name="count">The maximum number of bytes to write.</param>
    /// <exception cref="ArgumentNullException">The destination array is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The offset or count is negative.</exception>
    /// <exception cref="ArgumentException">The requested range extends past the end of the array.</exception>
    private static void ValidateReadArgs(byte[] buffer, int offset, int count)
    {
        if (!GifDecoderCompatibility.ValidateData)
        {
            return;
        }

        ArgumentExceptionHelper.ThrowIfNull(buffer);

        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(offset);

        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(count);

        if (offset + count <= buffer.Length)
        {
            return;
        }

        throw new ArgumentException("The buffer is too small to receive the requested data");
    }

    /// <summary>Resets the code table and forgets the previous code after a clear marker.</summary>
    private void InitCodeTable()
    {
        _codeTable.Reset();
        _prevCode = -1;
    }

    /// <summary>Copies pending decoded bytes before reading another code.</summary>
    /// <param name="buffer">The array that receives the decoded bytes.</param>
    /// <param name="offset">The zero-based start of the requested range in the array.</param>
    /// <param name="count">The maximum number of bytes the range can receive.</param>
    /// <param name="read">The count written so far. The method adds the copied byte count to it.</param>
    private void FlushRemainingBytes(byte[] buffer, int offset, int count, ref int read)
    {
        // If we read too many bytes last time, copy them first.
        if (_remainingBytes is null)
        {
            return;
        }

        _remainingBytes = CopySequenceToBuffer(_remainingBytes, buffer, offset, count, ref read);
    }

    /// <summary>Handles a control code or decodes a data code and updates the table.</summary>
    /// <param name="code">The next packed code read from the frame.</param>
    /// <param name="buffer">The array that receives decoded bytes.</param>
    /// <param name="offset">The zero-based start of the requested range in the array.</param>
    /// <param name="count">The maximum number of bytes the range can receive.</param>
    /// <param name="read">The count written so far. The method adds the copied byte count to it.</param>
    /// <returns>True for a data or clear code. False for the stop code, damaged data and missing data.</returns>
    private bool ProcessCode(int code, byte[] buffer, int offset, int count, ref int read)
    {
        if (GifDecoderCompatibility.ValidateData && code < 0)
        {
            return false;
        }

        if (code < _codeTable.Count)
        {
            var sequence = _codeTable[code];
            if (sequence.IsStopCode)
            {
                return false;
            }

            if (sequence.IsClearCode)
            {
                InitCodeTable();
                return true;
            }

            _remainingBytes = CopySequenceToBuffer(sequence.Bytes, buffer, offset, count, ref read);
            if (_prevCode >= 0)
            {
                var prev = _codeTable[_prevCode];
                var newSequence = prev.Append(sequence.Bytes![0]);
                _codeTable.Add(newSequence);
            }
        }
        else if (GifDecoderCompatibility.ValidateData && (_prevCode < 0 || code > _codeTable.Count))
        {
            // The data is damaged: only the next free code can be new, and only after another sequence.
            return false;
        }
        else
        {
            var prev = _codeTable[_prevCode];
            var newSequence = prev.Append(prev.Bytes![0]);
            _codeTable.Add(newSequence);
            _remainingBytes = CopySequenceToBuffer(newSequence.Bytes, buffer, offset, count, ref read);
        }

        _prevCode = code;
        return true;
    }

    /// <summary>Stores the bytes for a data code or identifies a GIF control code.</summary>
    internal readonly struct Sequence : IEquatable<Sequence>
    {
        /// <summary>Initializes a new instance of the <see cref="Sequence"/> struct.</summary>
        /// <param name="bytes">The decoded bytes. The sequence keeps the supplied array without copying it.</param>
        internal Sequence(byte[] bytes)
            : this() => Bytes = bytes;

        /// <summary>Initializes a new instance of the <see cref="Sequence"/> struct.</summary>
        /// <param name="isClearCode">True to mark a code that resets the table; otherwise, false.</param>
        /// <param name="isStopCode">True to mark the end of the compressed data; otherwise, false.</param>
        private Sequence(bool isClearCode, bool isStopCode)
            : this()
        {
            IsClearCode = isClearCode;
            IsStopCode = isStopCode;
        }

        /// <summary>Gets the entry that resets the decoder's code table.</summary>
        internal static Sequence ClearCode { get; } = new(true, false);

        /// <summary>Gets the entry that marks the end of compressed data.</summary>
        internal static Sequence StopCode { get; } = new(false, true);

        /// <summary>Gets the decoded bytes, or null for a clear or stop marker.</summary>
        internal byte[]? Bytes { get; }

        /// <summary>Gets a value indicating whether the entry resets the code table.</summary>
        internal bool IsClearCode { get; }

        /// <summary>Gets a value indicating whether the entry stops decoding.</summary>
        internal bool IsStopCode { get; }

        /// <inheritdoc />
        public bool Equals(Sequence other) =>
            IsClearCode == other.IsClearCode
            && IsStopCode == other.IsStopCode
            && ReferenceEquals(Bytes, other.Bytes);

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is Sequence other && Equals(other);

        /// <inheritdoc />
#if NET6_0_OR_GREATER
        public override int GetHashCode() => HashCode.Combine(Bytes, IsClearCode, IsStopCode);
#else
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = Bytes?.GetHashCode() ?? 0;
                hashCode = (hashCode * 397) ^ IsClearCode.GetHashCode();
                return (hashCode * 397) ^ IsStopCode.GetHashCode();
            }
        }
#endif

        /// <summary>Extends a data sequence without changing its current byte array.</summary>
        /// <param name="b">The byte to place after the existing bytes.</param>
        /// <returns>A new sequence containing the copied bytes and the appended byte.</returns>
        internal Sequence Append(byte b)
        {
            var bytes = new byte[Bytes!.Length + 1];
            Bytes.CopyTo(bytes, 0);
            bytes[Bytes.Length] = b;
            return new(bytes);
        }
    }

    /// <summary>Tracks decoded sequences and the number of bits needed to read the next code.</summary>
    internal sealed class CodeTable
    {
        /// <summary>The smallest code size that GIF allows. Pictures with two colors also use it.</summary>
        private const int MinimumIndexLength = 2;

        /// <summary>The largest code size that GIF allows, because a palette index is one byte.</summary>
        private const int MaximumIndexLength = 8;

        /// <summary>The largest GIF code width in bits.</summary>
        private const int MaxCodeLength = 12;

        /// <summary>The number of reserved clear and stop codes in the GIF LZW table.</summary>
        private const int ReservedCodeCount = 2;

        /// <summary>The frame's starting code size, before adding a bit for the control codes.</summary>
        private readonly int _minimumCodeLength;

        /// <summary>The decoded byte sequences and control markers in code order.</summary>
        private readonly Sequence[] _table;

        /// <summary>The next free entry in the table.</summary>
        private int _count;

        /// <summary>The width in bits of the next code.</summary>
        private int _codeLength;

        /// <summary>Initializes a new instance of the <see cref="CodeTable"/> class.</summary>
        /// <param name="minimumCodeLength">The code size from the GIF frame, in bits.</param>
        /// <exception cref="GifDecoderException">The code size is outside the range that GIF supports.</exception>
        internal CodeTable(int minimumCodeLength)
        {
            if (GifDecoderCompatibility.ValidateData && minimumCodeLength is < MinimumIndexLength or > MaximumIndexLength)
            {
                throw new GifDecoderException($"Invalid LZW code size: {minimumCodeLength}");
            }

            _minimumCodeLength = minimumCodeLength;
            _codeLength = _minimumCodeLength + 1;
            var initialEntries = 1 << minimumCodeLength;
            _table = new Sequence[1 << MaxCodeLength];
            for (var i = 0; i < initialEntries; i++)
            {
                _table[_count] = new([(byte)i]);
                _count++;
            }

            Add(Sequence.ClearCode);
            Add(Sequence.StopCode);
        }

        /// <summary>Gets the number of entries in use, including the clear and stop codes.</summary>
        internal int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _count;
        }

        /// <summary>Gets the current code width in bits.</summary>
        internal int CodeLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _codeLength;
        }

        internal Sequence this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _table[index];
        }

        /// <summary>Returns the active table to its single-byte entries and control codes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Reset()
        {
            _count = (1 << _minimumCodeLength) + ReservedCodeCount;
            _codeLength = _minimumCodeLength + 1;
        }

        /// <summary>Adds an entry if there is room and increases the code width when needed.</summary>
        /// <param name="sequence">The decoded byte sequence or control marker for the next free code.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Add(Sequence sequence)
        {
            // Code table is full, stop adding new codes
            if (_count >= _table.Length)
            {
                return;
            }

            _table[_count] = sequence;
            _count++;
            if ((_count & (_count - 1)) != 0 || _codeLength >= MaxCodeLength)
            {
                return;
            }

            _codeLength++;
        }
    }
}
