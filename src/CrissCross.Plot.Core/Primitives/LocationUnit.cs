// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Specifies the unit used to describe a location.</summary>
public enum LocationUnit
{
    /// <summary>The location unit has not been specified.</summary>
    Unspecified = 0,

    /// <summary>The location is measured in coordinate units.</summary>
    Coordinates = 1,

    /// <summary>The location is measured in pixels.</summary>
    Pixel = 2,
}
