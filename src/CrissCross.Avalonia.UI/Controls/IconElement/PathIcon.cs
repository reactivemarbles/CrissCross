// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An icon drawn from a vector path. The shape is filled and outlined with the foreground brush.</summary>
[System.Diagnostics.DebuggerDisplay("PathIcon: {Data}")]
public class PathIcon : IconElement
{
    /// <summary>Identifies the <see cref="Data"/> styled property.</summary>
    public static readonly StyledProperty<Geometry?> DataProperty =
        AvaloniaProperty.Register<PathIcon, Geometry?>(nameof(Data));

    /// <summary>
    /// Initializes static members of the <see cref="PathIcon"/> class.
    /// It makes the icon redraw when its data changes.
    /// </summary>
    static PathIcon() => AffectsRender<PathIcon>(DataProperty);

    /// <summary>
    /// Gets or sets the <see cref="Geometry"/> that specifies the shape to draw. The default is null, which draws nothing.
    /// The size of the shape's bounds sets the preferred size of the icon.
    /// </summary>
    public Geometry? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        base.Render(context);

        if (Data is null)
        {
            return;
        }

        var pen = new Pen(Foreground);
        context.DrawGeometry(Foreground, pen, Data);
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize) => (Data?.Bounds.Size) ?? default;
}
