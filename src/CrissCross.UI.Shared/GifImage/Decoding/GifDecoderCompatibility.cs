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

/// <summary>Preserves the platform decoders' established stream and damaged-data contracts.</summary>
internal static class GifDecoderCompatibility
{
    /// <summary>Gets a value indicating whether malformed LZW input is validated.</summary>
    internal static bool ValidateData =>
#if CRISSCROSS_WINUI
        true;
#else
        false;
#endif

    /// <summary>Determines whether a metadata error terminates playback after complete frames.</summary>
    /// <param name="exception">The metadata error.</param>
    /// <returns>Whether the frames decoded before the error remain usable.</returns>
    internal static bool IsRecoverable(Exception exception) =>
        exception is UnknownBlockTypeException
        || (ValidateData && exception is UnknownExtensionTypeException or EndOfStreamException);
}
