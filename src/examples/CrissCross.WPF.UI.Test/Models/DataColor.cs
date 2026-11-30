// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;

namespace CrissCross.WPF.UI.Test.Models;

/// <summary>Holds the brush for one swatch on the demo's data page.</summary>
[System.Diagnostics.DebuggerDisplay("DataColor: {Color}")]
public readonly record struct DataColor
{
    /// <summary>Gets the brush that fills the swatch. Set it when creating the swatch data.</summary>
    /// <value>The fill brush, or null in a default value that has not been given a brush.</value>
    public Brush Color { get; init; }
}
