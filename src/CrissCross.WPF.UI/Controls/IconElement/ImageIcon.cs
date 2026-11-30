// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws an icon from an image source.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ImageIcon : IconElement
{
    /// <summary>Property for <see cref="Source"/>.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(ImageSource),
        typeof(ImageIcon),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
            OnSourcePropertyChanged));

    /// <summary>Gets or sets the image drawn inside the icon, or null for an empty icon.</summary>
    public ImageSource? Source
    {
        get => (ImageSource)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Gets or sets the child that draws the source. It is null before the child is created.</summary>
    protected System.Windows.Controls.Image? Image { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Creates the image child and configures it to fill the bounds without stretching out of proportion.</summary>
    /// <returns>The WPF image that renders the icon's source.</returns>
    protected override UIElement InitializeChildren()
    {
        Image = new() { Source = Source, Stretch = Stretch.UniformToFill };

        return Image;
    }

    /// <summary>Updates the image source when the icon's image child exists.</summary>
    /// <param name="d">The icon whose source changed.</param>
    /// <param name="e">The change data that supplies the new source.</param>
    private static void OnSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (ImageIcon)d;
        if (self.Image is null)
        {
            return;
        }

        self.Image.Source = (ImageSource)e.NewValue;
    }
}
