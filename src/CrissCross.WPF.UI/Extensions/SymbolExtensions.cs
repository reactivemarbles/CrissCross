// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Finds matching filled and regular icons and returns their font glyphs.</summary>
public static class SymbolExtensions
{
    /// <summary>Adds conversions for filled icons.</summary>
    /// <param name="icon">The filled icon to convert.</param>
    extension(SymbolFilled icon)
    {
        /// <summary>Looks up a regular icon with the same name as the filled icon.</summary>
        /// <returns>The regular symbol returned by the glyph lookup.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SymbolRegular Swap() => SymbolGlyph.Parse(icon.ToString());

        /// <summary>Converts the filled icon's numeric ID to text for the symbol font.</summary>
        /// <returns>The glyph string without trailing null characters.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => Encoding.Unicode.GetString(BitConverter.GetBytes((int)icon)).TrimEnd('\0');
    }

    /// <summary>Adds conversions for regular icons.</summary>
    /// <param name="icon">The regular icon to convert.</param>
    extension(SymbolRegular icon)
    {
        /// <summary>Looks up a filled icon with the same name as the regular icon.</summary>
        /// <returns>The filled symbol returned by the glyph lookup.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SymbolFilled Swap() => SymbolGlyph.ParseFilled(icon.ToString());

        /// <summary>Converts the regular icon's numeric ID to text for the symbol font.</summary>
        /// <returns>The glyph string without trailing null characters.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => Encoding.Unicode.GetString(BitConverter.GetBytes((int)icon)).TrimEnd('\0');
    }
}
