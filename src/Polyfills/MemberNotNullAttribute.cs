// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Diagnostics.CodeAnalysis;

/// <summary>Specifies that the listed members are not null when the method or property returns.</summary>
/// <param name="members">The names of the fields and properties that are not null.</param>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class MemberNotNullAttribute(params string[] members) : Attribute
{
    /// <summary>Gets the names of the fields and properties that are not null.</summary>
    public string[] Members { get; } = members;
}
