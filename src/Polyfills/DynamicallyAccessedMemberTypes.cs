// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Diagnostics.CodeAnalysis;

/// <summary>The kinds of members that the trimming attributes mark as used.</summary>
/// <remarks>.NET Framework has no trimmer, so only the names matter here.</remarks>
internal enum DynamicallyAccessedMemberTypes
{
    /// <summary>No members.</summary>
    None = 0,

    /// <summary>All public methods.</summary>
    PublicMethods = 8,
}
