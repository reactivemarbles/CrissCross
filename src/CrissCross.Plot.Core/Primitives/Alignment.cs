// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Represents the location of a point relative to a rectangle.</summary>
public enum Alignment
{
    /// <summary>The upper-left corner.</summary>
    UpperLeft = 0,

    /// <summary>The upper edge's center.</summary>
    UpperCenter = 1,

    /// <summary>The upper-right corner.</summary>
    UpperRight = 2,

    /// <summary>The left edge's center.</summary>
    MiddleLeft = 3,

    /// <summary>The center of the rectangle.</summary>
    MiddleCenter = 4,

    /// <summary>The right edge's center.</summary>
    MiddleRight = 5,

    /// <summary>The lower-left corner.</summary>
    LowerLeft = 6,

    /// <summary>The lower edge's center.</summary>
    LowerCenter = 7,

    /// <summary>The lower-right corner.</summary>
    LowerRight = 8,
}
