// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using AngleSharp.Dom;
using Avalonia;
using Avalonia.Media;
using VerticalAlignment = Avalonia.Layout.VerticalAlignment;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reads portable cell borders, padding and vertical content alignment.</summary>
internal sealed class RichTableCellStyle
{
    /// <summary>The number of sides in a CSS box.</summary>
    private const int SideCount = 4;

    /// <summary>The index of the CSS bottom side.</summary>
    private const int BottomIndex = 2;

    /// <summary>The index of the CSS left side.</summary>
    private const int LeftIndex = 3;

    /// <summary>The characters that CSS units are made of.</summary>
    private const string UnitLetters = "%ceimnprtx";

    /// <summary>Gets the cell border thickness, or <see langword="null"/> when the cell style does not set it.</summary>
    internal Thickness? BorderThickness { get; private set; }

    /// <summary>Gets the cell border color, or <see langword="null"/> when the cell style does not set it.</summary>
    internal IBrush? BorderBrush { get; private set; }

    /// <summary>Gets the space around the cell content, or <see langword="null"/> when the cell style does not set a usable value.</summary>
    internal Thickness? Padding { get; private set; }

    /// <summary>Gets the vertical content alignment. The default is top.</summary>
    internal VerticalAlignment Alignment { get; private set; } = VerticalAlignment.Top;

    /// <summary>Reads the style attribute of a cell. A later declaration overrides an earlier one.</summary>
    /// <param name="cell">The source table cell.</param>
    /// <returns>The border, padding and alignment settings that are supported.</returns>
    internal static RichTableCellStyle Read(IElement cell)
    {
        var result = new RichTableCellStyle();
        foreach (var declaration in (cell.GetAttribute("style") ?? string.Empty).Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var colon = declaration.IndexOf(':');
            if (colon > 0)
            {
                result.Apply(declaration[..colon].Trim().ToLowerInvariant(), declaration[(colon + 1)..].Trim());
            }
        }

        return result;
    }

    /// <summary>Reads a one-to-four-value CSS box declaration.</summary>
    /// <param name="value">One to four CSS lengths separated by spaces, in the order top, right, bottom, left.</param>
    /// <returns>The thickness of each side, or <see langword="null"/> when there are no values or more than four. A length that cannot be read is 0.</returns>
    private static Thickness? ReadBox(string value)
    {
        var values = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (values.Length == 0 || values.Length > SideCount)
        {
            return null;
        }

        var top = ReadLength(values[0]);
        var right = values.Length > 1 ? ReadLength(values[1]) : top;
        var bottom = values.Length > BottomIndex ? ReadLength(values[BottomIndex]) : top;
        var left = values.Length > LeftIndex ? ReadLength(values[LeftIndex]) : right;
        return new(left, top, right, bottom);
    }

    /// <summary>Reads a CSS length including zero.</summary>
    /// <param name="value">The CSS length.</param>
    /// <returns>The length, or 0 when it cannot be read.</returns>
    private static double ReadLength(string value) => CssDocumentValues.ParseLength(value, null) ?? 0;

    /// <summary>Determines whether one value of a border means that the border is not drawn.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a hidden line style, and for a width of zero in any unit.</returns>
    private static bool IsHidden(string value) =>
        value.Equals("none", StringComparison.OrdinalIgnoreCase)
        || value.Equals("hidden", StringComparison.OrdinalIgnoreCase)
        || (double.TryParse(value.AsSpan().TrimEnd(UnitLetters), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) && width is 0);

    /// <summary>Reads a vertical content alignment value.</summary>
    /// <param name="value">The CSS alignment.</param>
    /// <returns>Center for <c>middle</c>, bottom for <c>bottom</c>, and top for any other value.</returns>
    private static VerticalAlignment ReadAlignment(string value) => value.ToLowerInvariant() switch
    {
        "middle" => VerticalAlignment.Center,
        "bottom" => VerticalAlignment.Bottom,
        _ => VerticalAlignment.Top,
    };

    /// <summary>Applies one declaration.</summary>
    /// <param name="name">The property name.</param>
    /// <param name="value">The CSS value.</param>
    private void Apply(string name, string value)
    {
        if (name == "border")
        {
            ApplyBorder(value);
            return;
        }

        if (name.StartsWith("border-", StringComparison.Ordinal))
        {
            ApplyBorderProperty(name, value);
            return;
        }

        if (name == "padding")
        {
            Padding = ReadBox(value);
            return;
        }

        Alignment = name == "vertical-align" ? ReadAlignment(value) : Alignment;
    }

    /// <summary>Reads border width, color and visibility declarations.</summary>
    /// <param name="name">The border property.</param>
    /// <param name="value">The CSS value.</param>
    private void ApplyBorderProperty(string name, string value)
    {
        if (name is "border-left" or "border-top" or "border-right" or "border-bottom")
        {
            ApplyBorderSide(name, value);
            return;
        }

        BorderThickness = name switch
        {
            "border-width" => ReadBox(value),
            "border-style" when IsHidden(value) => default(Thickness),
            _ => BorderThickness,
        };
        if (name != "border-color" || !CssDocumentValues.TryParseColor(value, out var color))
        {
            return;
        }

        BorderBrush = new SolidColorBrush(color);
    }

    /// <summary>Applies an independently authored border edge.</summary>
    /// <param name="name">The edge property.</param>
    /// <param name="value">The shorthand edge declaration.</param>
    private void ApplyBorderSide(string name, string value)
    {
        var edge = new RichTableCellStyle();
        edge.ApplyBorder(value);
        if (edge.BorderThickness is not { } parsed)
        {
            return;
        }

        var existing = BorderThickness ?? default;
        BorderThickness = name switch
        {
            "border-left" => new(parsed.Left, existing.Top, existing.Right, existing.Bottom),
            "border-top" => new(existing.Left, parsed.Top, existing.Right, existing.Bottom),
            "border-right" => new(existing.Left, existing.Top, parsed.Right, existing.Bottom),
            _ => new(existing.Left, existing.Top, existing.Right, parsed.Bottom),
        };
        BorderBrush = edge.BorderBrush ?? BorderBrush;
    }

    /// <summary>Reads the shorthand border's width and color.</summary>
    /// <param name="value">The shorthand declaration.</param>
    private void ApplyBorder(string value)
    {
        foreach (var token in value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (IsHidden(token))
            {
                BorderThickness = default(Thickness);
                return;
            }

            if (CssDocumentValues.ParseLength(token, null) is { } width)
            {
                BorderThickness = new(width);
            }
            else if (CssDocumentValues.TryParseColor(token, out var color))
            {
                BorderBrush = new SolidColorBrush(color);
            }
        }
    }
}
