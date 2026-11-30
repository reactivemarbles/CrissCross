// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Extensions;
#else
namespace CrissCross.Avalonia.UI.Extensions;
#endif

/// <summary>Extension methods for working with SymbolRegular and SymbolFilled.</summary>
public static class SymbolExtensions
{
    /// <summary>Provides extension members for <see cref="Controls.SymbolFilled"/>.</summary>
    /// <param name="symbol">The symbol.</param>
    extension(Controls.SymbolFilled symbol)
    {
        /// <summary>Converts the <see cref="Controls.SymbolFilled"/> to its Unicode string representation.</summary>
        /// <returns>The Unicode string representation of the symbol.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => char.ConvertFromUtf32((int)symbol);

        /// <summary>Swaps the SymbolFilled to its SymbolRegular equivalent.</summary>
        /// <returns>The regular version of the symbol if available, otherwise the same symbol value as
        /// regular.</returns>
        public Controls.SymbolRegular Swap() => (Controls.SymbolRegular)(int)symbol;
    }

    /// <summary>Provides extension members for <see cref="Controls.SymbolRegular"/>.</summary>
    /// <param name="symbol">The symbol.</param>
    extension(Controls.SymbolRegular symbol)
    {
        /// <summary>Converts the <see cref="Controls.SymbolRegular"/> to its Unicode string representation.</summary>
        /// <returns>The Unicode string representation of the symbol.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => char.ConvertFromUtf32((int)symbol);

        /// <summary>Swaps the SymbolRegular to its SymbolFilled equivalent.</summary>
        /// <returns>The filled version of the symbol if available, otherwise the same symbol value as filled.</returns>
        public Controls.SymbolFilled Swap() => (Controls.SymbolFilled)(int)symbol;
    }
}
