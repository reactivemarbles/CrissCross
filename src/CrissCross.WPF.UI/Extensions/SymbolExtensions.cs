// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Set of extensions for the enumeration of icons to facilitate their management and replacement.</summary>
public static class SymbolExtensions
{
    /// <summary>Provides extension members.</summary>
    /// <param name="icon">The icon value.</param>
    extension(SymbolFilled icon)
    {
        /// <summary>Replaces <see cref="SymbolFilled" /> with <see cref="SymbolRegular" />.</summary>
        /// <returns>SymbolRegular.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SymbolRegular Swap() => SymbolGlyph.Parse(icon.ToString());

        /// <summary>Converts <see cref="SymbolFilled" /> to <see langword="string" /> based on the ID.</summary>
        /// <returns>A string.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => Encoding.Unicode.GetString(BitConverter.GetBytes((int)icon)).TrimEnd('\0');
    }

    /// <summary>Provides extension members.</summary>
    /// <param name="icon">The icon value.</param>
    extension(SymbolRegular icon)
    {
        /// <summary>Replaces <see cref="SymbolRegular" /> with <see cref="SymbolFilled" />.</summary>
        /// <returns>SymbolFilled.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SymbolFilled Swap() => SymbolGlyph.ParseFilled(icon.ToString());

        /// <summary>Converts <see cref="SymbolRegular" /> to <see langword="string" /> based on the ID.</summary>
        /// <returns>A string.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => Encoding.Unicode.GetString(BitConverter.GetBytes((int)icon)).TrimEnd('\0');
    }
}
