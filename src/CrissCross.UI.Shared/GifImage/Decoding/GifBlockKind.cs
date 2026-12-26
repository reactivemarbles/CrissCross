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

/// <summary>Groups GIF blocks by what they tell the decoder to do.</summary>
internal enum GifBlockKind
{
    /// <summary>Settings that apply to the next block that draws a graphic.</summary>
    Control = 0,

    /// <summary>A block that describes a visible image or plain text.</summary>
    GraphicRendering = 1,

    /// <summary>Extra information, such as a comment or an application extension.</summary>
    SpecialPurpose = 2,

    /// <summary>A structural block, such as the GIF header or trailer.</summary>
    Other = 3,
}
