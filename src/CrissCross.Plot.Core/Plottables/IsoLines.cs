// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>Renders diagonal isolines and labels their intersections with the axes.</summary>
[System.Diagnostics.DebuggerDisplay("IsoLines: {IsVisible}")]
public class IsoLines : IPlottable, IHasLine
{
    /// <summary>The default alpha used for isoline rendering.</summary>
    private const float DefaultLineAlpha = 0.2F;

    /// <summary>The padding for fixed-position tick labels.</summary>
    private const float FixedLabelPadding = 5;

    /// <summary>The offset for rotated exterior tick labels.</summary>
    private const float RotatedExteriorLabelOffset = 15;

    /// <summary>The offset for rotated interior tick labels.</summary>
    private const float RotatedInteriorLabelOffset = 10;

    /// <summary>The left margin for isoline labels.</summary>
    private const float LeftLabelMargin = 50;

    /// <summary>The bottom margin for isoline labels.</summary>
    private const float BottomLabelMargin = 40;

    /// <summary>The most automatic isolines to draw, which protects against ticks that are very close together.</summary>
    private const int MaximumAutomaticLines = 500;

    /// <summary>The decimal places used for automatic tick labels.</summary>
    private const int DefaultTickLabelDecimalPlaces = 3;

    /// <summary>Gets the mutable list of manually specified isoline positions and labels.</summary>
    [SuppressMessage("Design", "SST1414", Justification = "Naming the tuple elements changes the existing public tuple type.")]
    [SuppressMessage("Design", "SST2322", Justification = "The public mutable list is the existing API for configuring manual isolines.")]
    public List<(double, string)> ManualPositions { get; } = [];

    /// <summary>Gets or sets the style used to render tick labels.</summary>
    public LabelStyle TickLabelStyle { get; set; } = new();

    /// <summary>Gets or sets the formatter used to convert automatic tick positions to labels.</summary>
    public Func<double, string> TickLabelFormatter { get; set; } = DefaultTickFormatter;

    /// <summary>Gets or sets whether this plottable is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position isolines.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend items for this plottable. Isolines do not produce legend items.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.None;

    /// <summary>Gets or sets whether tick labels are rotated to follow the isolines.</summary>
    public bool RotateLabels { get; set; } = true;

    /// <summary>Gets or sets whether tick labels are placed outside the plot area.</summary>
    public bool ExteriorTickLabels { get; set; }

    /// <summary>Gets or sets the line style used to render isolines.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = 1, Color = Colors.Black.WithAlpha(DefaultLineAlpha), Pattern = LinePattern.DenselyDashed, };

    /// <summary>Gets or sets the isoline width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the isoline pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the isoline color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Formats an automatic tick label by rounding the intercept to three decimal places.</summary>
    /// <param name="interceptY">The Y-intercept to format.</param>
    /// <returns>The rounded intercept using the current culture.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string DefaultTickFormatter(double interceptY) => (Math.Round(interceptY, DefaultTickLabelDecimalPlaces) + 0D).ToString(); // Adding zero turns "-0" into "0".

    /// <summary>Gets the axis limits required by this plottable. Isolines do not impose limits.</summary>
    /// <returns>No axis limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

    /// <summary>Renders the isolines and their labels.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        var lines = GetLines();
        if (lines.Count == 0)
        {
            return;
        }

        RenderLines(rp, rp.Paint, lines);

