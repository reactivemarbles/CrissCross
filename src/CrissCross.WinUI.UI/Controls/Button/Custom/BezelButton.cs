// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button with a raised border of two layers.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class BezelButton : CommonButtonBase
{
    /// <summary>Property for <see cref="GlareOpacityMask"/>.</summary>
    public static readonly DependencyProperty GlareOpacityMaskProperty = DependencyProperty.Register(
        nameof(GlareOpacityMask),
        typeof(Brush),
        typeof(BezelButton),
        new(null));

    /// <summary>Property for <see cref="PressedBrush"/>.</summary>
    public static readonly DependencyProperty PressedBrushProperty = DependencyProperty.Register(
        nameof(PressedBrush),
        typeof(Brush),
        typeof(BezelButton),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="BezelButton"/> class.</summary>
    public BezelButton() => DefaultStyleKey = typeof(BezelButton);

    /// <summary>Gets or sets the mask that controls which parts of the glare are visible.</summary>
    public Brush GlareOpacityMask
    {
        get => (Brush)GetValue(GlareOpacityMaskProperty);
        set => SetValue(GlareOpacityMaskProperty, value);
    }

    /// <summary>Gets or sets the fill shown while the button is pressed.</summary>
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
