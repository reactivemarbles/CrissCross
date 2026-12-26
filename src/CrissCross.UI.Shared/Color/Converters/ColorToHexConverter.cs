// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Data;
#else
using System.Windows.Data;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Converters;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Converts between a Color and its hexadecimal string representation, with optional alpha support.</summary>
#if CRISSCROSS_WINUI
[System.Diagnostics.DebuggerDisplay("ColorToHexConverter: {ShowAlpha}")]
public partial class ColorToHexConverter : DependencyObject, IValueConverter
#else
[ValueConversion(typeof(Color), typeof(string))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ColorToHexConverter : DependencyObject, IValueConverter
#endif
{
    /// <summary>DependencyProperty to control whether alpha should be included.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(ColorToHexConverter),
        new(
            true,
            static (dependencyObject, _) => ((ColorToHexConverter)dependencyObject).RaiseShowAlphaChange()));

    /// <summary>Provides the red character index in a short RGB color.</summary>
    private const int ShortRgbRedIndex = 0;

    /// <summary>Provides the green character index in a short RGB color.</summary>
    private const int ShortRgbGreenIndex = 1;

    /// <summary>Provides the blue character index in a short RGB color.</summary>
    private const int ShortRgbBlueIndex = 2;

    /// <summary>Provides the alpha character index in a short ARGB color.</summary>
    private const int ShortArgbAlphaIndex = 0;

    /// <summary>Provides the red character index in a short ARGB color.</summary>
    private const int ShortArgbRedIndex = 1;

    /// <summary>Provides the green character index in a short ARGB color.</summary>
    private const int ShortArgbGreenIndex = 2;

    /// <summary>Provides the blue character index in a short ARGB color.</summary>
    private const int ShortArgbBlueIndex = 3;

    /// <summary>Provides the first RGB character index in a color string.</summary>
    private const int RgbStartIndex = 3;

    /// <summary>Provides the character count of a short RGB color.</summary>
    private const int ShortRgbLength = 3;

    /// <summary>Provides the character count of a short ARGB color.</summary>
    private const int ShortArgbLength = 4;

    /// <summary>Provides the character count of a full RGB color.</summary>
    private const int RgbLength = 6;

    /// <summary>Raised when ShowAlpha changes.</summary>
    public event EventHandler? OnShowAlphaChange;

    /// <summary>Gets or sets a value indicating whether the alpha channel should be included.</summary>
    public bool ShowAlpha
    {
        get => (bool)GetValue(ShowAlphaProperty);
        set => SetValue(ShowAlphaProperty, value);
    }

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif

    /// <summary>Convert a Color to a hex string without alpha.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The converted value.</returns>
    /// <exception cref="System.ArgumentNullException">value.</exception>
    public static object ConvertNoAlpha(object value)
    {
        ArgumentExceptionHelper.ThrowIfNull(value);

        var colorText = ((Color)value).ToString();
#if NET8_0_OR_GREATER
        return string.Concat("#".AsSpan(), colorText.AsSpan(RgbStartIndex, RgbLength));
#else
        return $"#{colorText.Substring(RgbStartIndex, RgbLength)}";
#endif
    }

    /// <summary>Convert a hex string (without alpha) to a Color.</summary>
    /// <param name="value">The value.</param>
    /// <returns>
    /// The converted value.
    /// </returns>
    /// <exception cref="System.ArgumentNullException">value.</exception>
    public static object ConvertBackNoAlpha(object value)
    {
        ArgumentExceptionHelper.ThrowIfNull(value);

        var text = (string)value;
        text = KeepHexDigits(text);
        var final = new StringBuilder();

        // short hex
        if (text.Length == ShortRgbLength)
        {
            _ = final
                .Append("#FF")
                .Append(text[ShortRgbRedIndex])
                .Append(text[ShortRgbRedIndex])
                .Append(text[ShortRgbGreenIndex])
                .Append(text[ShortRgbGreenIndex])
                .Append(text[ShortRgbBlueIndex])
                .Append(text[ShortRgbBlueIndex]);
        }

        if (text.Length is ShortArgbLength or > RgbLength)
        {
            return DependencyProperty.UnsetValue;
        }

        if (text.Length != ShortRgbLength)
        {
            // regular hex
            _ = final.Append('#').Append(text);
        }

        try
        {
            #if CRISSCROSS_WINUI
            return Microsoft.UI.Xaml.Markup.XamlBindingHelper.ConvertValue(typeof(Color), final.ToString());
#else
            return ColorConverter.ConvertFromString(final.ToString());
#endif
        }
        catch (Exception)
        {
            return DependencyProperty.UnsetValue;
        }
    }

    /// <summary>Raise the ShowAlpha changed event.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RaiseShowAlphaChange() => OnShowAlphaChange?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc />
#if CRISSCROSS_WINUI
    public object Convert(object value, Type targetType, object parameter, string language)
#else
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
#endif
    {
        if (value is null)
        {
            return DependencyProperty.UnsetValue;
        }

        return !ShowAlpha ? ConvertNoAlpha(value) : ((Color)value).ToString();
    }

    /// <inheritdoc />
#if CRISSCROSS_WINUI
    public object ConvertBack(object value, Type targetType, object parameter, string language)
#else
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
#endif
    {
        if (value is null)
        {
            return DependencyProperty.UnsetValue;
        }

        if (!ShowAlpha)
        {
            return ConvertBackNoAlpha(value);
        }

        var text = (string)value;
        text = KeepHexDigits(text);
        var final = new StringBuilder();
        if (text.Length == ShortRgbLength)
        {
            // short hex with no alpha
            _ = final
                .Append("#FF")
                .Append(text[ShortRgbRedIndex])
                .Append(text[ShortRgbRedIndex])
                .Append(text[ShortRgbGreenIndex])
                .Append(text[ShortRgbGreenIndex])
                .Append(text[ShortRgbBlueIndex])
                .Append(text[ShortRgbBlueIndex]);
        }
        else if (text.Length == ShortArgbLength)
        {
            // short hex with alpha
            _ = final
                .Append('#')
                .Append(text[ShortArgbAlphaIndex])
                .Append(text[ShortArgbAlphaIndex])
                .Append(text[ShortArgbRedIndex])
                .Append(text[ShortArgbRedIndex])
                .Append(text[ShortArgbGreenIndex])
                .Append(text[ShortArgbGreenIndex])
                .Append(text[ShortArgbBlueIndex])
                .Append(text[ShortArgbBlueIndex]);
        }
        else if (text.Length == RgbLength)
        {
            // hex with no alpha
            _ = final.Append("#FF").Append(text);
        }
        else
        {
            _ = final.Append('#').Append(text);
        }

        try
        {
            #if CRISSCROSS_WINUI
            return Microsoft.UI.Xaml.Markup.XamlBindingHelper.ConvertValue(typeof(Color), final.ToString());
#else
            return ColorConverter.ConvertFromString(final.ToString());
#endif
        }
        catch (Exception)
        {
            return DependencyProperty.UnsetValue;
        }
    }

    /// <summary>Removes everything except hexadecimal digits, and makes the digits upper case.</summary>
    /// <param name="text">The text a user typed.</param>
    /// <returns>The digits, in order.</returns>
    internal static string KeepHexDigits(string text)
    {
        var digits = new StringBuilder(text.Length);
        foreach (var character in text)
        {
            var upper = char.ToUpperInvariant(character);
            if (upper is (>= '0' and <= '9') or (>= 'A' and <= 'F'))
            {
                _ = digits.Append(upper);
            }
        }

        return digits.ToString();
    }
}
