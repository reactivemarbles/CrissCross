// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Provides the GifBlockKind member.</summary>
internal enum GifBlockKind
{
    /// <summary>Represents the Control value.</summary>
    Control = 0,

    /// <summary>Represents the GraphicRendering value.</summary>
    GraphicRendering = 1,

    /// <summary>Represents the SpecialPurpose value.</summary>
    SpecialPurpose = 2,

    /// <summary>Represents the Other value.</summary>
    Other = 3,
}
