// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Locks the minimum coordinate of a horizontal axis.</summary>
/// <param name="xAxis">The horizontal axis to constrain.</param>
/// <param name="xMin">The fixed minimum coordinate.</param>
[System.Diagnostics.DebuggerDisplay("LockedLeft: {XAxis}")]
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "StyleSharp",
    "SST1305",
    Justification = "The constructor parameter names are retained for existing named-argument callers.")]
public class LockedLeft(IXAxis xAxis, double xMin) : IAxisRule
{
    /// <summary>The fixed minimum coordinate.</summary>
    private readonly double _minimumCoordinate = xMin;

    /// <summary>Gets the horizontal axis constrained by this rule.</summary>
    public IXAxis XAxis { get; } = xAxis;

    /// <summary>Applies this rule by setting the horizontal axis minimum.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout) => XAxis.Range.Min = _minimumCoordinate;
}
