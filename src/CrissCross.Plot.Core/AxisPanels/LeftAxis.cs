// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.AxisPanels;

/// <summary>Represents a vertical axis displayed along the left side of a plot.</summary>
public class LeftAxis : YAxisBase
{
    /// <summary>The default label rotation for the left vertical axis.</summary>
    private const float DefaultLabelRotation = -90F;

    /// <summary>Initializes a new instance of the <see cref="LeftAxis"/> class.</summary>
    public LeftAxis() => LabelRotation = DefaultLabelRotation;

    /// <inheritdoc />
    public override ITickGenerator TickGenerator { get; set; } = new NumericAutomatic();

    /// <inheritdoc />
    public override Edge Edge { get; } = Edge.Left;
}
