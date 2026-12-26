// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <see cref="GifFrameRenderer"/> draws.</summary>
public sealed class GifFrameRendererTests
{
    /// <summary>The whole canvas of a sequence of three frames.</summary>
    private const string Whole = "0,0 3x1";

    /// <summary>An empty canvas with two rows of two pixels.</summary>
    private const string EmptySquare = "../..";

    /// <summary>The last frame of a sequence.</summary>
    private const int LastFrame = 2;

    /// <summary>The color that a frame leaves out.</summary>
    private const byte TransparentIndex = 3;

    /// <summary>The colors 4 and 3 of the shared palette, as a palette of their own.</summary>
    private static readonly byte[] SwappedColors = [40, 41, 42, 30, 31, 32];

    /// <summary>A GIF without a frame cannot be played.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructor_RejectsAGifWithoutFrames()
    {
        await using var stream = new GifBuilder(".").ToStream();
        var metadata = await GifDataStream.ReadAsync(stream);

        await Assert.That(() => new GifFrameRenderer(metadata, stream, false)).Throws<GifDecoderException>();
    }

    /// <summary>A pixel holds blue, green, red and full opacity.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_WritesOpaquePixels()
    {
        var renderer = await Open(new GifBuilder(".").Frame("0"));

        _ = renderer.Render(0);

        await Assert.That(Convert.ToHexString(renderer.Pixels)).IsEqualTo("0C0B0AFF");
        await Assert.That(renderer.Stride).IsEqualTo(GifFrameRenderer.BytesPerPixel);
    }

    /// <summary>A canvas is empty before the first frame.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Pixels_AreTransparentAtTheStart()
    {
        var renderer = await Open(new GifBuilder(EmptySquare).Frame("0"));

        await Assert.That(Show(renderer)).IsEqualTo(EmptySquare);
    }

    /// <summary>The disposal method of a frame decides what the next frame draws on.</summary>
    /// <param name="disposal">The disposal method of the second frame.</param>
    /// <param name="expected">The expected canvas with the third frame.</param>
    /// <param name="changed">The expected area that changed with the third frame.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(GifFrameDisposalMethod.None, "123", "2,0 1x1")]
    [Arguments(GifFrameDisposalMethod.DoNotDispose, "123", "2,0 1x1")]
    [Arguments(GifFrameDisposalMethod.RestoreBackground, "1.3", "1,0 2x1")]
    [Arguments(GifFrameDisposalMethod.RestorePrevious, "113", "1,0 2x1")]
    public async Task Render_RemovesTheFrameBefore(GifFrameDisposalMethod disposal, string expected, string changed)
    {
        var renderer = await Open(CreateSequence(disposal));

        var first = renderer.Render(0);
        var second = renderer.Render(1);
        var shown = Show(renderer);
        var third = renderer.Render(LastFrame);

        await Assert.That(Describe(first)).IsEqualTo(Whole);
        await Assert.That(Describe(second)).IsEqualTo("1,0 1x1");
        await Assert.That(shown).IsEqualTo("121");
        await Assert.That(Describe(third)).IsEqualTo(changed);
        await Assert.That(Show(renderer)).IsEqualTo(expected);
    }

    /// <summary>Any frame can be shown at once, and the result is the same as in playback.</summary>
    /// <param name="disposal">The disposal method of the second frame.</param>
    /// <param name="expected">The expected canvas with the third frame.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(GifFrameDisposalMethod.DoNotDispose, "123")]
    [Arguments(GifFrameDisposalMethod.RestoreBackground, "1.3")]
    [Arguments(GifFrameDisposalMethod.RestorePrevious, "113")]
    public async Task Render_JumpsToAnyFrame(GifFrameDisposalMethod disposal, string expected)
    {
        var renderer = await Open(CreateSequence(disposal));

        await Assert.That(Describe(renderer.Render(LastFrame))).IsEqualTo(Whole);
        await Assert.That(Show(renderer)).IsEqualTo(expected);
        await Assert.That(Describe(renderer.Render(0))).IsEqualTo(Whole);
        await Assert.That(Show(renderer)).IsEqualTo("111");
    }

    /// <summary>The shown frame and frames that do not exist change nothing.</summary>
    /// <param name="frame">The frame.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-1)]
    [Arguments(0)]
    [Arguments(3)]
    public async Task Render_IgnoresOtherFrames(int frame)
    {
        var renderer = await Open(CreateSequence(GifFrameDisposalMethod.None));
        _ = renderer.Render(0);

        await Assert.That(renderer.Render(frame).IsEmpty).IsTrue();
        await Assert.That(Show(renderer)).IsEqualTo("111");
    }

