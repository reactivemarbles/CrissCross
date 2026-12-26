// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <see cref="GifDataStream"/> reads from a file.</summary>
public sealed class GifDataStreamTests
{
    /// <summary>An empty canvas.</summary>
    private const string Canvas = ".../...";

    /// <summary>The width of the canvas.</summary>
    private const int CanvasWidth = 3;

    /// <summary>The height of the canvas.</summary>
    private const int CanvasHeight = 2;

    /// <summary>The name of the application that defined repeat counts.</summary>
    private const string Netscape = "NETSCAPE2.0";

    /// <summary>A delay in hundredths of a second that needs two bytes.</summary>
    private const int Delay = 300;

    /// <summary>The number of milliseconds in a hundredth of a second.</summary>
    private const int DelayUnit = 10;

    /// <summary>The index of the transparent color.</summary>
    private const byte TransparentIndex = 2;

    /// <summary>A comment that does not fit in one data block.</summary>
    private const int LongComment = 600;

    /// <summary>A palette of two colors.</summary>
    private static readonly byte[] OwnColors = [1, 2, 3, 4, 5, 6];

    /// <summary>The header names the version, the canvas and the shared colors.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_ReadsTheHeader()
    {
        var file = await Read(new GifBuilder(Canvas));

        await Assert.That(file.Header!.Version).IsEqualTo("89a");
        await Assert.That(file.Header.LogicalScreenDescriptor!.Width).IsEqualTo(CanvasWidth);
        await Assert.That(file.Header.LogicalScreenDescriptor.Height).IsEqualTo(CanvasHeight);
        await Assert.That(string.Join(' ', file.GlobalColorTable!)).IsEqualTo("#0a0b0c #141516 #1e1f20 #28292a");
        await Assert.That(file.Frames!.Count).IsEqualTo(0);
    }

    /// <summary>A file can do without shared colors.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_AcceptsAMissingPalette() =>
        await Assert.That((await Read(new GifBuilder(".", hasColors: false))).GlobalColorTable).IsNull();

    /// <summary>A frame has its place, its flags and the last settings before it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_ReadsTheFrame()
    {
        var file = await Read(
            new GifBuilder(Canvas)
                .Control(GifFrameDisposalMethod.None)
                .Control(GifFrameDisposalMethod.RestorePrevious, Delay, TransparentIndex)
                .Frame(".../.12", isInterlaced: true)
                .Frame("1"));

        var frame = file.Frames![0];
        var place = frame.Descriptor!;
        var control = frame.GraphicControl!;
        await Assert.That(new GifRect(place.Left, place.Top, place.Width, place.Height).ToString())
            .IsEqualTo("GifRect { X = 1, Y = 1, Width = 2, Height = 1 }");
        await Assert.That(place.Interlace).IsTrue();
        await Assert.That(frame.LocalColorTable).IsNull();
        await Assert.That(control.DisposalMethod).IsEqualTo(GifFrameDisposalMethod.RestorePrevious);
        await Assert.That(control.Delay).IsEqualTo(Delay * DelayUnit);
        await Assert.That(control.HasTransparency).IsTrue();
        await Assert.That(control.TransparencyIndex).IsEqualTo(TransparentIndex);
        await Assert.That(file.Frames[1].GraphicControl).IsNull();
    }

    /// <summary>A frame can bring its own colors.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_ReadsThePaletteOfTheFrame()
    {
        var file = await Read(new GifBuilder(".").FrameWithColors("1", OwnColors));

        await Assert.That(string.Join(' ', file.Frames![0].LocalColorTable!)).IsEqualTo("#010203 #040506");
    }

    /// <summary>The repeat count comes from the Netscape block. A file without one plays once.</summary>
    /// <param name="application">The application.</param>
    /// <param name="data">The data of the application.</param>
    /// <param name="expected">The expected count.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Netscape, new byte[] { 1, 0, 0 }, 0)]
    [Arguments(Netscape, new byte[] { 1, 3, 0 }, 3)]
    [Arguments(Netscape, new byte[] { 1, 44, 1 }, 300)]
    [Arguments(Netscape, new byte[] { 1, 5 }, 1)]
    [Arguments("NETSCAPE3.0", new byte[] { 1, 5, 0 }, 1)]
    [Arguments("OTHERAPP2.0", new byte[] { 1, 5, 0 }, 1)]
    public async Task ReadAsync_ReadsTheRepeatCount(string application, byte[] data, int expected)
    {
        var file = await Read(new GifBuilder(".").Comment("first").Application(application, data));

        await Assert.That((int)file.RepeatCount).IsEqualTo(expected);
    }

