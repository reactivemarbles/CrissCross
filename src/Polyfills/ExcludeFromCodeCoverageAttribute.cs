// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.Polyfills;

/// <summary>Leaves code out of coverage reports. The .NET Framework attribute has no place for the reason.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event, Inherited = false)]
internal sealed class ExcludeFromCodeCoverageAttribute : Attribute
{
    /// <summary>Gets or sets the reason a test cannot run the code.</summary>
    public string? Justification { get; set; }
}
