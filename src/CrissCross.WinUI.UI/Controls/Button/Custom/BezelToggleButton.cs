// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A toggle button with a raised border of two layers.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class BezelToggleButton : CommonToggleButtonBase
{
    /// <summary>Property for <see cref="GlareOpacityMask"/>.</summary>
    public static readonly DependencyProperty GlareOpacityMaskProperty = DependencyProperty.Register(
        nameof(GlareOpacityMask),
        typeof(Brush),
        typeof(BezelToggleButton),
        new(null));

    /// <summary>Property for <see cref="MinorBackground1"/>.</summary>
    public static readonly DependencyProperty MinorBackground1Property = DependencyProperty.Register(
        nameof(MinorBackground1),
        typeof(Brush),
        typeof(BezelToggleButton),
        new(null));

    /// <summary>Property for <see cref="PressedBrush"/>.</summary>
    public static readonly DependencyProperty PressedBrushProperty = DependencyProperty.Register(
        nameof(PressedBrush),
        typeof(Brush),
        typeof(BezelToggleButton),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Green)));

    /// <summary>Initializes a new instance of the <see cref="BezelToggleButton"/> class.</summary>
    public BezelToggleButton() => DefaultStyleKey = typeof(BezelToggleButton);

    /// <summary>Gets or sets the mask that controls which parts of the glare are visible.</summary>
    public Brush GlareOpacityMask
    {
        get => (Brush)GetValue(GlareOpacityMaskProperty);
        set => SetValue(GlareOpacityMaskProperty, value);
    }

    /// <summary>Gets or sets the fill shown in the indeterminate state.</summary>
    public Brush MinorBackground1
    {
        get => (Brush)GetValue(MinorBackground1Property);
        set => SetValue(MinorBackground1Property, value);
    }

    /// <summary>Gets or sets the fill shown while the button is checked.</summary>
    public Brush PressedBrush
    {
        get => (Brush)GetValue(PressedBrushProperty);
        set => SetValue(PressedBrushProperty, value);
    }

    /// <inheritdoc />
    private protected override bool IsIndicatorInset => true;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