    /// <summary>A transparent pixel keeps the color under it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_KeepsColorsUnderTransparentPixels()
    {
        var renderer = await Open(
            new GifBuilder("...")
                .Frame("111")
                .Control(GifFrameDisposalMethod.None, transparentIndex: TransparentIndex)
                .Frame("232"));

        _ = renderer.Render(1);

        await Assert.That(Show(renderer)).IsEqualTo("212");
    }

    /// <summary>Rows stored in four passes go back to their places.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_OrdersInterlacedRows()
    {
        var renderer = await Open(new GifBuilder("../../../../..").Frame("00/11/22/33/31", isInterlaced: true));

        _ = renderer.Render(0);

        await Assert.That(Show(renderer)).IsEqualTo("00/33/22/31/11");
    }

    /// <summary>Only the part of a frame on the canvas is drawn.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="isInterlaced">Whether the rows are stored in passes.</param>
    /// <param name="expected">The expected canvas.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("01/23", false, "01/23")]
    [Arguments(".01/.23", false, ".0/.2")]
    [Arguments("../01/23", false, "../01")]
    [Arguments(".../.01/.23", true, "../.0")]
    [Arguments("..01/..23", false, EmptySquare)]
    [Arguments("../../../01/23", true, EmptySquare)]
    public async Task Render_CutsFramesAtTheEdge(string frame, bool isInterlaced, string expected)
    {
        var renderer = await Open(new GifBuilder(EmptySquare).Frame(frame, isInterlaced));

        _ = renderer.Render(0);

        await Assert.That(Show(renderer)).IsEqualTo(expected);
    }

    /// <summary>A frame uses its own palette, and an index outside of it draws nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_UsesThePaletteOfTheFrame()
    {
        var renderer = await Open(new GifBuilder("...").FrameWithColors("012", SwappedColors));

        _ = renderer.Render(0);

        await Assert.That(Show(renderer)).IsEqualTo("32.");
    }

    /// <summary>A frame without any palette draws nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_AcceptsAMissingPalette()
    {
        var renderer = await Open(new GifBuilder(".", hasColors: false).Frame("1"));

        _ = renderer.Render(0);

        await Assert.That(Show(renderer)).IsEqualTo(".");
    }

    /// <summary>The missing end of a damaged frame keeps the canvas, also after a frame with more data.</summary>
    /// <param name="isComplete">Whether the short data ends with a stop code.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Render_KeepsTheCanvasUnderMissingPixels(bool isComplete)
    {
        var renderer = await Open(
            new GifBuilder("..../....")
                .Frame("1111/1111")
                .Frame("2222/----", isComplete: isComplete));

        _ = renderer.Render(1);

        await Assert.That(Show(renderer)).IsEqualTo("2222/1111");
    }

    /// <summary>A damaged code size is an error of the file.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_RejectsAnInvalidCodeSize()
    {
        var renderer = await Open(new GifBuilder(".").Raw(0x2C, 0, 0, 0, 0, 1, 0, 1, 0, 0).Raw(0x0C, 1, 0, 0));

        await Assert.That(() => renderer.Render(0)).Throws<GifDecoderException>();
    }

    /// <summary>Cached frames do not need the file again.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CacheFrames_DecodesEveryFrame()
    {
        GifFrameRenderer renderer;
        await using (var stream = CreateSequence(GifFrameDisposalMethod.RestorePrevious).ToStream())
        {
            renderer = new(await GifDataStream.ReadAsync(stream), stream, true);
            renderer.CacheFrames();
        }

        _ = renderer.Render(LastFrame);

        await Assert.That(Show(renderer)).IsEqualTo("113");
    }

    /// <summary>Without a cache, nothing is decoded ahead.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CacheFrames_DoesNothingWithoutCache()
    {
        await using var stream = CreateSequence(GifFrameDisposalMethod.None).ToStream();
        var renderer = new GifFrameRenderer(await GifDataStream.ReadAsync(stream), stream, false);
        var position = stream.Position;

        renderer.CacheFrames();

        await Assert.That(stream.Position).IsEqualTo(position);
    }

