// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Converts numbers to text.</summary>
public interface INumberFormatter
{
    /// <summary>Returns a string representation of a <see cref="double" /> value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A string.</returns>
    string FormatDouble(double? value);

    /// <summary>Returns a string representation of an <see cref="int" /> value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A string.</returns>
    string FormatInt(int? value);

    /// <summary>Returns a string representation of a <see cref="uint" /> value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A string.</returns>
    string FormatUInt(uint? value);
}
