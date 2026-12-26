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

/// <summary>Represents GifFrameDisposalMethod.</summary>
public enum GifFrameDisposalMethod
{
    /// <summary>The none.</summary>
    None = 0,

    /// <summary>The do not dispose.</summary>
    DoNotDispose = 1,

    /// <summary>The restore background.</summary>
    RestoreBackground = 2,

    /// <summary>The restore previous.</summary>
    RestorePrevious = 3,
}
