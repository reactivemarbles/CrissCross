// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A text box for entering color values, such as hex codes, that stays in step with its <see cref="Color"/> property.</summary>
[System.Diagnostics.DebuggerDisplay("HexColorTextBox: {Color}")]
public class HexColorTextBox : TextBox
{
    /// <summary>Identifies the <see cref="Color"/> styled property. The default value is red.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<HexColorTextBox, Color>(nameof(Color), Colors.Red);

    /// <summary>Set to 1 while the text or color is being copied, so that the copy does not trigger itself. Otherwise 0.</summary>
    private int _updating;

    /// <summary>Initializes static members of the <see cref="HexColorTextBox"/> class. It links changes between the color and the text.</summary>
    static HexColorTextBox()
    {
        _ = ColorProperty.Changed.AddClassHandler<HexColorTextBox>(static (x, e) => x.OnColorChanged(e));
        _ = TextProperty.Changed.AddClassHandler<HexColorTextBox>(static (x, e) => x.OnTextChanged(e));
    }

    /// <summary>Initializes a new instance of the <see cref="HexColorTextBox"/> class. The text starts as <c>#FF0000</c>, which is red.</summary>
    public HexColorTextBox() => Text = "#FF0000";

    /// <summary>Gets or sets the color. Setting it replaces the text with the color's string form. Valid color text sets it; other text leaves it unchanged.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Writes a new color into the text box.</summary>
    /// <param name="e">The change data, whose new value is the new color.</param>
    private void OnColorChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (Interlocked.Exchange(ref _updating, 1) != 0)
        {
            return;
        }

        try
        {
            var color = (Color)e.NewValue!;
            Text = color.ToString();
        }
        finally
        {
            Volatile.Write(ref _updating, 0);
        }
    }

    /// <summary>Sets the color from new text when the text can be read as a color.</summary>
    /// <param name="e">The change data, whose new value is the new text. Empty or unreadable text is ignored.</param>
    private void OnTextChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (Interlocked.Exchange(ref _updating, 1) != 0)
        {
            return;
        }

        try
        {
            var text = (string?)e.NewValue;
            if (!string.IsNullOrEmpty(text) && Color.TryParse(text, out var color))
            {
                Color = color;
            }
        }
        finally
        {
            Volatile.Write(ref _updating, 0);
        }
    }
}
