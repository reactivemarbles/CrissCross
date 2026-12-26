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

/// <summary>Describes the GIF canvas and its shared palette.</summary>
internal sealed class GifLogicalScreenDescriptor : IGifRect
{
    /// <summary>The logical screen descriptor byte count.</summary>
    private const int DescriptorByteCount = 7;

    /// <summary>The height offset.</summary>
    private const int HeightOffset = 2;

    /// <summary>The packed fields offset.</summary>
    private const int PackedFieldsOffset = 4;

    /// <summary>The background color index offset.</summary>
    private const int BackgroundColorIndexOffset = 5;

    /// <summary>The pixel aspect ratio offset.</summary>
    private const int PixelAspectRatioOffset = 6;

    /// <summary>The global color table flag mask.</summary>
    private const int GlobalColorTableFlagMask = 0x80;

    /// <summary>The color resolution mask.</summary>
    private const int ColorResolutionMask = 0x70;

    /// <summary>The color resolution shift.</summary>
    private const int ColorResolutionShift = 4;

    /// <summary>The global color table sorted flag mask.</summary>
    private const int GlobalColorTableSortedFlagMask = 0x08;

    /// <summary>The global color table size mask.</summary>
    private const int GlobalColorTableSizeMask = 0x07;

    /// <summary>The color table size exponent offset.</summary>
    private const int ColorTableSizeExponentOffset = 1;

    /// <summary>The GIF pixel aspect ratio offset.</summary>
    private const int PixelAspectRatioValueOffset = 15;

    /// <summary>The GIF pixel aspect ratio divisor.</summary>
    private const double PixelAspectRatioDivisor = 64.0;

    /// <summary>Gets the canvas width in pixels.</summary>
    internal int Width { get; private set; }

    /// <summary>Gets the canvas height in pixels.</summary>
    internal int Height { get; private set; }

    /// <summary>Gets a value indicating whether a shared palette follows this descriptor.</summary>
    internal bool HasGlobalColorTable { get; private set; }

    /// <summary>Gets the original color resolution in bits per color channel.</summary>
    internal int ColorResolution { get; private set; }

    /// <summary>Gets a value indicating whether the file marks the shared palette as sorted.</summary>
    internal bool IsGlobalColorTableSorted { get; private set; }

    /// <summary>Gets the encoded number of palette entries. This value only applies if the file has a shared palette.</summary>
    internal int GlobalColorTableSize { get; private set; }

    /// <summary>Gets the index of the background color in the shared palette, if present.</summary>
    internal int BackgroundColorIndex { get; private set; }

    /// <summary>Gets the ratio of pixel width to pixel height, or zero if the file does not specify a ratio.</summary>
    internal double PixelAspectRatio { get; private set; }

    int IGifRect.Left => 0;

    int IGifRect.Top => 0;

    int IGifRect.Width => Width;

    int IGifRect.Height => Height;

    /// <summary>Reads the logical screen descriptor without reading its shared palette.</summary>
    /// <param name="stream">The GIF stream positioned at the first descriptor byte.</param>
    /// <returns>A task that yields the canvas descriptor and its palette settings.</returns>
    internal static async Task<GifLogicalScreenDescriptor> ReadAsync(Stream stream)
    {
        var descriptor = new GifLogicalScreenDescriptor();
        await descriptor.ReadInternalAsync(stream).ConfigureAwait(false);
        return descriptor;
    }

    /// <summary>Decodes the seven descriptor bytes into canvas and palette settings.</summary>
    /// <param name="stream">The GIF stream positioned at the first descriptor byte.</param>
    /// <returns>A task that completes after reading and decoding the descriptor.</returns>
    private async Task ReadInternalAsync(Stream stream)
    {
        var bytes = new byte[DescriptorByteCount];
        await GifStreamOperations.ReadAllAsync(stream, bytes, 0, bytes.Length).ConfigureAwait(false);

        Width = BitConverter.ToUInt16(bytes, 0);
        Height = BitConverter.ToUInt16(bytes, HeightOffset);
        var packedFields = bytes[PackedFieldsOffset];
        HasGlobalColorTable = (packedFields & GlobalColorTableFlagMask) != 0;
        ColorResolution = ((packedFields & ColorResolutionMask) >> ColorResolutionShift) + ColorTableSizeExponentOffset;
        IsGlobalColorTableSorted = (packedFields & GlobalColorTableSortedFlagMask) != 0;
        GlobalColorTableSize = 1 << ((packedFields & GlobalColorTableSizeMask) + ColorTableSizeExponentOffset);
        BackgroundColorIndex = bytes[BackgroundColorIndexOffset];
        PixelAspectRatio =
            bytes[PixelAspectRatioOffset] == 0
                ? 0.0
                : (PixelAspectRatioValueOffset + bytes[PixelAspectRatioOffset]) / PixelAspectRatioDivisor;
    }
}
