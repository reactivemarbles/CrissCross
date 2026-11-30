// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Lets users edit a color by changing its alpha, red, green and blue channels.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ColorPicker : Control
{
    /// <summary>Identifies the <see cref="SelectedColor"/> dependency property.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(ColorPicker),
        new FrameworkPropertyMetadata(
            Colors.Black,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnSelectedColorChanged));

    /// <summary>Identifies the <see cref="ShowAlpha"/> dependency property.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(ColorPicker),
        new(true));

    /// <summary>Identifies the <see cref="A"/> dependency property.</summary>
    public static readonly DependencyProperty AProperty = DependencyProperty.Register(
        nameof(A),
        typeof(double),
        typeof(ColorPicker),
        new FrameworkPropertyMetadata(
            MaximumColorChannelValue,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnChannelChanged,
            static (_, baseValue) => CoerceChannel(baseValue)));

    /// <summary>Identifies the <see cref="R"/> dependency property.</summary>
    public static readonly DependencyProperty RProperty = DependencyProperty.Register(
        nameof(R),
        typeof(double),
        typeof(ColorPicker),
        new FrameworkPropertyMetadata(
            0D,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnChannelChanged,
            static (_, baseValue) => CoerceChannel(baseValue)));

    /// <summary>Identifies the <see cref="G"/> dependency property.</summary>
    public static readonly DependencyProperty GProperty = DependencyProperty.Register(
        nameof(G),
        typeof(double),
        typeof(ColorPicker),
        new FrameworkPropertyMetadata(
            0D,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnChannelChanged,
            static (_, baseValue) => CoerceChannel(baseValue)));

    /// <summary>Identifies the <see cref="B"/> dependency property.</summary>
    public static readonly DependencyProperty BProperty = DependencyProperty.Register(
        nameof(B),
        typeof(double),
        typeof(ColorPicker),
        new FrameworkPropertyMetadata(
            0D,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnChannelChanged,
            static (_, baseValue) => CoerceChannel(baseValue)));

    /// <summary>The maximum value for an ARGB byte channel.</summary>
    private const double MaximumColorChannelValue = byte.MaxValue;

    /// <summary>Prevents color and channel updates from calling each other during a sync.</summary>
    private bool _updating;

    /// <summary>Initializes static members of the <see cref="ColorPicker"/> class.</summary>
    static ColorPicker() => DefaultStyleKeyProperty.OverrideMetadata(
            typeof(ColorPicker),
            new FrameworkPropertyMetadata(typeof(ColorPicker)));

    /// <summary>Gets or sets the selected color. The default is black.</summary>
    /// <remarks>Changing this value updates each channel. Bindings to this property are two-way by default.</remarks>
    public Color SelectedColor
    {
        get => (Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether users can see and edit the alpha channel. The default is true.</summary>
    public bool ShowAlpha
    {
        get => (bool)GetValue(ShowAlphaProperty);
        set => SetValue(ShowAlphaProperty, value);
    }

    /// <summary>Gets or sets opacity from 0 (transparent) to 255 (opaque). The default is 255.</summary>
    /// <remarks>Values outside the range are clamped. The picker rounds the channel when building the selected color.</remarks>
    public double A
    {
        get => (double)GetValue(AProperty);
        set => SetValue(AProperty, CoerceByteRange(value));
    }

    /// <summary>Gets or sets the red channel from 0 to 255. The default is 0.</summary>
    /// <remarks>Values outside the range are clamped. The picker rounds the channel when building the selected color.</remarks>
    public double R
    {
        get => (double)GetValue(RProperty);
        set => SetValue(RProperty, CoerceByteRange(value));
    }

    /// <summary>Gets or sets the green channel from 0 to 255. The default is 0.</summary>
    /// <remarks>Values outside the range are clamped. The picker rounds the channel when building the selected color.</remarks>
    public double G
    {
        get => (double)GetValue(GProperty);
        set => SetValue(GProperty, CoerceByteRange(value));
    }

    /// <summary>Gets or sets the blue channel from 0 to 255. The default is 0.</summary>
    /// <remarks>Values outside the range are clamped. The picker rounds the channel when building the selected color.</remarks>
    public double B
    {
        get => (double)GetValue(BProperty);
        set => SetValue(BProperty, CoerceByteRange(value));
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Copies a new selected color into the individual channels without rebuilding the color.</summary>
    /// <param name="d">The picker whose selected color changed.</param>
    /// <param name="e">The property change containing the new color.</param>
    private static void OnSelectedColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ColorPicker cp)
        {
            return;
        }

        if (cp._updating)
        {
            return;
        }

        var c = (Color)e.NewValue;
        try
        {
            cp._updating = true;
            cp.A = c.A;
            cp.R = c.R;
            cp.G = c.G;
            cp.B = c.B;
        }
        finally
        {
            cp._updating = false;
        }
    }

    /// <summary>Builds the selected color from the rounded channel values without writing back to the channels.</summary>
    /// <param name="d">The picker whose channel changed.</param>
    /// <param name="e">The property change. The callback reads all four channels from the picker.</param>
    private static void OnChannelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not ColorPicker cp)
        {
            return;
        }

        if (cp._updating)
        {
            return;
        }

        var a = (byte)Math.Round(cp.A);
        var r = (byte)Math.Round(cp.R);
        var g = (byte)Math.Round(cp.G);
        var b = (byte)Math.Round(cp.B);

        try
        {
            cp._updating = true;
            cp.SelectedColor = Color.FromArgb(a, r, g, b);
        }
        finally
        {
            cp._updating = false;
        }
    }

    /// <summary>Clamps a dependency property value to the range of one color channel.</summary>
    /// <param name="baseValue">The proposed channel value as a boxed double.</param>
    /// <returns>The channel value limited to 0 through 255.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double CoerceChannel(object baseValue) => CoerceByteRange((double)baseValue);

    /// <summary>Limits values below 0 or above 255 without rounding values in range.</summary>
    /// <param name="value">The proposed channel value.</param>
    /// <returns>0 for values below the range, 255 for values above it, or the input otherwise.</returns>
    private static double CoerceByteRange(double value)
    {
        if (value < 0)
        {
            return 0;
        }

        return value > MaximumColorChannelValue ? MaximumColorChannelValue : value;
    }
}
