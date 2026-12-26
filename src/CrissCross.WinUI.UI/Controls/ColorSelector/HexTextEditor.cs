// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Lets a text box show and edit a color as hexadecimal text.</summary>
internal sealed class HexTextEditor
{
    /// <summary>The number of digits in a color without opacity.</summary>
    private const int RgbLength = 6;

    /// <summary>The number of digits in a color with opacity.</summary>
    private const int ArgbLength = 8;

    /// <summary>Converts between the color and the text.</summary>
    private readonly Converters.ColorToHexConverter _converter = new();

    /// <summary>Receives each color that the user types.</summary>
    private readonly Action<Color> _apply;

    /// <summary>Whether a complete color applies while the user types.</summary>
    private readonly bool _isLive;

    /// <summary>The text box in the current template.</summary>
    private NativeTextBox? _textBox;

    /// <summary>The color to show.</summary>
    private Color _color;

    /// <summary>Whether the user is typing the color, so that the text must stay as it is.</summary>
    private bool _isTyping;

    /// <summary>Initializes a new instance of the <see cref="HexTextEditor"/> class.</summary>
    /// <param name="apply">Receives each color that the user types.</param>
    /// <param name="isLive">Whether a complete color applies while the user types. If not, it applies when focus leaves.</param>
    internal HexTextEditor(Action<Color> apply, bool isLive)
    {
        _apply = apply;
        _isLive = isLive;
    }

    /// <summary>Decides whether typed text is already a whole color.</summary>
    /// <param name="text">The typed text.</param>
    /// <param name="showAlpha">Whether the text can include the opacity.</param>
    /// <returns><see langword="true"/> for six digits, and for eight digits with opacity. Short forms can still grow.</returns>
    internal static bool IsComplete(string text, bool showAlpha)
    {
        var length = Converters.ColorToHexConverter.KeepHexDigits(text).Length;
        return length == RgbLength || (showAlpha && length == ArgbLength);
    }

    /// <summary>Uses the text box of a new template.</summary>
    /// <param name="textBox">The text box, or <see langword="null"/> when the template has none.</param>
    /// <param name="color">The color to show.</param>
    /// <param name="showAlpha">Whether the text includes the opacity.</param>
    internal void Attach(NativeTextBox? textBox, Color color, bool showAlpha)
    {
        if (_textBox is not null)
        {
            _textBox.LostFocus -= OnLostFocus;
            _textBox.TextChanged -= OnTextChanged;
        }

        _textBox = textBox;
        if (textBox is not null)
        {
            textBox.LostFocus += OnLostFocus;
            textBox.TextChanged += OnTextChanged;
        }

        Update(color, showAlpha);
    }

    /// <summary>Shows a color.</summary>
    /// <param name="color">The color.</param>
    /// <param name="showAlpha">Whether the text includes the opacity.</param>
    internal void Update(Color color, bool showAlpha)
    {
        _color = color;
        _converter.ShowAlpha = showAlpha;
        ShowColor();
    }

    /// <summary>Writes the color to the text box, unless the user is typing it.</summary>
    private void ShowColor()
    {
        if (_textBox is null || _isTyping)
        {
            return;
        }

        var text = (string)_converter.Convert(_color, typeof(string), string.Empty, string.Empty);
        if (_textBox.Text == text)
        {
            return;
        }

        _textBox.Text = text;
    }

    /// <summary>Applies the text when it is a color.</summary>
    private void Apply()
    {
        if (_textBox is null
            || _converter.ConvertBack(_textBox.Text, typeof(Color), string.Empty, string.Empty) is not Color color
            || color == _color)
        {
            return;
        }

        _color = color;
        _apply(color);
    }

    /// <summary>Applies a complete color while the user types.</summary>
    /// <param name="sender">The text box.</param>
    /// <param name="e">The change data. The handler does not use it.</param>
    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_isLive
            || _textBox is null
            || _textBox.FocusState == FocusState.Unfocused
            || !IsComplete(_textBox.Text, _converter.ShowAlpha))
        {
            return;
        }

        _isTyping = true;
        try
        {
            Apply();
        }
        finally
        {
            _isTyping = false;
        }
    }

    /// <summary>Applies the text, and then shows the resulting color in its normal form.</summary>
    /// <param name="sender">The text box.</param>
    /// <param name="e">The focus data. The handler does not use it.</param>
    private void OnLostFocus(object sender, RoutedEventArgs e)
    {
        Apply();
        ShowColor();
    }
}
