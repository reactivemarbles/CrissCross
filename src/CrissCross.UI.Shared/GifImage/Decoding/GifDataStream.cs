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

/// <summary>Stores the metadata and frame positions needed to replay a GIF.</summary>
internal sealed class GifDataStream
{
    /// <summary>Initializes a new instance of the <see cref="GifDataStream"/> class.</summary>
    private GifDataStream() { }

    /// <summary>Gets the file version and canvas dimensions from the GIF header.</summary>
    internal GifHeader? Header { get; private set; }

    /// <summary>Gets the shared palette, or null if the GIF has no global palette.</summary>
    internal GifColor[]? GlobalColorTable { get; private set; }

    /// <summary>Gets the read-only list of image frames in their order in the file.</summary>
    internal IList<GifFrame>? Frames { get; private set; }

    /// <summary>Gets the read-only list of file-level extensions, such as comments and application metadata.</summary>
    internal IList<GifExtension>? Extensions { get; private set; }

    /// <summary>Gets or sets the loop count. Zero means repeat indefinitely and the fallback count is one.</summary>
    internal ushort RepeatCount { get; set; }

    /// <summary>Reads the GIF header, palettes, extensions, and frame locations without decoding the pixels.</summary>
    /// <param name="stream">The readable, seekable stream positioned at the GIF signature.</param>
    /// <returns>A task that supplies the GIF metadata used for playback.</returns>
    internal static async Task<GifDataStream> ReadAsync(Stream stream)
    {
        var file = new GifDataStream();
        await file.ReadInternalAsync(stream).ConfigureAwait(false);
        return file;
    }

    /// <summary>Decides whether the frames read before an error can still be played.</summary>
    /// <param name="exception">The error raised while reading a block.</param>
    /// <returns>True for unknown data and for a file that ends early.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsRecoverable(Exception exception) => GifDecoderCompatibility.IsRecoverable(exception);

    /// <summary>Files an extension with the frame settings or with the file-level information.</summary>
    /// <param name="extension">The extension that was read.</param>
    /// <param name="controlExtensions">The settings that apply to the next frame.</param>
    /// <param name="specialExtensions">The comments and application data of the whole file.</param>
    private static void AddExtension(
        GifExtension extension,
        List<GifExtension> controlExtensions,
        List<GifExtension> specialExtensions)
    {
        if (extension.Kind == GifBlockKind.Control)
        {
            controlExtensions.Add(extension);
        }
        else if (extension.Kind == GifBlockKind.SpecialPurpose)
        {
            specialExtensions.Add(extension);
        }
    }

    /// <summary>Reads the header and body, then determines playback's loop count from the application metadata.</summary>
    /// <param name="stream">The GIF stream positioned at the signature.</param>
    /// <returns>A task that completes after the metadata and repeat count are set.</returns>
    private async Task ReadInternalAsync(Stream stream)
    {
        Header = await GifHeader.ReadAsync(stream).ConfigureAwait(false);

        if (Header.LogicalScreenDescriptor?.HasGlobalColorTable == true)
        {
            GlobalColorTable = await GifHelpers
                .ReadColorTableAsync(stream, Header.LogicalScreenDescriptor.GlobalColorTableSize)
                .ConfigureAwait(false);
        }

        await ReadFramesAsync(stream).ConfigureAwait(false);

        var netscapeExtension = FindNetscapeExtension();
        RepeatCount = netscapeExtension is not null ? GifHelpers.GetRepeatCount(netscapeExtension) : (ushort)1;
    }

    /// <summary>Finds the Netscape application extension that carries the repeat count.</summary>
    /// <returns>The extension, or null when the stream has none.</returns>
    private GifApplicationExtension? FindNetscapeExtension()
    {
        if (Extensions is null)
        {
            return null;
        }

        foreach (var extension in Extensions)
        {
            if (extension is GifApplicationExtension candidate && GifHelpers.IsNetscapeExtension(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>Collects the image frames and file-level extensions until the end marker.</summary>
    /// <param name="stream">The stream positioned after the header and optional global color table.</param>
    /// <returns>A task that completes when the read-only frame and extension lists are set.</returns>
    /// <remarks>If an unknown block appears or the file ends early after at least one frame, the decoder treats it as the end of the GIF.</remarks>
    private async Task ReadFramesAsync(Stream stream)
    {
        var frames = new List<GifFrame>();
        var controlExtensions = new List<GifExtension>();
        var specialExtensions = new List<GifExtension>();
        while (true)
        {
            try
            {
                var block = await GifBlock.ReadAsync(stream, controlExtensions).ConfigureAwait(false);

                if (block.Kind == GifBlockKind.GraphicRendering)
                {
                    controlExtensions = [];
                }

                if (block is GifFrame frame)
                {
                    frames.Add(frame);
                }
                else if (block is GifExtension extension)
                {
                    AddExtension(extension, controlExtensions, specialExtensions);
                }
                else if (block is GifTrailer)
                {
                    break;
                }
            }
            catch (Exception exception) when (frames.Count > 0 && IsRecoverable(exception))
            {
                // Follow the same approach as Firefox:
                // if extraneous data appears between blocks or the file is cut short, treat the stream as terminated.
                // https://dxr.mozilla.org/firefox/source/modules/libpr0n/decoders/gif/nsGIFDecoder2.cpp#894-909
                break;
            }
        }

        Frames = frames.AsReadOnly();
        Extensions = specialExtensions.AsReadOnly();
    }
}
