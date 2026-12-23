// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Expands axis limits to preserve square pixels when zooming out.</summary>
/// <param name="xAxis">The horizontal axis to adjust.</param>
/// <param name="yAxis">The vertical axis to adjust.</param>
[System.Diagnostics.DebuggerDisplay("SquareZoomOut: {_horizontalAxis}")]
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "StyleSharp",
    "SST1305",
    Justification = "The constructor parameter names are retained for existing named-argument callers.")]
public class SquareZoomOut(IXAxis xAxis, IYAxis yAxis) : IAxisRule
{
    /// <summary>The horizontal axis to adjust.</summary>
    private readonly IXAxis _horizontalAxis = xAxis;

    /// <summary>The vertical axis to adjust.</summary>
    private readonly IYAxis _verticalAxis = yAxis;

    /// <summary>Applies this rule after layout to expand the axis ranges symmetrically.</summary>
    /// <param name="rp">The render pack containing the data rectangle.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        if (beforeLayout)
        {
            return;
        }

        var unitsPerPixel = Math.Max(Math.Abs(_horizontalAxis.Width) / rp.DataRect.Width, Math.Abs(_verticalAxis.Height) / rp.DataRect.Height);
        AxisRangeResizer.SetLength(_horizontalAxis.Range, rp.DataRect.Width * unitsPerPixel);
        AxisRangeResizer.SetLength(_verticalAxis.Range, rp.DataRect.Height * unitsPerPixel);
    }
}
