// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Adjusts the horizontal range to preserve square data units on screen.</summary>
/// <param name="xAxis">The horizontal axis whose range is adjusted.</param>
/// <param name="yAxis">The vertical axis used to calculate scale.</param>
[System.Diagnostics.DebuggerDisplay("SquarePreserveY: {_horizontalAxis}")]
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "StyleSharp",
    "SST1305",
    Justification = "The constructor parameter names are retained for existing named-argument callers.")]
public class SquarePreserveY(IXAxis xAxis, IYAxis yAxis) : IAxisRule
{
    /// <summary>The horizontal axis whose range is adjusted.</summary>
    private readonly IXAxis _horizontalAxis = xAxis;

    /// <summary>The vertical axis used to calculate scale.</summary>
    private readonly IYAxis _verticalAxis = yAxis;

    /// <summary>Applies this rule after layout to preserve square data units.</summary>
    /// <param name="rp">The render pack containing the data rectangle.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        if (beforeLayout)
        {
            return;
        }

        AxisRangeResizer.SetLength(_horizontalAxis.Range, Math.Abs(_verticalAxis.Height) / rp.DataRect.Height * rp.DataRect.Width);
    }
}
