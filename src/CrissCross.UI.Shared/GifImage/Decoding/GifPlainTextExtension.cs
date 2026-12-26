// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Describes a GIF plain text grid and the text to draw in it.</summary>
internal sealed class GifPlainTextExtension : GifExtension
{
    /// <summary>The extension label that marks a GIF plain text block.</summary>
    internal const int ExtensionLabel = 0x01;

    /// <summary>The plain text extension block size.</summary>
    private const int PlainTextBlockSize = 12;

    /// <summary>The full plain text extension byte count.</summary>
    private const int PlainTextByteCount = PlainTextBlockSize + 1;

    /// <summary>The left offset.</summary>
    private const int LeftOffset = 1;

    /// <summary>The top offset.</summary>
    private const int TopOffset = 3;

    /// <summary>The width offset.</summary>
    private const int WidthOffset = 5;

    /// <summary>The height offset.</summary>
    private const int HeightOffset = 7;

    /// <summary>The cell width offset.</summary>
    private const int CellWidthOffset = 9;

    /// <summary>The cell height offset.</summary>
    private const int CellHeightOffset = 10;

    /// <summary>The foreground color index offset.</summary>
    private const int ForegroundColorIndexOffset = 11;

    /// <summary>The background color index offset.</summary>
    private const int BackgroundColorIndexOffset = 12;

    /// <summary>Initializes a new instance of the <see cref="GifPlainTextExtension"/> class.</summary>
    private GifPlainTextExtension() { }

    /// <summary>Gets the size of the fixed fields, which must be 12 bytes.</summary>
    internal int BlockSize { get; private set; }

    /// <summary>Gets the left edge of the text grid in pixels from the left edge of the canvas.</summary>
    internal int Left { get; private set; }

    /// <summary>Gets the top edge of the text grid in pixels from the top of the canvas.</summary>
    internal int Top { get; private set; }

    /// <summary>Gets the width of the text grid in pixels.</summary>
    internal int Width { get; private set; }

    /// <summary>Gets the height of the text grid in pixels.</summary>
    internal int Height { get; private set; }

    /// <summary>Gets the width of one character cell in pixels.</summary>
    internal int CellWidth { get; private set; }

    /// <summary>Gets the height of one character cell in pixels.</summary>
    internal int CellHeight { get; private set; }

    /// <summary>Gets the shared palette index of the text color.</summary>
    internal int ForegroundColorIndex { get; private set; }

    /// <summary>Gets the shared palette index of the text grid's background color.</summary>
    internal int BackgroundColorIndex { get; private set; }

    /// <summary>Gets the decoded text, or null before the extension is read.</summary>
    internal string? Text { get; private set; }

    /// <summary>Gets a read-only copy of the control extensions that apply to the text.</summary>
    internal IList<GifExtension>? Extensions { get; private set; }

    internal override GifBlockKind Kind => GifBlockKind.GraphicRendering;

    /// <summary>Reads the grid, text and control settings for a plain text extension.</summary>
    /// <param name="stream">The GIF stream positioned just after the plain text extension label.</param>
    /// <param name="controlExtensions">The control extensions collected for this rendering block.</param>
    /// <returns>A task that yields the decoded text extension.</returns>
    internal static new async Task<GifPlainTextExtension> ReadAsync(
        Stream stream,
        IEnumerable<GifExtension> controlExtensions)
    {
        var plainText = new GifPlainTextExtension();
        await plainText.ReadInternalAsync(stream, controlExtensions).ConfigureAwait(false);
        return plainText;
    }

    /// <summary>Validates the fixed fields, reads the text sub-blocks and copies the control settings.</summary>
    /// <param name="stream">The GIF stream positioned at the block size byte.</param>
    /// <param name="controlExtensions">The control extensions to copy into this rendering block.</param>
    /// <returns>A task that completes after reading the text and recording its settings.</returns>
    /// <exception cref="InvalidBlockSizeException">The extension's fixed fields do not occupy 12 bytes.</exception>
    private async Task ReadInternalAsync(Stream stream, IEnumerable<GifExtension> controlExtensions)
    {
        // Note: at this point, the label (0x01) has already been read
        var bytes = new byte[PlainTextByteCount];
        await GifStreamOperations.ReadAllAsync(stream, bytes, 0, bytes.Length).ConfigureAwait(false);

        BlockSize = bytes[0];
        if (BlockSize != PlainTextBlockSize)
        {
            throw GifHelpers.InvalidBlockSizeException("Plain Text Extension", PlainTextBlockSize, BlockSize);
        }

        Left = BitConverter.ToUInt16(bytes, LeftOffset);
        Top = BitConverter.ToUInt16(bytes, TopOffset);
        Width = BitConverter.ToUInt16(bytes, WidthOffset);
        Height = BitConverter.ToUInt16(bytes, HeightOffset);
        CellWidth = bytes[CellWidthOffset];
        CellHeight = bytes[CellHeightOffset];
        ForegroundColorIndex = bytes[ForegroundColorIndexOffset];
        BackgroundColorIndex = bytes[BackgroundColorIndexOffset];

        var dataBytes = await GifHelpers.ReadDataBlocksAsync(stream).ConfigureAwait(false);
        Text = GifHelpers.GetString(dataBytes);
        Extensions = new List<GifExtension>(controlExtensions).AsReadOnly();
    }
}
