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

/// <summary>Stores the timing, transparency, and disposal settings from GIF extension label 0xF9.</summary>
internal sealed class GifGraphicControlExtension : GifExtension
{
    /// <summary>The GIF label for graphic control information.</summary>
    internal const int ExtensionLabel = 0xF9;

    /// <summary>The graphic control extension block size.</summary>
    private const int GraphicControlBlockSize = 4;

    /// <summary>The full graphic control extension byte count.</summary>
    private const int GraphicControlByteCount = GraphicControlBlockSize + 2;

    /// <summary>The packed fields offset.</summary>
    private const int PackedFieldsOffset = 1;

    /// <summary>The disposal method mask.</summary>
    private const int DisposalMethodMask = 0x1C;

    /// <summary>The disposal method shift.</summary>
    private const int DisposalMethodShift = 2;

    /// <summary>The user input flag mask.</summary>
    private const int UserInputFlagMask = 0x02;

    /// <summary>The transparency flag mask.</summary>
    private const int TransparencyFlagMask = 0x01;

    /// <summary>The delay offset.</summary>
    private const int DelayOffset = 2;

    /// <summary>The GIF delay unit in milliseconds.</summary>
    private const int DelayUnitMilliseconds = 10;

    /// <summary>The transparency index offset.</summary>
    private const int TransparencyIndexOffset = 4;

    /// <summary>Initializes a new instance of the <see cref="GifGraphicControlExtension"/> class.</summary>
    private GifGraphicControlExtension() { }

    /// <summary>Gets the declared number of control bytes. A valid block declares four.</summary>
    internal int BlockSize { get; private set; }

    /// <summary>Gets the rule for what remains on the canvas after this frame finishes.</summary>
    internal GifFrameDisposalMethod DisposalMethod { get; private set; }

    /// <summary>Gets a value indicating whether the GIF requests user input before playback advances.</summary>
    internal bool UserInput { get; private set; }

    /// <summary>Gets a value indicating whether the frame reserves a palette index for transparency.</summary>
    internal bool HasTransparency { get; private set; }

    /// <summary>Gets how many milliseconds to show the frame. Zero means the GIF does not specify a delay.</summary>
    internal int Delay { get; private set; }

    /// <summary>Gets the palette index left undrawn when the frame declares transparency.</summary>
    internal int TransparencyIndex { get; private set; }

    internal override GifBlockKind Kind => GifBlockKind.Control;

    /// <summary>Reads frame control information after its extension label.</summary>
    /// <param name="stream">The GIF stream positioned at the extension's size byte.</param>
    /// <returns>A task that supplies the parsed frame control settings.</returns>
    /// <exception cref="InvalidBlockSizeException">The extension does not declare four control bytes.</exception>
    internal static async Task<GifGraphicControlExtension> ReadAsync(Stream stream)
    {
        var ext = new GifGraphicControlExtension();
        await ext.ReadInternalAsync(stream).ConfigureAwait(false);
        return ext;
    }

    /// <summary>Validates the declared size and reads the flags, delay, and transparency index.</summary>
    /// <param name="stream">The source positioned just after the graphic control label.</param>
    /// <returns>A task that completes after the control settings are stored.</returns>
    /// <exception cref="InvalidBlockSizeException">The declared control block size is not four bytes.</exception>
    private async Task ReadInternalAsync(Stream stream)
    {
        // Note: at this point, the label (0xF9) has already been read
        var bytes = new byte[GraphicControlByteCount];
        await GifStreamOperations.ReadAllAsync(stream, bytes, 0, bytes.Length).ConfigureAwait(false);
        BlockSize = bytes[0]; // should always be 4
        if (BlockSize != GraphicControlBlockSize)
        {
            throw GifHelpers.InvalidBlockSizeException("Graphic Control Extension", GraphicControlBlockSize, BlockSize);
        }

        var packedFields = bytes[PackedFieldsOffset];
        DisposalMethod = (GifFrameDisposalMethod)((packedFields & DisposalMethodMask) >> DisposalMethodShift);
        UserInput = (packedFields & UserInputFlagMask) != 0;
        HasTransparency = (packedFields & TransparencyFlagMask) != 0;
        Delay = BitConverter.ToUInt16(bytes, DelayOffset) * DelayUnitMilliseconds;
        TransparencyIndex = bytes[TransparencyIndexOffset];
    }
}
