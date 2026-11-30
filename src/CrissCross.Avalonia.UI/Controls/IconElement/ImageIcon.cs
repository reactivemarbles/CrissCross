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

/// <summary>An icon that shows an image. The image is drawn to fill the bounds of the control.</summary>
[System.Diagnostics.DebuggerDisplay("ImageIcon: {Source}")]
public class ImageIcon : IconElement
{
    /// <summary>Identifies the <see cref="Source"/> styled property.</summary>
    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<ImageIcon, IImage?>(nameof(Source));

    /// <summary>
    /// Initializes static members of the <see cref="ImageIcon"/> class.
    /// It makes the icon redraw when its source changes.
    /// </summary>
    static ImageIcon() => AffectsRender<ImageIcon>(SourceProperty);

    /// <summary>Gets or sets the image to show. The default is null, which draws nothing. The image size sets the preferred size of the icon.</summary>
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        if (context is null || Source is null)
        {
            return;
        }

        base.Render(context);

        var destRect = new Rect(0, 0, Bounds.Width, Bounds.Height);
        context.DrawImage(Source, destRect);
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize) => (Source?.Size) ?? default;
}
