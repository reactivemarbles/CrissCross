// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Lets users edit a selected color through its red, green, blue, and opacity channels.</summary>
[TemplatePart(Name = HexPart, Type = typeof(NativeTextBox))]
[TemplateVisualState(Name = AlphaVisibleState, GroupName = "AlphaStates")]
[TemplateVisualState(Name = AlphaHiddenState, GroupName = "AlphaStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ColorPicker : Control
{
    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(ColorPicker),
        new(Colors.Black, static (d, e) => ((ColorPicker)d).OnSelectedColorChanged((Color)e.NewValue)));

    /// <summary>Property for <see cref="ShowAlpha"/>.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(ColorPicker),
        new(true, static (d, _) => ((ColorPicker)d).OnShowAlphaChanged()));

    /// <summary>Property for <see cref="A"/>.</summary>
    public static readonly DependencyProperty AProperty = DependencyProperty.Register(
        nameof(A),
        typeof(double),
        typeof(ColorPicker),
        new((double)byte.MaxValue, OnChannelChanged));

    /// <summary>Property for <see cref="R"/>.</summary>
    public static readonly DependencyProperty RProperty = DependencyProperty.Register(
        nameof(R),
        typeof(double),
        typeof(ColorPicker),
        new(0D, OnChannelChanged));

    /// <summary>Property for <see cref="G"/>.</summary>
    public static readonly DependencyProperty GProperty = DependencyProperty.Register(
        nameof(G),
        typeof(double),
        typeof(ColorPicker),
        new(0D, OnChannelChanged));

    /// <summary>Property for <see cref="B"/>.</summary>
    public static readonly DependencyProperty BProperty = DependencyProperty.Register(
        nameof(B),
        typeof(double),
        typeof(ColorPicker),
        new(0D, OnChannelChanged));

    /// <summary>The name of the hexadecimal text box in the template.</summary>
    private const string HexPart = "PART_Hex";

    /// <summary>The state that shows the opacity.</summary>
    private const string AlphaVisibleState = "AlphaVisible";

    /// <summary>The state that hides the opacity.</summary>
    private const string AlphaHiddenState = "AlphaHidden";

    /// <summary>Connects the hexadecimal text and the color.</summary>
    private readonly HexTextEditor _hex;

    /// <summary>Stops the copies between the properties and the parts from repeating.</summary>
    private readonly ChangeGate _update = new();

    /// <summary>Initializes a new instance of the <see cref="ColorPicker"/> class.</summary>
    public ColorPicker()
    {
        DefaultStyleKey = typeof(ColorPicker);
        _hex = new(color => SelectedColor = color, isLive: true);
    }

    /// <summary>Gets or sets the color built from the picker's channels. The default is black.</summary>
    /// <value>The selected color. Setting it updates all four channels.</value>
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
        set => SetValue(AProperty, ClampChannel(value));
    }

    /// <summary>Gets or sets the red channel from 0 to 255. The default is 0.</summary>
    /// <remarks>Values outside the range are clamped. The picker rounds the channel when building the selected color.</remarks>
    public double R
    {
        get => (double)GetValue(RProperty);
        set => SetValue(RProperty, ClampChannel(value));
    }

    /// <summary>Gets or sets the green channel from 0 to 255. The default is 0.</summary>
    /// <remarks>Values outside the range are clamped. The picker rounds the channel when building the selected color.</remarks>
    public double G
    {
        get => (double)GetValue(GProperty);
        set => SetValue(GProperty, ClampChannel(value));
    }

    /// <summary>Gets or sets the blue channel from 0 to 255. The default is 0.</summary>
    /// <remarks>Values outside the range are clamped. The picker rounds the channel when building the selected color.</remarks>
    public double B
    {
        get => (double)GetValue(BProperty);
        set => SetValue(BProperty, ClampChannel(value));
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Limits a channel to its range without rounding it.</summary>
    /// <param name="value">The proposed channel value.</param>
    /// <returns>The value from 0 to 255. A value that is not a number becomes 0.</returns>
    internal static double ClampChannel(double value) => double.IsNaN(value) ? 0D : Math.Clamp(value, byte.MinValue, byte.MaxValue);

    /// <summary>Builds a color from channels.</summary>
    /// <param name="a">The opacity from 0 to 255.</param>
    /// <param name="r">The red channel from 0 to 255.</param>
    /// <param name="g">The green channel from 0 to 255.</param>
    /// <param name="b">The blue channel from 0 to 255.</param>
    /// <returns>The color with rounded channels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color BuildColor(double a, double r, double g, double b) =>
        Color.FromArgb((byte)Math.Round(a), (byte)Math.Round(r), (byte)Math.Round(g), (byte)Math.Round(b));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _hex.Attach(GetTemplateChild(HexPart) as NativeTextBox, SelectedColor, ShowAlpha);
        UpdateAlphaState();
    }

    /// <summary>Keeps a channel in range, and then builds the selected color from all channels.</summary>
    /// <param name="d">The picker whose channel changed.</param>
    /// <param name="e">The changed channel and its new value.</param>
    private static void OnChannelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var picker = (ColorPicker)d;
        var value = (double)e.NewValue;
        var channel = ClampChannel(value);
        if (channel < value || channel > value || double.IsNaN(value))
        {
            // The corrected value arrives here again.
            picker.SetValue(e.Property, channel);
            return;
        }

        picker.OnChannelsChanged();
    }

    /// <summary>Copies a new selected color into the individual channels without rebuilding the color.</summary>
    /// <param name="color">The new color.</param>
    private void OnSelectedColorChanged(Color color)
    {
        _hex.Update(color, ShowAlpha);
        if (!_update.TryEnter())
        {
            return;
        }

        try
        {
            A = color.A;
            R = color.R;
            G = color.G;
            B = color.B;
        }
        finally
        {
            _update.Exit();
        }
    }

    /// <summary>Builds the selected color from the rounded channel values without writing back to the channels.</summary>
    private void OnChannelsChanged()
    {
        if (!_update.TryEnter())
        {
            return;
        }

        try
        {
            SelectedColor = BuildColor(A, R, G, B);
        }
        finally
        {
            _update.Exit();
        }
    }

    /// <summary>Shows or hides the opacity in the sliders and in the hexadecimal text.</summary>
    private void OnShowAlphaChanged()
    {
        _hex.Update(SelectedColor, ShowAlpha);
        UpdateAlphaState();
    }

    /// <summary>Shows or hides the opacity slider.</summary>
    private void UpdateAlphaState() =>
        _ = VisualStateManager.GoToState(this, ShowAlpha ? AlphaVisibleState : AlphaHiddenState, false);
}
