// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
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
