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

/// <summary>Describes where a GIF frame fits on the canvas and how its pixels and palette are stored.</summary>
internal sealed class GifImageDescriptor : IGifRect
{
    /// <summary>The descriptor byte count.</summary>
    private const int DescriptorByteCount = 9;

    /// <summary>The top offset.</summary>
    private const int TopOffset = 2;

    /// <summary>The width offset.</summary>
    private const int WidthOffset = 4;

    /// <summary>The height offset.</summary>
    private const int HeightOffset = 6;

    /// <summary>The packed fields offset.</summary>
    private const int PackedFieldsOffset = 8;

    /// <summary>The local color table flag mask.</summary>
    private const int LocalColorTableFlagMask = 0x80;

    /// <summary>The interlace flag mask.</summary>
    private const int InterlaceFlagMask = 0x40;

    /// <summary>The local color table sort flag mask.</summary>
    private const int LocalColorTableSortFlagMask = 0x20;

    /// <summary>The local color table size mask.</summary>
    private const int LocalColorTableSizeMask = 0x07;

    /// <summary>The color table size exponent offset.</summary>
    private const int ColorTableSizeExponentOffset = 1;

    /// <summary>Initializes a new instance of the <see cref="GifImageDescriptor"/> class.</summary>
    private GifImageDescriptor() { }

    /// <summary>Gets the frame's left edge in pixels from the left of the canvas.</summary>
    internal int Left { get; private set; }

    /// <summary>Gets the frame's top edge in pixels from the top of the canvas.</summary>
    internal int Top { get; private set; }

    /// <summary>Gets the frame width in pixels before clipping to the canvas.</summary>
    internal int Width { get; private set; }

    /// <summary>Gets the frame height in pixels before clipping to the canvas.</summary>
    internal int Height { get; private set; }

    /// <summary>Gets a value indicating whether this frame supplies its own palette.</summary>
    internal bool HasLocalColorTable { get; private set; }

    /// <summary>Gets a value indicating whether the frame stores its rows in four passes rather than from top to bottom.</summary>
    internal bool Interlace { get; private set; }

    /// <summary>Gets a value indicating whether the GIF marks the local palette as sorted by importance.</summary>
    internal bool IsLocalColorTableSorted { get; private set; }

    /// <summary>Gets the number of palette entries encoded by the size field. Use it only when the frame has a local palette.</summary>
    internal int LocalColorTableSize { get; private set; }

    int IGifRect.Left => Left;

    int IGifRect.Top => Top;

    int IGifRect.Width => Width;

    int IGifRect.Height => Height;

    /// <summary>Reads the frame position, size, and flags from the image descriptor.</summary>
    /// <param name="stream">The GIF stream positioned just after the image separator.</param>
    /// <returns>A task that supplies the descriptor without reading the local palette or pixels.</returns>
    internal static async Task<GifImageDescriptor> ReadAsync(Stream stream)
    {
        var descriptor = new GifImageDescriptor();
        await descriptor.ReadInternalAsync(stream).ConfigureAwait(false);
        return descriptor;
    }

    /// <summary>Decodes the nine-byte descriptor and calculates the local palette size from its packed flags.</summary>
    /// <param name="stream">The source positioned at the descriptor's first byte.</param>
    /// <returns>A task that completes after the descriptor fields are stored.</returns>
    private async Task ReadInternalAsync(Stream stream)
    {
        var bytes = new byte[DescriptorByteCount];
        await GifStreamOperations.ReadAllAsync(stream, bytes, 0, bytes.Length).ConfigureAwait(false);
        Left = BitConverter.ToUInt16(bytes, 0);
        Top = BitConverter.ToUInt16(bytes, TopOffset);
        Width = BitConverter.ToUInt16(bytes, WidthOffset);
        Height = BitConverter.ToUInt16(bytes, HeightOffset);
        var packedFields = bytes[PackedFieldsOffset];
        HasLocalColorTable = (packedFields & LocalColorTableFlagMask) != 0;
        Interlace = (packedFields & InterlaceFlagMask) != 0;
        IsLocalColorTableSorted = (packedFields & LocalColorTableSortFlagMask) != 0;
        LocalColorTableSize = 1 << ((packedFields & LocalColorTableSizeMask) + ColorTableSizeExponentOffset);
    }
}
