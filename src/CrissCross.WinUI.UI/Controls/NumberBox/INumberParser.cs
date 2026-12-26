// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Converts text to numbers.</summary>
public interface INumberParser
{
    /// <summary>Attempts to parse a string representation of a <see cref="double" /> numeric value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The number, or null if the text is not a number.</returns>
    double? ParseDouble(string? value);

    /// <summary>Attempts to parse a string representation of an <see cref="int" /> numeric value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The number, or null if the text is not a number.</returns>
    int? ParseInt(string? value);

    /// <summary>Attempts to parse a string representation of an <see cref="uint" /> numeric value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The number, or null if the text is not a number.</returns>
    uint? ParseUInt(string? value);
}
