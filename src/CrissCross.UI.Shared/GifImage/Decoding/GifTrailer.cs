// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>Marks the end of a GIF data stream.</summary>
internal sealed class GifTrailer : GifBlock
{
    /// <summary>The byte that marks the end of the GIF data stream.</summary>
    internal const int TrailerByte = 0x3B;

    /// <summary>Initializes a new instance of the <see cref="GifTrailer"/> class.</summary>
    private GifTrailer() { }

    internal override GifBlockKind Kind => GifBlockKind.Other;

    /// <summary>Creates the trailer block after the caller has read its marker byte.</summary>
    /// <returns>A completed task containing the trailer block.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<GifTrailer> ReadAsync() => Task.FromResult(new GifTrailer());
}
