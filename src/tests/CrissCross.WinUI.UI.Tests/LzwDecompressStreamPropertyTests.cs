// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decompression;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decompression;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="LzwDecompressStream"/> for any data.</summary>
public sealed class LzwDecompressStreamPropertyTests
{
    /// <summary>The smallest code size of a GIF.</summary>
    private const int MinimumCodeSize = 2;

    /// <summary>The largest code size of a GIF.</summary>
    private const int MaximumCodeSize = 8;

    /// <summary>The most indexes or bytes.</summary>
    private const int MaximumLength = 2_000;

    /// <summary>The number of inputs to check.</summary>
    private const int Iterations = 1_000;

    /// <summary>Compressed data comes back unchanged.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Read_RestoresCompressedData()
    {
        var inputs = Gen.Int[MinimumCodeSize, MaximumCodeSize]
            .SelectMany(static size => Gen.Int[1, size].SelectMany(bits => Gen.Byte[0, (byte)((1 << bits) - 1)].Array[0, MaximumLength]
                .Select(data => (Data: data, Size: size))));
        var count = 0;

        inputs.Sample(
            input =>
            {
                count++;
                using var stream = new LzwDecompressStream(LzwEncoder.Encode(input.Data, input.Size), input.Size);
                var decoded = new byte[input.Data.Length + 1];
                var read = stream.ReadAtLeast(decoded, decoded.Length, throwOnEndOfStream: false);
                return read == input.Data.Length && decoded.AsSpan(0, read).SequenceEqual(input.Data);
            },
            iter: Iterations,
            threads: 1);

        await Assert.That(count).IsGreaterThan(0);
    }

    /// <summary>Damaged data ends the stream without an error, and gives only valid indexes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Read_AcceptsAnyBytes()
    {
        var inputs = Gen.Select(Gen.Byte.Array[0, MaximumLength], Gen.Int[MinimumCodeSize, MaximumCodeSize]);
        var count = 0;

        inputs.Sample(
            input =>
            {
                count++;
                var (data, size) = input;
                using var stream = new LzwDecompressStream(data, size);
                using var decoded = new MemoryStream();
                stream.CopyTo(decoded);
                return Array.TrueForAll(decoded.ToArray(), value => value >> size == 0);
            },
            iter: Iterations,
            threads: 1);

        await Assert.That(count).IsGreaterThan(0);
    }
}
