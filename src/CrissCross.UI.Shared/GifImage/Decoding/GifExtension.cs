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

/// <summary>Represents a labeled GIF extension, such as frame controls, a comment, or application data.</summary>
internal closed class GifExtension : GifBlock
{
    /// <summary>The byte that introduces every GIF extension.</summary>
    internal const int ExtensionIntroducer = 0x21;

    /// <summary>Reads the extension label and decodes the corresponding extension.</summary>
    /// <param name="stream">The GIF stream just after the extension introducer.</param>
    /// <param name="controlExtensions">The pending control extensions to give to a plain-text block.</param>
    /// <returns>A task that supplies the parsed extension.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before it supplies the extension label.</exception>
    /// <exception cref="UnknownExtensionTypeException">The label does not identify a supported extension.</exception>
    internal static new async Task<GifExtension> ReadAsync(Stream stream, IEnumerable<GifExtension> controlExtensions)
    {
        // Note: at this point, the Extension Introducer (0x21) has already been read
        var label = stream.ReadByte();
        if (label < 0)
        {
            throw new EndOfStreamException();
        }

        return label switch
        {
            GifGraphicControlExtension.ExtensionLabel => await GifGraphicControlExtension
                .ReadAsync(stream)
                .ConfigureAwait(false),
            GifCommentExtension.ExtensionLabel => await GifCommentExtension.ReadAsync(stream).ConfigureAwait(false),
            GifPlainTextExtension.ExtensionLabel => await GifPlainTextExtension
                .ReadAsync(stream, controlExtensions)
                .ConfigureAwait(false),
            GifApplicationExtension.ExtensionLabel => await GifApplicationExtension
                .ReadAsync(stream)
                .ConfigureAwait(false),
            _ => throw GifHelpers.UnknownExtensionTypeException(label),
        };
    }
}
