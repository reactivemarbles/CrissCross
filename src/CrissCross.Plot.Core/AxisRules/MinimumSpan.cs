// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Constrains the spans of horizontal and vertical axes to minimum sizes.</summary>
/// <param name="xAxis">The horizontal axis to constrain.</param>
/// <param name="yAxis">The vertical axis to constrain.</param>
/// <param name="xSpan">The minimum horizontal span.</param>
/// <param name="ySpan">The minimum vertical span.</param>
[System.Diagnostics.DebuggerDisplay("MinimumSpan: {XSpan}")]
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "StyleSharp",
    "SST1305",
    Justification = "The constructor parameter names are retained for existing named-argument callers.")]
public class MinimumSpan(IXAxis xAxis, IYAxis yAxis, double xSpan, double ySpan) : IAxisRule
{
    /// <summary>The horizontal axis constrained by this rule.</summary>
    private readonly IXAxis _horizontalAxis = xAxis;

    /// <summary>The vertical axis constrained by this rule.</summary>
    private readonly IYAxis _verticalAxis = yAxis;

    /// <summary>Gets or sets the minimum horizontal span.</summary>
    public double XSpan { get; set; } = xSpan;

    /// <summary>Gets or sets the minimum vertical span.</summary>
    public double YSpan { get; set; } = ySpan;

    /// <summary>Applies this rule by expanding each axis to its configured minimum span.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        if (Math.Abs(_horizontalAxis.Range.Span) < XSpan)
        {
            AxisRangeResizer.SetLength(_horizontalAxis.Range, XSpan);
        }

        if (Math.Abs(_verticalAxis.Range.Span) < YSpan)
        {
            AxisRangeResizer.SetLength(_verticalAxis.Range, YSpan);
        }
    }
}
