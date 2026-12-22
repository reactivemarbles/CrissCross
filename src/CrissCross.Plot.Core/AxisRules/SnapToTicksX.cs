// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisRules;

/// <summary>Snaps the horizontal axis limits to major tick marks.</summary>
[System.Diagnostics.DebuggerDisplay("SnapToTicksX: {XAxis}")]
public class SnapToTicksX : IAxisRule
{
    /// <summary>Initializes a new instance of the <see cref="SnapToTicksX"/> class.</summary>
    /// <param name="xAxis">The horizontal axis to constrain.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST1305", Justification = "The constructor parameter name is retained for existing named-argument callers.")]
    public SnapToTicksX(IXAxis xAxis) => XAxis = xAxis;

    /// <summary>Gets the horizontal axis to constrain.</summary>
    public IXAxis XAxis { get; }

    /// <summary>Snaps the axis after layout when its limits have changed. An edge that another rule locks stays where it was.</summary>
    /// <param name="rp">The render pack containing the plot, axis ticks, and data rectangle.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        var rules = rp.Plot.Axes.Rules;
        if (beforeLayout || rp.Plot.LastRender.Count == 0 || rules.Exists(rule => rule is LockedHorizontal locked && locked.XAxis == XAxis))
        {
            return;
        }

        var leftLocked = rules.Exists(rule => rule is LockedLeft locked && locked.XAxis == XAxis);
        var rightLocked = rules.Exists(rule => rule is LockedRight locked && locked.XAxis == XAxis);
        TickSnapping.Snap(rp, XAxis, rp.DataRect.Width, leftLocked, rightLocked);
    }
}
