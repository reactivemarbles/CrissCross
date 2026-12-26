// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Updates the template outline shared by toggle and repeat buttons.</summary>
internal static class ButtonOutline
{
    /// <summary>The inset subtracted from each configured focus edge.</summary>
    private const double FocusBorderInset = 2D;

    /// <summary>Applies the outline for the requested interaction state.</summary>
    /// <param name="control">The button containing the outline.</param>
    /// <param name="size">Zero for no outline, one for focus, or another value for hover.</param>
    /// <param name="focusThickness">The configured outline thickness.</param>
    /// <param name="inset">Whether to inset a thin focus outline.</param>
    internal static void Update(Control control, double size, Thickness focusThickness, bool inset)
    {
        var border = FindBorder(control);
        if (border is null)
        {
            return;
        }

        if (size == 0)
        {
            border.BorderThickness = new(0);
            return;
        }

        if (!DoubleComparison.AreClose(size, 1D))
        {
            border.BorderThickness = focusThickness;
            return;
        }

        border.BorderThickness = new(
            focusThickness.Left <= FocusBorderInset ? 1 : focusThickness.Left - FocusBorderInset,
            focusThickness.Top <= FocusBorderInset ? 1 : focusThickness.Top - FocusBorderInset,
            focusThickness.Right <= FocusBorderInset ? 1 : focusThickness.Right - FocusBorderInset,
            focusThickness.Bottom <= FocusBorderInset ? 1 : focusThickness.Bottom - FocusBorderInset);

        if (inset)
        {
            border.Margin = DoubleComparison.AreClose(border.BorderThickness.Left, 1D) ? new(1) : new(0);
        }
    }

    /// <summary>Applies or clears the disabled shading.</summary>
    /// <param name="control">The button containing the shading layer.</param>
    internal static void UpdateEnabled(Control control)
    {
        var border = FindBorder(control);
        border?.Background = control.IsEnabled ? null : new SolidColorBrush(Color.FromArgb(0x55, 0, 0, 0));
    }

    /// <summary>Finds the outline and disabled shading layer.</summary>
    /// <param name="control">The button containing the template.</param>
    /// <returns>The named border, or null when the template has no matching border.</returns>
    private static Border? FindBorder(Control control) => control.Template is null ? null : control.Template.FindName("PART_UserHintBorder", control) as Border;
}
