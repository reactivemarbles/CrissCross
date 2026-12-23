// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace System;

/// <summary>Represents a range with a start and an end index. It supports the C# range syntax on .NET Framework.</summary>
/// <param name="Start">The first index in the range.</param>
/// <param name="End">The index just past the range.</param>
internal readonly record struct Range(Index Start, Index End)
{
    /// <summary>Gets a range over the whole collection.</summary>
    internal static Range All => new(Index.Start, Index.End);

    /// <summary>Creates a range from an index to the end of the collection.</summary>
    /// <param name="start">The first index in the range.</param>
    /// <returns>The range.</returns>
    internal static Range StartAt(Index start) => new(start, Index.End);

    /// <summary>Creates a range from the start of the collection to an index.</summary>
    /// <param name="end">The index just past the range.</param>
    /// <returns>The range.</returns>
    internal static Range EndAt(Index end) => new(Index.Start, end);
}
