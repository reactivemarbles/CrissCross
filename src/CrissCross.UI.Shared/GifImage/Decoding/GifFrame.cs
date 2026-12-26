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

/// <summary>Describes an image frame's position, palette, compressed data, and playback settings.</summary>
internal sealed class GifFrame : GifBlock
{
    /// <summary>The GIF byte that marks the start of an image frame.</summary>
    internal const int ImageSeparator = 0x2C;

    /// <summary>Initializes a new instance of the <see cref="GifFrame"/> class.</summary>
    private GifFrame() { }

    /// <summary>Gets the frame position, dimensions, and flags from the image descriptor.</summary>
    internal GifImageDescriptor? Descriptor { get; private set; }

    /// <summary>Gets the palette for this frame, or null when it uses the global palette.</summary>
    internal GifColor[]? LocalColorTable { get; private set; }

    /// <summary>Gets the read-only list of control extensions attached to this frame.</summary>
    internal IList<GifExtension>? Extensions { get; private set; }

    /// <summary>Gets the location and decoder settings for this frame's compressed pixels.</summary>
    internal GifImageData? ImageData { get; private set; }

    /// <summary>Gets or sets the control extension for timing, transparency, and what remains after playback moves on.</summary>
    /// <value>The last applicable graphic control extension, or null if the frame has none.</value>
    internal GifGraphicControlExtension? GraphicControl { get; set; }

    internal override GifBlockKind Kind => GifBlockKind.GraphicRendering;

    /// <summary>Reads one image frame without decoding its compressed pixel data.</summary>
    /// <param name="stream">The GIF stream positioned just after the image separator.</param>
    /// <param name="controlExtensions">The pending control extensions to attach to this image.</param>
    /// <returns>A task that supplies the frame descriptor, palette information, data offset, and controls.</returns>
    internal static new async Task<GifFrame> ReadAsync(Stream stream, IEnumerable<GifExtension> controlExtensions)
    {
        var frame = new GifFrame();

        await frame.ReadInternalAsync(stream, controlExtensions).ConfigureAwait(false);

        return frame;
    }

    /// <summary>Stores the frame metadata. The last graphic control extension takes precedence.</summary>
    /// <param name="stream">The source positioned at the frame's descriptor.</param>
    /// <param name="controlExtensions">The control extensions supplied in file order.</param>
    /// <returns>A task that completes when the frame metadata has been stored.</returns>
    private async Task ReadInternalAsync(Stream stream, IEnumerable<GifExtension> controlExtensions)
    {
        // Note: at this point, the Image Separator (0x2C) has already been read
        Descriptor = await GifImageDescriptor.ReadAsync(stream).ConfigureAwait(false);
        if (Descriptor.HasLocalColorTable)
        {
            LocalColorTable = await GifHelpers
                .ReadColorTableAsync(stream, Descriptor.LocalColorTableSize)
                .ConfigureAwait(false);
        }

        ImageData = await GifImageData.ReadAsync(stream).ConfigureAwait(false);
        List<GifExtension> extensions = [];
        GifGraphicControlExtension? graphicControl = null;
        foreach (var extension in controlExtensions)
        {
            extensions.Add(extension);
            if (extension is GifGraphicControlExtension candidate)
            {
                graphicControl = candidate;
            }
        }

        Extensions = extensions.AsReadOnly();
        GraphicControl = graphicControl;
    }
}