        rp.CanvasState.DisableClipping();
        if (RotateLabels)
        {
            RenderLabelsRotated(rp, rp.Paint, lines);
        }
        else
        {
            RenderLabelsFixed(rp, rp.Paint, lines);
        }
    }

    /// <summary>Finds every evenly spaced line that crosses a view. A line rises by one for each step to the right.</summary>
    /// <param name="rangeX">The horizontal view.</param>
    /// <param name="rangeY">The vertical view.</param>
    /// <param name="anchor">Where one of the lines crosses the vertical axis.</param>
    /// <param name="spacing">The distance between lines. There are no lines unless it is positive.</param>
    /// <returns>Where each line crosses the vertical axis, from the lowest up.</returns>
    internal static List<double> GetIntercepts(in CoordinateRange rangeX, in CoordinateRange rangeY, double anchor, double spacing)
    {
        List<double> intercepts = [];
        if (!(spacing > 0))
        {
            return intercepts;
        }

        var highest = rangeY.Max - rangeX.Min;
        var first = anchor + (Math.Ceiling((rangeY.Min - rangeX.Max - anchor) / spacing) * spacing);
        for (var i = 0; i < MaximumAutomaticLines && first + (i * spacing) <= highest; i++)
        {
            intercepts.Add(first + (i * spacing));
        }

        return intercepts;
    }

    /// <summary>Renders each isoline using the configured line style.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="lines">The isolines to render.</param>
    private void RenderLines(RenderPack rp, Paint paint, List<IsoLine> lines)
    {
        LineStyle.ApplyToPaint(paint);
        foreach (var isoLine in lines)
        {
            LineStyle.Render(rp.Canvas, isoLine.Line, paint);
        }
    }

    /// <summary>Renders labels without rotating them to follow the isolines.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="lines">The isolines to label.</param>
    private void RenderLabelsFixed(RenderPack rp, Paint paint, List<IsoLine> lines)
    {
        foreach (var isoLine in lines)
        {
            var topEdge = isoLine.Line.Pixel2.X < rp.DataRect.Right;
            SetFixedLabelAlignment(topEdge);
            RenderLabel(rp, paint, isoLine, GetFixedLabelPosition(rp, isoLine.Line, topEdge), rotate: false);
        }
    }

    /// <summary>Calculates the position of a fixed-orientation label.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="line">The isoline to label.</param>
    /// <param name="topEdge">Whether the isoline intersects the top edge.</param>
    /// <returns>The label position.</returns>
    private Pixel GetFixedLabelPosition(RenderPack rp, PixelLine line, bool topEdge)
    {
        if (ExteriorTickLabels)
        {
            return topEdge
                ? new(line.Pixel2.X, line.Pixel2.Y - FixedLabelPadding)
                : new(rp.DataRect.Right + FixedLabelPadding, line.Y(rp.DataRect.Right));
        }

        return topEdge
            ? new(line.Pixel2.X, line.Pixel2.Y + FixedLabelPadding)
            : new(rp.DataRect.Right - FixedLabelPadding, line.Y(rp.DataRect.Right));
    }

    /// <summary>Sets label alignment based on its edge and exterior-label setting.</summary>
    /// <param name="topEdge">Whether the isoline intersects the top edge.</param>
    private void SetFixedLabelAlignment(bool topEdge)
    {
        if (ExteriorTickLabels)
        {
            TickLabelStyle.Alignment = topEdge ? Alignment.LowerCenter : Alignment.MiddleLeft;
            return;
        }

        TickLabelStyle.Alignment = topEdge ? Alignment.UpperCenter : Alignment.MiddleRight;
    }

    /// <summary>Renders labels rotated to follow their isolines.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="lines">The isolines to label.</param>
    private void RenderLabelsRotated(RenderPack rp, Paint paint, List<IsoLine> lines)
    {
        foreach (var isoLine in lines)
        {
            if (TryGetRotatedLabelPosition(rp, isoLine.Line, isoLine.Line.Pixel2.X < rp.DataRect.Right, out var position))
            {
                RenderLabel(rp, paint, isoLine, position, rotate: true);
            }
        }
    }

    /// <summary>Calculates a rotated label position and determines whether it is visible.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="line">The isoline to label.</param>
    /// <param name="topEdge">Whether the isoline intersects the top edge.</param>
    /// <param name="position">The calculated label position.</param>
    /// <returns><see langword="true"/> when the label should be rendered.</returns>
    private bool TryGetRotatedLabelPosition(RenderPack rp, PixelLine line, bool topEdge, out Pixel position)
    {
        if (ExteriorTickLabels)
        {
            position = topEdge
                ? new(line.Pixel2.X + RotatedExteriorLabelOffset, line.Pixel2.Y - RotatedExteriorLabelOffset)
                : new(rp.DataRect.Right + RotatedInteriorLabelOffset, line.Y(rp.DataRect.Right) - RotatedInteriorLabelOffset);
            TickLabelStyle.Alignment = Alignment.MiddleLeft;
        }
        else
        {
            position = topEdge
                ? new(line.Pixel2.X, line.Pixel2.Y + FixedLabelPadding)
                : new(rp.DataRect.Right - RotatedInteriorLabelOffset, line.Y(rp.DataRect.Right) + RotatedInteriorLabelOffset);
            TickLabelStyle.Alignment = Alignment.UpperRight;

            if ((topEdge && position.X < rp.DataRect.Left + LeftLabelMargin)
                || (!topEdge && position.Y > rp.DataRect.Bottom - BottomLabelMargin))
            {
                return false;
            }
        }

        return position.Y <= rp.DataRect.Bottom && position.X >= rp.DataRect.Left;
    }

    /// <summary>Sets up and renders a label for one isoline.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    /// <param name="isoLine">The isoline to label.</param>
    /// <param name="position">The label position.</param>
    /// <param name="rotate">Whether the label should follow the isoline angle.</param>
    private void RenderLabel(RenderPack rp, Paint paint, in IsoLine isoLine, Pixel position, bool rotate)
    {
        TickLabelStyle.Text = isoLine.Label ?? TickLabelFormatter(isoLine.Intercept);
        if (rotate)
        {
            TickLabelStyle.Rotation = isoLine.Line.SlopeDegrees;
        }

        TickLabelStyle.Render(rp.Canvas, position, paint);
    }

    /// <summary>Creates the lines that cross the view.</summary>
    /// <returns>The manual lines, or automatic ones when there are none.</returns>
    private List<IsoLine> GetLines()
    {
        List<IsoLine> lines = [];
        var rangeX = Axes.XAxis.GetRange().Rectified();
        var rangeY = Axes.YAxis.GetRange().Rectified();
        foreach (var (intercept, label) in ManualPositions)
        {
            AddLine(lines, rangeX, rangeY, intercept, label);
        }

        if (ManualPositions.Count > 0)
        {
            return lines;
        }

        foreach (var intercept in GetAutomaticIntercepts(rangeX, rangeY))
        {
            AddLine(lines, rangeX, rangeY, intercept, label: null);
        }

        return lines;
    }

    /// <summary>Spaces lines like the major ticks of the longer axis.</summary>
    /// <param name="rangeX">The horizontal view.</param>
    /// <param name="rangeY">The vertical view.</param>
    /// <returns>Where each line crosses the vertical axis.</returns>
    private List<double> GetAutomaticIntercepts(in CoordinateRange rangeX, in CoordinateRange rangeY)
    {
        var isWider = rangeX.Span > rangeY.Span;
        IAxis axis = isWider ? Axes.XAxis : Axes.YAxis;
        var previous = double.NaN;
        var last = double.NaN;
        foreach (var tick in axis.TickGenerator.Ticks)
        {
            if (tick.IsMajor)
            {
                (previous, last) = (last, tick.Position);
            }
        }

        // A line that crosses the horizontal axis at a tick crosses the vertical axis at its opposite.
        return GetIntercepts(rangeX, rangeY, isWider ? -last : last, Math.Abs(last - previous));
    }

    /// <summary>Adds a line, unless it misses the view.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="rangeX">The horizontal view.</param>
    /// <param name="rangeY">The vertical view.</param>
    /// <param name="intercept">Where the line crosses the vertical axis.</param>
    /// <param name="label">The label, or <see langword="null"/> to format the intercept.</param>
    private void AddLine(List<IsoLine> lines, in CoordinateRange rangeX, in CoordinateRange rangeY, double intercept, string? label)
    {
        var start = Math.Max(rangeX.Min, rangeY.Min - intercept);
        var end = Math.Min(rangeX.Max, rangeY.Max - intercept);
        if (start < end)
        {
            lines.Add(new(Axes.GetPixelLine(new(start, start + intercept, end, end + intercept)), intercept, label));
        }
    }

    /// <summary>A line and its label.</summary>
    /// <param name="Line">The line, which ends at the right.</param>
    /// <param name="Intercept">Where the line crosses the vertical axis.</param>
    /// <param name="Label">The label, or <see langword="null"/> to format the intercept.</param>
    private readonly record struct IsoLine(PixelLine Line, double Intercept, string? Label);
}
