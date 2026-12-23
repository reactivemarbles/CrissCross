// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Diagnostics.CodeAnalysis;

/// <summary>Specifies a dependency on members that must be preserved when trimming is enabled.</summary>
/// <param name="memberTypes">The members that must be preserved.</param>
/// <param name="type">The type whose members must be preserved.</param>
[System.Diagnostics.DebuggerDisplay("DynamicDependencyAttribute: {MemberTypes}")]
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
internal sealed class DynamicDependencyAttribute(DynamicallyAccessedMemberTypes memberTypes, Type type) : Attribute
{
    /// <summary>Gets the members that must be preserved.</summary>
    public DynamicallyAccessedMemberTypes MemberTypes { get; } = memberTypes;

    /// <summary>Gets the type whose members must be preserved.</summary>
    public Type Type { get; } = type;
}