    /// <summary>A file without an application block plays once.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_PlaysOnceByDefault() =>
        await Assert.That((int)(await Read(new GifBuilder("."))).RepeatCount).IsEqualTo(1);

    /// <summary>A long comment is joined from its data blocks.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_JoinsDataBlocks()
    {
        var text = new string('a', LongComment);

        var file = await Read(new GifBuilder(".").Comment(text));

        await Assert.That(file.Extensions!.Count).IsEqualTo(1);
        await Assert.That(((GifCommentExtension)file.Extensions[0]).Text).IsEqualTo(text);
    }

    /// <summary>A plain text block takes the settings before it, so they do not apply to the next frame.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_GivesControlsToPlainText()
    {
        var file = await Read(
            new GifBuilder(".")
                .Control(GifFrameDisposalMethod.RestoreBackground)
                .Raw(0x21, 0x01, 0x0C, 0, 0, 0, 0, 1, 0, 1, 0)
                .Raw(1, 1, 0, 1, 1, 0x41, 0)
                .Frame("1"));

        await Assert.That(file.Frames!.Count).IsEqualTo(1);
        await Assert.That(file.Frames[0].GraphicControl).IsNull();
    }

    /// <summary>Unknown data and a missing end stop the file after its last frame.</summary>
    /// <param name="end">The bytes after the frame.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new byte[] { 0x99 })]
    [Arguments(new byte[] { 0x21, 0x99 })]
    [Arguments(new byte[] { 0x2C, 0, 0 })]
    public async Task ReadAsync_KeepsTheFramesBeforeDamage(byte[] end)
    {
        var file = await Read(new GifBuilder(".").Frame("1").Raw(end));

        await Assert.That(file.Frames!.Count).IsEqualTo(1);
    }

    /// <summary>A file that ends before its first frame has nothing to play.</summary>
    /// <param name="text">The start of the file.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("GI")]
    [Arguments("GIF89a")]
    [Arguments("GIF89a\u0001\0\u0001\0\0\0\0")]
    [Arguments("GIF89a\u0001\0\u0001\0\0\0\0!")]
    [Arguments("GIF89a\u0001\0\u0001\0\0\0\0,\0")]
    public async Task ReadAsync_RejectsAFileWithoutFrames(string text) =>
        await Assert.That(async () => await Read(text)).Throws<EndOfStreamException>();

    /// <summary>Other files and unknown versions are not read.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_RejectsOtherFiles()
    {
        await Assert.That(static async () => await Read("PNG89a")).Throws<InvalidSignatureException>();
        await Assert.That(static async () => await Read("GIF90a")).Throws<UnsupportedGifVersionException>();
    }

    /// <summary>Unknown data before the first frame is an error.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadAsync_RejectsUnknownDataAtTheStart()
    {
        await Assert.That(static async () => await Read(new GifBuilder(".").Raw(0x99))).Throws<UnknownBlockTypeException>();
        await Assert.That(static async () => await Read(new GifBuilder(".").Raw(0x21, 0x99))).Throws<UnknownExtensionTypeException>();
    }

    /// <summary>A block with a fixed size must declare that size.</summary>
    /// <param name="label">The label of the block.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments((byte)0xF9)]
    [Arguments((byte)0xFF)]
    [Arguments((byte)0x01)]
    public async Task ReadAsync_RejectsAWrongBlockSize(byte label)
    {
        var file = new GifBuilder(".").Raw(0x21, label).Comment("padding for the block");

        await Assert.That(async () => await Read(file)).Throws<InvalidBlockSizeException>();
    }

    /// <summary>Reads a file.</summary>
    /// <param name="file">The file.</param>
    /// <returns>The description of the file.</returns>
    private static async Task<GifDataStream> Read(GifBuilder file)
    {
        await using var stream = file.ToStream();
        return await GifDataStream.ReadAsync(stream);
    }

    /// <summary>Reads a file from text.</summary>
    /// <param name="text">One character for each byte.</param>
    /// <returns>The description of the file.</returns>
    private static async Task<GifDataStream> Read(string text)
    {
        await using var stream = new MemoryStream(System.Text.Encoding.ASCII.GetBytes(text));
        return await GifDataStream.ReadAsync(stream);
    }
}
