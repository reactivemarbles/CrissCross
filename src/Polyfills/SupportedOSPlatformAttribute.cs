// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Runtime.Versioning;

/// <summary>Records the operating system an API needs.</summary>
/// <param name="platformName">The operating system name, with an optional minimum version.</param>
[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
internal sealed class SupportedOSPlatformAttribute(string platformName) : Attribute
{
    /// <summary>Gets the operating system name, with an optional minimum version.</summary>
    public string PlatformName { get; } = platformName;
}
