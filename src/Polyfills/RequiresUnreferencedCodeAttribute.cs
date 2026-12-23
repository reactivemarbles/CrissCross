// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Diagnostics.CodeAnalysis;

/// <summary>Indicates that a member requires code that may be removed by trimming.</summary>
/// <param name="message">The message describing the trimming requirement.</param>
[System.Diagnostics.DebuggerDisplay("RequiresUnreferencedCodeAttribute: {Message}")]
[AttributeUsage(
    AttributeTargets.Method
    | AttributeTargets.Constructor
    | AttributeTargets.Class
    | AttributeTargets.Struct
    | AttributeTargets.Interface
    | AttributeTargets.Event
    | AttributeTargets.Property,
    Inherited = false)]
internal sealed class RequiresUnreferencedCodeAttribute(string message) : Attribute
{
    /// <summary>Gets the message describing the trimming requirement.</summary>
    public string Message { get; } = message;
}
