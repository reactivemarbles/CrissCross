// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisRules;

/// <summary>Snaps the vertical axis limits to major tick marks.</summary>
[System.Diagnostics.DebuggerDisplay("SnapToTicksY: {YAxis}")]
public class SnapToTicksY : IAxisRule
{
    /// <summary>Initializes a new instance of the <see cref="SnapToTicksY"/> class.</summary>
    /// <param name="yAxis">The vertical axis to constrain.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleSharp", "SST1305", Justification = "The constructor parameter name is retained for existing named-argument callers.")]
    public SnapToTicksY(IYAxis yAxis) => YAxis = yAxis;

    /// <summary>Gets the vertical axis to constrain.</summary>
    public IYAxis YAxis { get; }

    /// <summary>Snaps the axis after layout when its limits have changed. An edge that another rule locks stays where it was.</summary>
    /// <param name="rp">The render pack containing the plot, axis ticks, and data rectangle.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        var rules = rp.Plot.Axes.Rules;
        if (beforeLayout || rp.Plot.LastRender.Count == 0 || rules.Exists(rule => rule is LockedVertical locked && locked.YAxis == YAxis))
        {
            return;
        }

        var bottomLocked = rules.Exists(rule => rule is LockedBottom locked && locked.YAxis == YAxis);
        var topLocked = rules.Exists(rule => rule is LockedTop locked && locked.YAxis == YAxis);
        TickSnapping.Snap(rp, YAxis, rp.DataRect.Height, bottomLocked, topLocked);
    }
}
