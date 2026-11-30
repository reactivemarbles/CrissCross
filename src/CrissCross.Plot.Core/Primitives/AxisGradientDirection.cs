// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Describes the direction a <see cref="AxisGradientColorPosition"/> is using for its position.</summary>
public enum AxisGradientDirection
{
    /// <summary>Assumes <see cref="AxisGradientColorPosition"/> positions are on the X axis.</summary>
    Horizontal = 0,

    /// <summary>Assumes <see cref="AxisGradientColorPosition"/> positions are on the Y axis.</summary>
    Vertical = 1,
}
