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

/// <summary>Represents an icon that uses a path as its content.</summary>
[System.Diagnostics.DebuggerDisplay("PathIcon: {Data}")]
public class PathIcon : IconElement
{
    /// <summary>Property for <see cref="Data"/>.</summary>
    public static readonly StyledProperty<Geometry?> DataProperty =
        AvaloniaProperty.Register<PathIcon, Geometry?>(nameof(Data));

    /// <summary>Provides the PathIcon member.</summary>
    static PathIcon() => AffectsRender<PathIcon>(DataProperty);

    /// <summary>Gets or sets a <see cref="Geometry"/> that specifies the shape to be drawn.</summary>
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
