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

/// <summary>Stores the GIF signature, format version, and shared canvas information.</summary>
internal sealed class GifHeader : GifBlock
{
    /// <summary>The GIF signature byte count.</summary>
    private const int SignatureByteCount = 3;

    /// <summary>The GIF version byte count.</summary>
    private const int VersionByteCount = 3;

    /// <summary>Initializes a new instance of the <see cref="GifHeader"/> class.</summary>
    private GifHeader() { }

    /// <summary>Gets the three-character file signature, which must be <c>GIF</c>.</summary>
    internal string? Signature { get; private set; }

    /// <summary>Gets the GIF format version, either <c>87a</c> or <c>89a</c>.</summary>
    internal string? Version { get; private set; }

    /// <summary>Gets the descriptor for the overall canvas and its optional global palette.</summary>
    internal GifLogicalScreenDescriptor? LogicalScreenDescriptor { get; private set; }

    internal override GifBlockKind Kind => GifBlockKind.Other;

    /// <summary>Reads and validates the GIF header before the decoder reads any image frames.</summary>
    /// <param name="stream">The stream positioned at the start of the GIF signature.</param>
    /// <returns>A task that supplies the parsed header and canvas descriptor.</returns>
    /// <exception cref="InvalidSignatureException">The file does not begin with the GIF signature.</exception>
    /// <exception cref="UnsupportedGifVersionException">The GIF version is not 87a or 89a.</exception>
    internal static async Task<GifHeader> ReadAsync(Stream stream)
    {
        var header = new GifHeader();
        await header.ReadInternalAsync(stream).ConfigureAwait(false);
        return header;
    }

    /// <summary>Checks the signature and version, then reads the canvas descriptor.</summary>
    /// <param name="stream">The source positioned at the start of the header.</param>
    /// <returns>A task that completes after the header fields are stored.</returns>
    /// <exception cref="InvalidSignatureException">The first three bytes do not spell GIF.</exception>
    /// <exception cref="UnsupportedGifVersionException">The version bytes do not specify 87a or 89a.</exception>
    private async Task ReadInternalAsync(Stream stream)
    {
        Signature = await GifHelpers.ReadStringAsync(stream, SignatureByteCount).ConfigureAwait(false);
        if (Signature != "GIF")
        {
            throw GifHelpers.InvalidSignatureException(Signature);
        }

        Version = await GifHelpers.ReadStringAsync(stream, VersionByteCount).ConfigureAwait(false);
        if (Version != "87a" && Version != "89a")
        {
            throw GifHelpers.UnsupportedVersionException(Version);
        }

        LogicalScreenDescriptor = await GifLogicalScreenDescriptor.ReadAsync(stream).ConfigureAwait(false);
    }
}
