// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Diagnostics.CodeAnalysis;

/// <summary>Specifies that an output is not null when the method returns the specified value.</summary>
/// <param name="returnValue">The return value condition.</param>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class NotNullWhenAttribute(bool returnValue) : Attribute
{
    /// <summary>Gets a value indicating whether the attribute condition applies on true returns.</summary>
    public bool ReturnValue { get; } = returnValue;
}
