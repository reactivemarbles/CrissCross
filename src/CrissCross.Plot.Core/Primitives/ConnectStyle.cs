// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Specifies how consecutive data points are connected.</summary>
public enum ConnectStyle
{
    /// <summary>Connect points with straight lines.</summary>
    Straight = 0,

    /// <summary>Connect points with a line horizontally, then vertically.</summary>
    StepHorizontal = 1,

    /// <summary>Connect points with a line vertically, then horizontally.</summary>
    StepVertical = 2,
}
