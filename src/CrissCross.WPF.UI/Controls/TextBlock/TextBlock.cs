// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays text using the typography and color styles from the active theme.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class TextBlock : System.Windows.Controls.TextBlock
{
    /// <summary>Property for <see cref="FontTypography"/>.</summary>
    public static readonly DependencyProperty FontTypographyProperty = DependencyProperty.Register(
        nameof(FontTypography),
        typeof(FontTypography),
        typeof(TextBlock),
        new(
            FontTypography.Body,
            static (o, args) => ((TextBlock)o).OnFontTypographyChanged((FontTypography)args.NewValue)));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(TextColor),
        typeof(TextBlock),
        new(
            TextColor.Primary,
            static (o, args) => ((TextBlock)o).OnAppearanceChanged((TextColor)args.NewValue)));

    /// <summary>Gets or sets the theme's text style. The default is the body style.</summary>
    public FontTypography FontTypography
    {
        get => (FontTypography)GetValue(FontTypographyProperty);
        set => SetValue(FontTypographyProperty, value);
    }

    /// <summary>Gets or sets the text's color role in the theme. The default is primary text.</summary>
    public TextColor Appearance
    {
        get => (TextColor)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Sets a dynamic style reference for the selected typography.</summary>
    /// <param name="newTypography">The text style to look up in the theme.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnFontTypographyChanged(FontTypography newTypography) =>
        SetResourceReference(StyleProperty, newTypography.ToResourceValue());

    /// <summary>Sets a dynamic foreground reference for the selected color role.</summary>
    /// <param name="textColor">The text color role to look up in the theme.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnAppearanceChanged(TextColor textColor) =>
        SetResourceReference(ForegroundProperty, textColor.ToResourceValue());
}
