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

/// <summary>Stores the red, green, and blue intensities of one GIF palette entry.</summary>
/// <param name="R">The red intensity from 0 to 255.</param>
/// <param name="G">The green intensity from 0 to 255.</param>
/// <param name="B">The blue intensity from 0 to 255.</param>
[System.Diagnostics.DebuggerDisplay("GifColor: {R}")]
public readonly record struct GifColor(byte R, byte G, byte B)
{
    /// <summary>Gets the stored red intensity as a byte.</summary>
    public byte R { get; } = R;

    /// <summary>Gets the stored green intensity as a byte.</summary>
    public byte G { get; } = G;

    /// <summary>Gets the stored blue intensity as a byte.</summary>
    public byte B { get; } = B;

    /// <summary>Formats the entry as a hexadecimal color.</summary>
    /// <returns>A leading <c>#</c> followed by two lowercase hex digits for each of red, green, and blue.</returns>
    public override string ToString() => $"#{R:x2}{G:x2}{B:x2}";
}
