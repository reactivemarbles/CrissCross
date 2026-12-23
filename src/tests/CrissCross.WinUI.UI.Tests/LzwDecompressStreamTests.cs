// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using CrissCross.Reactive.WinUI.UI.Controls.Decompression;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;
using CrissCross.WinUI.UI.Controls.Decompression;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="LzwDecompressStream"/> restores color indexes.</summary>
public sealed class LzwDecompressStreamTests
{
    /// <summary>A published example: a picture of ten by ten pixels with a code size of two bits.</summary>
    private const string Example = "8C2D99872A1CDC33A00275EC95FAA8DE608C04914C01";

    /// <summary>The pixels of the example.</summary>
    private const string ExamplePixels =
        "1111122222" + "1111122222" + "1111122222"
        + "1110000222" + "1110000222"
        + "2220000111" + "2220000111"
        + "2222211111" + "2222211111" + "2222211111";

    /// <summary>The code size of the example.</summary>
    private const int CodeSize = 2;

    /// <summary>The number of indexes in a test that fills the code table.</summary>
    private const int LongLength = 60_000;

    /// <summary>The size of the output buffer in the tests of invalid ranges.</summary>
    private const int BufferLength = 4;

    /// <summary>The example is decoded, whatever the size of each read.</summary>
    /// <param name="readLength">The number of bytes in each read.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(3)]
    [Arguments(100)]
    [Arguments(1000)]
    public async Task Read_DecodesAnExample(int readLength)
    {
        await using var stream = new LzwDecompressStream(Convert.FromHexString(Example), CodeSize);

        await Assert.That(ReadDigits(stream, readLength)).IsEqualTo(ExamplePixels);
        await Assert.That(ReadDigits(stream, readLength)).IsEmpty();
    }

    /// <summary>Long data fills the code table, and is still decoded.</summary>
    /// <param name="codeSize">The number of bits in an index.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(2)]
    [Arguments(5)]
    [Arguments(8)]
    public async Task Read_AcceptsAFullTable(int codeSize)
    {
        var data = CreateData(LongLength, codeSize);
        await using var stream = new LzwDecompressStream(LzwEncoder.Encode(data, codeSize), codeSize);
        var decoded = new byte[data.Length + 1];

        var count = stream.ReadAtLeast(decoded, decoded.Length, throwOnEndOfStream: false);

        await Assert.That(count).IsEqualTo(data.Length);
        await Assert.That(decoded.AsSpan(0, count).SequenceEqual(data)).IsTrue();
    }

    /// <summary>Damaged or missing data ends the stream after the valid indexes.</summary>
    /// <param name="data">The compressed data.</param>
    /// <param name="expected">The expected indexes.</param>
    /// <returns>The completion of the test.</returns>
    /// <remarks>Codes have three bits: 4 is a reset, 5 is the stop code, and 6 is the first free code.</remarks>
    [Test]
    [Arguments("", "")]
    [Arguments("2C", "")]
    [Arguments("34", "")]
    [Arguments("3C", "")]
    [Arguments("CC01", "1")]
    [Arguments("4C0A", "11")]
    [Arguments("8C0B", "111")]
    public async Task Read_StopsAtDamage(string data, string expected)
    {
        await using var stream = new LzwDecompressStream(Convert.FromHexString(data), CodeSize);

        await Assert.That(ReadDigits(stream, BufferLength)).IsEqualTo(expected);
    }

    /// <summary>Only the start of a longer array belongs to the frame.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Read_StopsAtTheLength()
    {
        var example = Convert.FromHexString(Example);
        var longer = new byte[example.Length + BufferLength];
        example.CopyTo(longer, 0);
        await using var whole = new LzwDecompressStream(example.AsSpan(0, BufferLength).ToArray(), CodeSize);
        await using var part = new LzwDecompressStream(longer, BufferLength, CodeSize);

        await Assert.That(ReadDigits(part, 1)).IsEqualTo(ReadDigits(whole, 1));
    }

    /// <summary>GIF supports only some code sizes.</summary>
    /// <param name="codeSize">The code size.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-1)]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(9)]
    [Arguments(12)]
    [Arguments(255)]
    public async Task Constructor_RejectsOtherCodeSizes(int codeSize) =>
        await Assert.That(() => new LzwDecompressStream([], codeSize)).Throws<GifDecoderException>();

    /// <summary>The range must lie in the output buffer.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Read_ChecksTheRange()
    {
        await using var stream = new LzwDecompressStream([], CodeSize);
        var buffer = new byte[BufferLength];

        await Assert.That(() => stream.Read(null!, 0, 0)).Throws<ArgumentNullException>();
        await Assert.That(() => stream.Read(buffer, -1, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => stream.Read(buffer, 0, -1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => stream.Read(buffer, 1, BufferLength)).Throws<ArgumentException>();
    }

    /// <summary>The stream only reads forward.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Stream_OnlyReadsForward()
    {
        await using var stream = new LzwDecompressStream([], CodeSize);
        await stream.FlushAsync();

        await Assert.That((stream.CanRead, stream.CanSeek, stream.CanWrite)).IsEqualTo((true, false, false));
        await Assert.That(() => stream.Length).Throws<NotSupportedException>();
        await Assert.That(() => stream.Position).Throws<NotSupportedException>();
        await Assert.That(() => stream.Position = 0).Throws<NotSupportedException>();
        await Assert.That(() => stream.Seek(0, SeekOrigin.Begin)).Throws<NotSupportedException>();
        await Assert.That(() => stream.SetLength(0)).Throws<NotSupportedException>();
        await Assert.That(() => stream.Write([], 0, 0)).Throws<NotSupportedException>();
    }

    /// <summary>Creates data with few repetitions.</summary>
    /// <param name="length">The number of indexes.</param>
    /// <param name="codeSize">The number of bits in an index.</param>
    /// <returns>The indexes.</returns>
    private static byte[] CreateData(int length, int codeSize)
    {
        const uint factor = 2_654_435_761;
        const int shift = 32;
        var data = new byte[length];
        for (var index = 0; index < length; index++)
        {
            var mixed = unchecked((uint)index * factor) ^ ((uint)index >> codeSize);
            data[index] = (byte)(unchecked(mixed * factor) >> (shift - codeSize));
        }

        return data;
    }

    /// <summary>Reads a stream to its end.</summary>
    /// <param name="stream">The stream.</param>
    /// <param name="readLength">The number of bytes in each read.</param>
    /// <returns>One digit for each index.</returns>
    private static string ReadDigits(LzwDecompressStream stream, int readLength)
    {
        var text = new System.Text.StringBuilder();
        var buffer = new byte[readLength];
        for (var read = stream.Read(buffer, 0, readLength); read > 0; read = stream.Read(buffer, 0, readLength))
        {
            for (var index = 0; index < read; index++)
            {
                _ = text.Append(buffer[index]);
            }
        }

        return text.ToString();
    }
}
