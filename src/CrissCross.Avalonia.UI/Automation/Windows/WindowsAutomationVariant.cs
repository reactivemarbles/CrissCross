// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>
/// Matches the memory layout of the native VARIANT, the COM type that can hold many kinds of data.
/// It keeps the native field order and uses pointer-sized fields for the union, which is the storage shared by the possible values.
/// </summary>
/// <param name="type">The code that says which kind of data the VARIANT holds.</param>
/// <param name="reserved1">The first reserved 16-bit word.</param>
/// <param name="reserved2">The second reserved 16-bit word.</param>
/// <param name="reserved3">The third reserved 16-bit word.</param>
/// <param name="data">The first pointer-sized part of the union, which holds the value or a pointer to it.</param>
/// <param name="recordInformation">The second pointer-sized part of the union, used for record information.</param>
[StructLayout(LayoutKind.Sequential)]
internal readonly struct WindowsAutomationVariant(
    ushort type,
    ushort reserved1,
    ushort reserved2,
    ushort reserved3,
    nint data,
    nint recordInformation) : IEquatable<WindowsAutomationVariant>
{
    /// <summary>The native variant type.</summary>
    private readonly ushort _type = type;

    /// <summary>The first native reserved word.</summary>
    private readonly ushort _reserved1 = reserved1;

    /// <summary>The second native reserved word.</summary>
    private readonly ushort _reserved2 = reserved2;

    /// <summary>The third native reserved word.</summary>
    private readonly ushort _reserved3 = reserved3;

    /// <summary>The native union payload.</summary>
    private readonly nint _data = data;

    /// <summary>The native record pointer payload.</summary>
    private readonly nint _recordInformation = recordInformation;

    /// <summary>Checks whether two VARIANT values have identical fields. Pointers are compared, not the data they point to.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true"/> if all fields match; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(WindowsAutomationVariant left, WindowsAutomationVariant right) => left.Equals(right);

    /// <summary>Checks whether two VARIANT values differ in any field. Pointers are compared, not the data they point to.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true"/> if any field differs; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(WindowsAutomationVariant left, WindowsAutomationVariant right) => !left.Equals(right);

    /// <inheritdoc/>
    public bool Equals(WindowsAutomationVariant other) =>
        _type == other._type
        && _reserved1 == other._reserved1
        && _reserved2 == other._reserved2
        && _reserved3 == other._reserved3
        && _data == other._data
        && _recordInformation == other._recordInformation;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is WindowsAutomationVariant other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(_type, _reserved1, _reserved2, _reserved3, _data, _recordInformation);
}
