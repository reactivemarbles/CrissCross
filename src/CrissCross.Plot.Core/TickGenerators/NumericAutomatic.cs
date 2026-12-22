// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>Generates numeric ticks with automatically selected spacing.</summary>
[System.Diagnostics.DebuggerDisplay("NumericAutomatic: {Ticks}")]
public class NumericAutomatic : ITickGenerator
{
    /// <summary>Gets or sets gets the calculator used to choose decimal tick spacing.</summary>
    public DecimalTickSpacingCalculator TickSpacingCalculator { get; set; } = new();

    /// <summary>Gets or sets the requested tick count, when specified.</summary>
    public int? TargetTickCount { get; set; }

    /// <summary>Gets or sets the generated ticks.</summary>
    public Tick[] Ticks { get; set; } = [];

    /// <summary>Gets or sets the maximum number of ticks.</summary>
    public int MaxTickCount
    {
        get => TickSpacingCalculator.MaximumTickCount;
        set => TickSpacingCalculator.MaximumTickCount = value;
    }

    /// <summary>Gets or sets whether to retain only integer positions.</summary>
    public bool IntegerTicksOnly { get; set; }

    /// <summary>Gets or sets the formatter used for major tick labels.</summary>
    public Func<double, string> LabelFormatter { get; set; } = LabelFormatters.Numeric;

    /// <summary>Gets or sets the generator used to create minor ticks.</summary>
    public IMinorTickGenerator MinorTickGenerator { get; set; } = new EvenlySpacedMinorTickGenerator(Defaults.MinorTickCount);

    /// <summary>Gets or sets the minimum spacing between tick labels in pixels.</summary>
    public float MinimumTickSpacing { get; set; }

    /// <summary>Gets or sets the density multiplier used when estimating label width.</summary>
    public double TickDensity { get; set; } = 1.0; // TODO: consider adding logic to make this a fraction of the width in pixels

    /// <summary>Regenerates ticks for the specified range and axis presentation.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="size">The axis size.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
    {
        const int EstimatedTickLabelHeight = 12;

        Ticks = GenerateTicks(range, edge, size, new(EstimatedTickLabelHeight), paint, labelStyle);
    }

    /// <summary>Determines whether a position is close enough to an integer to keep when only integers are wanted.</summary>
    /// <param name="position">The tick position.</param>
    /// <returns><see langword="true"/> when the position counts as an integer.</returns>
    private static bool IsInteger(double position)
    {
        const double IntegerPositionTolerance = 0.01;

        return Math.Abs(position - (int)position) < IntegerPositionTolerance;
    }

    /// <summary>Generates major tick positions and labels, retrying if labels exceed their estimated width.</summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="axisLength">The axis length in pixels.</param>
    /// <param name="maxLabelLength">The estimated maximum label length.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    /// <param name="depth">The current recalculation depth.</param>
    /// <returns>The generated major and minor ticks.</returns>
    private Tick[] GenerateTicks(in CoordinateRange range, Edge edge, PixelLength axisLength, PixelLength maxLabelLength, Paint paint, LabelStyle labelStyle, int depth = 0)
    {
        const int MaximumRecalculationDepth = 3;

        if (depth > MaximumRecalculationDepth)
        {
            Debug.WriteLine($"Warning: Tick recursion depth = {depth}");
        }

        var labelWidth = Math.Max(MinimumTickSpacing, maxLabelLength.Length * (1 / (float)TickDensity));

        if (TargetTickCount.HasValue)
        {
            labelWidth = axisLength.Length / (TargetTickCount.Value + 1);
        }

        var majorTickPositions = TickSpacingCalculator.GenerateTickPositions(range, axisLength, labelWidth);
        var majorTickLabels = new string[majorTickPositions.Length];
        for (int i = 0; i < majorTickPositions.Length; i++)
        {
            majorTickLabels[i] = LabelFormatter(majorTickPositions[i]);
        }

        (string largestText, PixelLength actualMaxLength) = edge.IsVertical()
            ? labelStyle.MeasureHighestString(majorTickLabels, paint)
            : labelStyle.MeasureWidestString(majorTickLabels, paint);

        return actualMaxLength.Length > maxLabelLength.Length
            ? GenerateTicks(range, edge, axisLength, actualMaxLength, paint, labelStyle, depth + 1)
            : GenerateFinalTicks(majorTickPositions, majorTickLabels, range);
    }

    /// <summary>Creates the visible major and minor ticks from their positions and labels.</summary>
    /// <param name="positions">The major tick positions.</param>
    /// <param name="labels">The corresponding major tick labels.</param>
    /// <param name="visibleRange">The visible coordinate range.</param>
    /// <returns>The ordered major and minor ticks.</returns>
    private Tick[] GenerateFinalTicks(double[] positions, string[] labels, in CoordinateRange visibleRange)
    {
        var retainedPositions = IntegerTicksOnly ? Array.FindAll(positions, IsInteger) : positions;
        var minorPositions = MinorTickGenerator.GetMinorTicks(retainedPositions, visibleRange);
        var minorCount = minorPositions is ICollection<double> collection ? collection.Count : 0;
        List<Tick> ticks = [with(capacity: positions.Length + minorCount)];
        for (int i = 0; i < positions.Length; i++)
        {
            var position = positions[i];
            if (visibleRange.Contains(position) && (!IntegerTicksOnly || IsInteger(position)))
            {
                ticks.Add(Tick.Major(position, labels[i]));
            }
        }

        foreach (var minorPosition in minorPositions)
        {
            if (visibleRange.Contains(minorPosition))
            {
                ticks.Add(Tick.Minor(minorPosition));
            }
        }

        return [.. ticks];
    }

    /// <summary>Stores defaults used by this tick generator.</summary>
    private static class Defaults
    {
        /// <summary>The default number of minor divisions between major ticks.</summary>
        public const int MinorTickCount = 5;
    }
}
