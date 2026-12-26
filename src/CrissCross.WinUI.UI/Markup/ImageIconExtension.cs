// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Creates an <see cref="Controls.ImageIcon"/> in markup.</summary>
[System.Diagnostics.DebuggerDisplay("ImageIconExtension: {Source}")]
[ContentProperty(Name = nameof(Source))]
[MarkupExtensionReturnType(ReturnType = typeof(ImageIcon))]
public partial class ImageIconExtension : MarkupExtension
{
    /// <summary>The default width and height of the icon.</summary>
    private const double DefaultSize = 16D;

    /// <summary>Initializes a new instance of the <see cref="ImageIconExtension"/> class.</summary>
    public ImageIconExtension() { }

    /// <summary>Initializes a new instance of the <see cref="ImageIconExtension"/> class.</summary>
    /// <param name="source">The image to draw.</param>
    public ImageIconExtension(ImageSource source) => Source = source;

    /// <summary>Gets or sets the image to draw.</summary>
    public ImageSource? Source { get; set; }

    /// <summary>Gets or sets the width of the icon.</summary>
    public double Width { get; set; } = DefaultSize;

    /// <summary>Gets or sets the height of the icon.</summary>
    public double Height { get; set; } = DefaultSize;

    /// <inheritdoc/>
    protected override object ProvideValue() => new ImageIcon { Source = Source, Width = Width, Height = Height };
}
