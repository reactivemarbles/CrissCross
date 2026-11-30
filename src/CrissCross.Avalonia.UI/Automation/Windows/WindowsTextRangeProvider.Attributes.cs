// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Reports the text formatting of a range, such as font, color and underline, to Windows UI Automation.</summary>
internal sealed partial class WindowsTextRangeProvider
{
    /// <summary>The Windows UI Automation attribute identifier for the text background color.</summary>
    private const int BackgroundColorAttribute = 40_001;

    /// <summary>The Windows UI Automation attribute identifier for the font family name.</summary>
    private const int FontNameAttribute = 40_005;

    /// <summary>The Windows UI Automation attribute identifier for the font size in points.</summary>
    private const int FontSizeAttribute = 40_006;

    /// <summary>The Windows UI Automation attribute identifier for the font weight.</summary>
    private const int FontWeightAttribute = 40_007;

    /// <summary>The Windows UI Automation attribute identifier for the text foreground color.</summary>
    private const int ForegroundColorAttribute = 40_008;

    /// <summary>The Windows UI Automation attribute identifier that says whether text is hidden.</summary>
    private const int IsHiddenAttribute = 40_013;

    /// <summary>The Windows UI Automation attribute identifier that says whether text is italic.</summary>
    private const int IsItalicAttribute = 40_014;

    /// <summary>The Windows UI Automation attribute identifier that says whether text is read-only.</summary>
    private const int IsReadOnlyAttribute = 40_015;

    /// <summary>The Windows UI Automation attribute identifier for the strikethrough style.</summary>
    private const int StrikethroughStyleAttribute = 40_026;

    /// <summary>The Windows UI Automation attribute identifier for the underline style.</summary>
    private const int UnderlineStyleAttribute = 40_030;

    /// <summary>The number of points in one device-independent pixel, used to convert font sizes to points.</summary>
    private const double PointsPerDip = 0.75;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object GetAttributeValue(int attributeId) => Invoke(() => GetAttributeValueCore(attributeId));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider? FindAttribute(int attributeId, object value, bool backward) => Invoke(() => FindAttributeCore(attributeId, value, backward));

    /// <summary>Finds the text segment at a position, including segments inside table cells.</summary>
    /// <param name="segments">The text segments to search. Each segment has its own start and end positions.</param>
    /// <param name="position">The insertion position, counted from the start of the content that holds <paramref name="segments"/>.</param>
    /// <returns>The innermost segment at the position, or <see langword="null"/> when no segment covers it.</returns>
    private static TextSegment? FindSegment(IReadOnlyList<TextSegment> segments, int position)
    {
        foreach (var segment in segments)
        {
            if (position < segment.StartIndex || position >= segment.EndIndex)
            {
                continue;
            }

            if (segment.Table is { } table)
            {
                foreach (var cell in table.Cells)
                {
                    var start = segment.StartIndex + cell.StartIndex;
                    if (position >= start && position < start + cell.Length)
                    {
                        return FindSegment(cell.Segments, position - start) ?? segment;
                    }
                }
            }

            return segment;
        }

        return null;
    }

    /// <summary>Converts a solid color brush to a Windows COLORREF, a number that stores red, green and blue values. Alpha is ignored.</summary>
    /// <param name="brush">The brush that applies to the text, or <see langword="null"/>.</param>
    /// <returns>The COLORREF as an integer, or <see langword="null"/> when the brush is missing or is not a solid color.</returns>
    private static object? GetColor(IBrush? brush) => brush is ISolidColorBrush solid
        ? solid.Color.R | (solid.Color.G << 8) | (solid.Color.B << 16)
        : null;

    /// <summary>Gets the underline or strikethrough style of a text segment.</summary>
    /// <param name="attributeId">The Windows UI Automation attribute identifier.</param>
    /// <param name="segment">The text segment at the position, or <see langword="null"/> when there is none.</param>
    /// <returns>1 when the decoration is on and 0 when it is off. <see langword="null"/> when the identifier is not a decoration attribute.</returns>
    private static object? GetDecorationAttribute(int attributeId, TextSegment? segment) => attributeId switch
    {
        UnderlineStyleAttribute => segment?.IsUnderline == true ? 1 : 0,
        StrikethroughStyleAttribute => segment?.IsStrikethrough == true ? 1 : 0,
        _ => null,
    };

    /// <summary>Gets the value of a formatting attribute for the whole range.</summary>
    /// <param name="attributeId">The Windows UI Automation attribute identifier.</param>
    /// <returns>
    /// The shared attribute value. Returns the Windows reserved "mixed" value when the value changes within the range.
    /// Returns the reserved "not supported" value when there is no value at the start of the range.
    /// </returns>
    private object GetAttributeValueCore(int attributeId)
    {
        var initial = GetAttributeAt(attributeId, Start);
        if (initial is null)
        {
            return WindowsAutomationNative.GetReservedNotSupportedValue();
        }

