// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Grids;

/// <summary>Renders major and minor grid lines for the plot axes.</summary>
/// <param name="xAxis">The horizontal axis.</param>
/// <param name="yAxis">The vertical axis.</param>
[System.Diagnostics.DebuggerDisplay("DefaultGrid: {IsVisible}")]
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "StyleSharp",
    "SST1305",
    Justification = "The constructor parameter names are retained for existing named-argument callers.")]
public class DefaultGrid(IXAxis xAxis, IYAxis yAxis) : IGrid
{
    /// <summary>Gets or sets whether the grid is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets whether the grid is rendered beneath plottables.</summary>
    public bool IsBeneathPlottables { get; set; } = true;

    /// <summary>Gets or sets the horizontal axis.</summary>
    public IXAxis XAxis { get; set; } = xAxis;

    /// <summary>Gets or sets the vertical axis.</summary>
    public IYAxis YAxis { get; set; } = yAxis;

    /// <summary>Gets or sets the horizontal-axis grid style.</summary>
    public GridStyle XAxisStyle { get; set; } = new();

    /// <summary>Gets or sets the vertical-axis grid style.</summary>
    public GridStyle YAxisStyle { get; set; } = new();

    /// <summary>Gets or sets gets the X-axis major grid-line color or sets it for both axes.</summary>
    public Color LineColor { get => MajorLineColor; set => MajorLineColor = value; }

    /// <summary>Gets or sets gets the X-axis major grid-line width or sets it for both axes.</summary>
    public float LineWidth { get => MajorLineWidth; set => MajorLineWidth = value; }

    /// <summary>Gets or sets gets the X-axis major grid-line pattern or sets it for both axes.</summary>
    public LinePattern LinePattern { get => MajorLinePattern; set => MajorLinePattern = value; }

    /// <summary>Gets or sets the major grid-line color for both axes.</summary>
    public Color MajorLineColor
    {
        get => XAxisStyle.MajorLineStyle.Color;
        set
        {
            XAxisStyle.MajorLineStyle.Color = value;
            YAxisStyle.MajorLineStyle.Color = value;
        }
    }

    /// <summary>Gets or sets gets the X-axis minor grid-line color or sets it for both axes.</summary>
    public Color MinorLineColor
    {
        get => XAxisStyle.MinorLineStyle.Color;
        set
        {
            XAxisStyle.MinorLineStyle.Color = value;
            YAxisStyle.MinorLineStyle.Color = value;
        }
    }

    /// <summary>Gets or sets gets the X-axis major grid-line width or sets it for both axes.</summary>
    public float MajorLineWidth
    {
        get => XAxisStyle.MajorLineStyle.Width;
        set
        {
            XAxisStyle.MajorLineStyle.Width = value;
            YAxisStyle.MajorLineStyle.Width = value;
        }
    }

    /// <summary>Gets or sets gets the X-axis minor grid-line width or sets it for both axes.</summary>
    public float MinorLineWidth
    {
        get => XAxisStyle.MinorLineStyle.Width;
        set
        {
            XAxisStyle.MinorLineStyle.Width = value;
            YAxisStyle.MinorLineStyle.Width = value;
        }
    }

    /// <summary>Gets or sets gets the X-axis major grid-line pattern or sets it for both axes.</summary>
    public LinePattern MajorLinePattern
    {
        get => XAxisStyle.MajorLineStyle.Pattern;
        set
        {
            XAxisStyle.MajorLineStyle.Pattern = value;
            YAxisStyle.MajorLineStyle.Pattern = value;
        }
    }

    /// <summary>Renders the visible grid lines.</summary>
    /// <param name="rp">The render pack to draw into.</param>
    public void Render(RenderPack rp)
    {
        if (!IsVisible)
        {
            return;
        }

        if (XAxisStyle.IsVisible)
        {
            XAxisStyle.Render(rp, XAxis, GetVisibleTicks(XAxis));
        }

        if (YAxisStyle.IsVisible)
        {
            YAxisStyle.Render(rp, YAxis, GetVisibleTicks(YAxis));
        }
    }

    /// <summary>Gets the ticks between the ends of an axis.</summary>
    /// <param name="axis">The axis, which may be reversed.</param>
    /// <returns>The visible ticks. This is the generator's own array when all of its ticks are visible.</returns>
    private static Tick[] GetVisibleTicks(IAxis axis)
    {
        var ticks = axis.TickGenerator.Ticks;
        var minimum = Math.Min(axis.Min, axis.Max);
        var maximum = Math.Max(axis.Min, axis.Max);
        var count = 0;
        foreach (var tick in ticks)
        {
            if (tick.Position >= minimum && tick.Position <= maximum)
            {
                count++;
            }
        }

        if (count == ticks.Length)
        {
            return ticks;
        }

        var visibleTicks = new Tick[count];
        var next = 0;
        foreach (var tick in ticks)
        {
            if (!(tick.Position >= minimum && tick.Position <= maximum))
            {
                continue;
            }

            visibleTicks[next] = tick;
            next++;
        }

        return visibleTicks;
    }
}
