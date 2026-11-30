// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Represents a labeled, colored slice in a pie chart.</summary>
[System.Diagnostics.DebuggerDisplay("PieSlice: {Label}")]
public class PieSlice : LabelStyleProperties, IHasLegendText, IHasLabel
{
    /// <summary>Initializes a new instance of the <see cref="PieSlice"/> class. The value is zero, the color is the default color and the label is empty.</summary>
    public PieSlice()
        : this(default, default, string.Empty)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PieSlice"/> class. The label is empty.</summary>
    /// <param name="value">The amount that the slice represents.</param>
    /// <param name="color">The slice fill color.</param>
    public PieSlice(double value, Color color)
        : this(value, color, string.Empty)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PieSlice"/> class. It sets the value, fill color and label.</summary>
    /// <param name="value">The amount that the slice represents.</param>
    /// <param name="color">The slice fill color.</param>
    /// <param name="label">The slice label.</param>
    public PieSlice(double value, Color color, string label)
    {
        Value = value;
        Fill.Color = color;
        Label = label;
    }

    /// <summary>Gets or sets the text of the label drawn for the slice. It is stored in <see cref="LabelStyle"/>.</summary>
    public string Label { get => LabelStyle.Text; set => LabelStyle.Text = value; }

    /// <summary>Gets or sets the text shown for the slice in the legend. The default is empty.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount that the slice represents.</summary>
    public double Value { get; set; }

    /// <summary>Gets or sets the slice fill style.</summary>
    public FillStyle Fill { get; set; } = new();

    /// <summary>Gets or sets the text style of the label. By default the label is aligned to its middle center.</summary>
    public sealed override LabelStyle LabelStyle { get; set; } = new() { Alignment = Alignment.MiddleCenter };

    /// <summary>Gets or sets the slice fill color.</summary>
    public Color FillColor { get => Fill.Color; set => Fill.Color = value; }
}