        foreach (var boundary in WindowsTextUnits.GetBoundaries(Editor, WindowsTextUnit.Format))
        {
            if (boundary > Start && boundary < End && !Equals(initial, GetAttributeAt(attributeId, boundary)))
            {
                return WindowsAutomationNative.GetReservedMixedAttributeValue();
            }
        }

        return initial;
    }

    /// <summary>Finds the first or last unbroken stretch of text in this range with the requested attribute value. The stretch is as long as possible.</summary>
    /// <param name="attributeId">The Windows UI Automation attribute identifier.</param>
    /// <param name="value">The attribute value to match.</param>
    /// <param name="backward"><see langword="true"/> to return the last matching stretch; <see langword="false"/> to return the first.</param>
    /// <returns>The matching text range, or <see langword="null"/> when no text matches.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    private IWindowsTextRangeProvider? FindAttributeCore(int attributeId, object value, bool backward)
    {
        ArgumentNullException.ThrowIfNull(value);
        var boundaries = WindowsTextUnits.GetBoundaries(Editor, WindowsTextUnit.Format);
        var runStart = -1;
        var runEnd = 0;
        IWindowsTextRangeProvider? result = null;
        for (var index = 0; index + 1 < boundaries.Count; index++)
        {
            var first = Math.Max(Start, boundaries[index]);
            var last = Math.Min(End, boundaries[index + 1]);
            if (last <= first)
            {
                continue;
            }

            if (Equals(GetAttributeAt(attributeId, first), value))
            {
                runStart = runStart < 0 ? first : runStart;
                runEnd = last;
            }
            else if (runStart >= 0)
            {
                result = new WindowsTextRangeProvider(_node, runStart, runEnd);
                if (!backward)
                {
                    return result;
                }

                runStart = -1;
            }
        }

        return runStart >= 0 ? new WindowsTextRangeProvider(_node, runStart, runEnd) : result;
    }

    /// <summary>Gets the value of a formatting attribute that applies at one position in the document.</summary>
    /// <param name="attributeId">The Windows UI Automation attribute identifier.</param>
    /// <param name="offset">The insertion position. A position past the last character uses the last character.</param>
    /// <returns>The attribute value, or <see langword="null"/> when the attribute is not supported or has no value.</returns>
    private object? GetAttributeAt(int attributeId, int offset)
    {
        var position = Math.Min(offset, Math.Max(0, Editor.Document.Length - 1));
        var segment = FindSegment(Editor.Document.Segments, position);
        return GetFontAttribute(attributeId, segment)
            ?? GetDecorationAttribute(attributeId, segment)
            ?? GetGeneralAttribute(attributeId, segment);
    }

    /// <summary>Gets a font name, size, weight or italic value. The editor settings apply where the segment sets none.</summary>
    /// <param name="attributeId">The Windows UI Automation attribute identifier.</param>
    /// <param name="segment">The text segment at the position, or <see langword="null"/> when there is none.</param>
    /// <returns>The font value, with size in points, or <see langword="null"/> when the identifier is not a font attribute.</returns>
    private object? GetFontAttribute(int attributeId, TextSegment? segment) => attributeId switch
    {
        FontNameAttribute => (segment?.FontFamily ?? Editor.FontFamily).Name,
        FontSizeAttribute => (segment?.FontSize ?? Editor.FontSize) * PointsPerDip,
        FontWeightAttribute => segment is null ? (int)Editor.FontWeight : (int)segment.FontWeight,
        IsItalicAttribute => segment?.IsItalic ?? (Editor.FontStyle == FontStyle.Italic),
        _ => null,
    };

    /// <summary>Gets a hidden, read-only or color value. The editor colors apply where the segment sets none.</summary>
    /// <param name="attributeId">The Windows UI Automation attribute identifier.</param>
    /// <param name="segment">The text segment at the position, or <see langword="null"/> when there is none.</param>
    /// <returns>The value, or <see langword="null"/> when the attribute is not supported or the color brush is not solid.</returns>
    private object? GetGeneralAttribute(int attributeId, TextSegment? segment) => attributeId switch
    {
        IsHiddenAttribute => false,
        IsReadOnlyAttribute => Editor.IsAutomationReadOnly,
        ForegroundColorAttribute => GetColor(segment?.Foreground ?? Editor.Foreground),
        BackgroundColorAttribute => GetColor(segment?.Background ?? Editor.Background),
        _ => null,
    };
}
