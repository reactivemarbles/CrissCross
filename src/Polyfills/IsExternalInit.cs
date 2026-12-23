// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System.Runtime.CompilerServices;

/// <summary>Lets the compiler accept <c>init</c> accessors on .NET Framework.</summary>
internal static class IsExternalInit
{
    /// <summary>The accessor keyword this type enables. The compiler only looks for the type, by name.</summary>
    internal const string Accessor = "init";
}