    /// <summary>A file that ends early plays what is there.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Render_AcceptsAFileOfAnyLength()
    {
        var file = CreateSequence(GifFrameDisposalMethod.RestorePrevious).ToArray();
        var played = 0;
        for (var length = 0; length <= file.Length; length++)
        {
            await using var stream = new MemoryStream(file, 0, length);
            GifDataStream metadata;
            try
            {
                metadata = await GifDataStream.ReadAsync(stream);
            }
            catch (EndOfStreamException)
            {
                await Assert.That(played).IsLessThanOrEqualTo(1);
                continue;
            }

            var renderer = new GifFrameRenderer(metadata, stream, false);
            played = metadata.Frames!.Count;
            _ = renderer.Render(played - 1);
        }

        await Assert.That(played).IsEqualTo(LastFrame + 1);
    }

    /// <summary>The passes start at rows 0, 4, 2 and 1.</summary>
    /// <param name="height">The number of rows.</param>
    /// <param name="expected">The expected order.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, "")]
    [Arguments(1, "0")]
    [Arguments(3, "0,2,1")]
    [Arguments(10, "0,8,4,2,6,1,3,5,7,9")]
    public async Task GetInterlacedRows_FollowsThePasses(int height, string expected) =>
        await Assert.That(string.Join(',', GifFrameRenderer.GetInterlacedRows(height))).IsEqualTo(expected);

    /// <summary>A damaged size does not ask for more pixels than the data can hold.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="length">The number of compressed bytes.</param>
    /// <param name="expected">The expected number of pixels.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(10, 20, 5, 200)]
    [Arguments(65_535, 65_535, 2, 32_768)]
    [Arguments(10, 10, 0, 0)]
    [Arguments(0, 10, 5, 0)]
    [Arguments(65_535, 65_535, int.MaxValue, 0x7FFFFFC7)]
    public async Task GetPixelLimit_DependsOnTheData(int width, int height, int length, int expected) =>
        await Assert.That(GifFrameRenderer.GetPixelLimit(width, height, length)).IsEqualTo(expected);

    /// <summary>Writes three frames of one row: a full one, one pixel, and one more pixel.</summary>
    /// <param name="disposal">The disposal method of the second frame.</param>
    /// <returns>The file.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static GifBuilder CreateSequence(GifFrameDisposalMethod disposal) =>
        new GifBuilder("...")
            .Frame("111")
            .Control(disposal)
            .Frame(".2")
            .Frame("..3");

    /// <summary>Opens a file for drawing.</summary>
    /// <param name="file">The file.</param>
    /// <returns>The renderer.</returns>
    private static async Task<GifFrameRenderer> Open(GifBuilder file)
    {
        var stream = file.ToStream();
        return new(await GifDataStream.ReadAsync(stream), stream, false);
    }

    /// <summary>Shows an area as text.</summary>
    /// <param name="area">The area.</param>
    /// <returns>The position and the size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Describe(GifRect area) =>
        string.Create(CultureInfo.InvariantCulture, $"{area.X},{area.Y} {area.Width}x{area.Height}");

    /// <summary>Shows a canvas as text.</summary>
    /// <param name="renderer">The renderer.</param>
    /// <returns>The index of each pixel's color, or a dot for a transparent pixel, with a slash between rows.</returns>
    private static string Show(GifFrameRenderer renderer)
    {
        var rows = new string[renderer.Height];
        for (var row = 0; row < rows.Length; row++)
        {
            var pixels = renderer.Pixels.AsSpan(row * renderer.Stride, renderer.Stride);
            var text = new char[renderer.Width];
            for (var column = 0; column < text.Length; column++)
            {
                text[column] = ShowPixel(pixels.Slice(column * GifFrameRenderer.BytesPerPixel, GifFrameRenderer.BytesPerPixel));
            }

            rows[row] = new(text);
        }

        return string.Join('/', rows);
    }

    /// <summary>Shows a pixel as text.</summary>
    /// <param name="pixel">The bytes of the pixel.</param>
    /// <returns>The index of the color, a dot for a transparent pixel, or a question mark for a color outside the palette.</returns>
    private static char ShowPixel(ReadOnlySpan<byte> pixel) => Convert.ToHexString(pixel) switch
    {
        "00000000" => '.',
        "0C0B0AFF" => '0',
        "161514FF" => '1',
        "201F1EFF" => '2',
        "2A2928FF" => '3',
        _ => '?',
    };
}
