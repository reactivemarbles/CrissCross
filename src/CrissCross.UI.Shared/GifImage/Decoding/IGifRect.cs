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

/// <summary>Describes a rectangular region on the GIF canvas in pixels.</summary>
internal interface IGifRect
{
    /// <summary>Gets the region's left edge measured from the canvas's left edge.</summary>
    int Left { get; }

    /// <summary>Gets the region's top edge measured from the canvas's top edge.</summary>
    int Top { get; }

    /// <summary>Gets the region's width in pixels.</summary>
    int Width { get; }

    /// <summary>Gets the region's height in pixels.</summary>
    int Height { get; }
}
