// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Diagnostics.CodeAnalysis;

/// <summary>Indicates that a member needs to generate code at run time.</summary>
/// <param name="message">The message describing the run-time code requirement.</param>
[DebuggerDisplay("RequiresDynamicCodeAttribute: {Message}")]
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Class, Inherited = false)]
internal sealed class RequiresDynamicCodeAttribute(string message) : Attribute
{
    /// <summary>Gets the message describing the run-time code requirement.</summary>
    public string Message { get; } = message;
}
