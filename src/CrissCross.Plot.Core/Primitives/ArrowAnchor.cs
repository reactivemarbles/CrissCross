// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Specifies which point of an arrow is anchored to its line.</summary>
public enum ArrowAnchor
{
    /// <summary>Anchors the center of the arrow to the line.</summary>
    Center = 0,

    /// <summary>Anchors the arrow tip to the line.</summary>
    Tip = 1,

    /// <summary>Anchors the arrow tail to the line.</summary>
    Tail = 2,
}
