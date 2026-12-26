// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Markup;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Markup;
#else
namespace CrissCross.WPF.UI.Markup;
#endif

/// <summary>Collection of theme resources.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:TextBox Foreground={ui:ThemeResource TextFillColorSecondaryBrush} /&gt;
/// </code>
/// </example>
public enum ThemeResource
{
    /// <summary>Unspecified theme resource.</summary>
    Unknown = 0,

    /// <summary>The system accent color.</summary>
    SystemAccentColor = 1,

    /// <summary>The system accent color primary.</summary>
    SystemAccentColorPrimary = 2,

    /// <summary>The system accent color secondary.</summary>
    SystemAccentColorSecondary = 3,

    /// <summary>The system accent color tertiary.</summary>
    SystemAccentColorTertiary = 4,

    /// <summary>The system accent color primary brush.</summary>
    SystemAccentColorPrimaryBrush = 5,

    /// <summary>The system accent color secondary brush.</summary>
    SystemAccentColorSecondaryBrush = 6,

    /// <summary>The system accent color tertiary brush.</summary>
    SystemAccentColorTertiaryBrush = 7,

    /// <summary>The accent text fill color primary brush.</summary>
    AccentTextFillColorPrimaryBrush = 8,

    /// <summary>The accent text fill color secondary brush.</summary>
    AccentTextFillColorSecondaryBrush = 9,

    /// <summary>The accent text fill color tertiary brush.</summary>
    AccentTextFillColorTertiaryBrush = 10,

    /// <summary>The application background color.</summary>
    ApplicationBackgroundColor = 11,

    /// <summary>The application background brush.</summary>
    ApplicationBackgroundBrush = 12,

    /// <summary>The keyboard focus border color.</summary>
    KeyboardFocusBorderColor = 13,

    /// <summary>The keyboard focus border color brush.</summary>
    KeyboardFocusBorderColorBrush = 14,

    /// <summary>The text fill color primary.</summary>
    TextFillColorPrimary = 15,

    /// <summary>The text fill color secondary.</summary>
    TextFillColorSecondary = 16,

    /// <summary>The text fill color tertiary.</summary>
    TextFillColorTertiary = 17,

    /// <summary>The text fill color disabled.</summary>
    TextFillColorDisabled = 18,

    /// <summary>The text placeholder color.</summary>
    TextPlaceholderColor = 19,

    /// <summary>The text fill color inverse.</summary>
    TextFillColorInverse = 20,

    /// <summary>The accent text fill color disabled.</summary>
    AccentTextFillColorDisabled = 21,

    /// <summary>The text on accent fill color selected text.</summary>
    TextOnAccentFillColorSelectedText = 22,

    /// <summary>The text on accent fill color primary.</summary>
    TextOnAccentFillColorPrimary = 23,

    /// <summary>The text on accent fill color secondary.</summary>
    TextOnAccentFillColorSecondary = 24,

    /// <summary>The text on accent fill color disabled.</summary>
    TextOnAccentFillColorDisabled = 25,

    /// <summary>The control fill color default.</summary>
    ControlFillColorDefault = 26,

    /// <summary>The control fill color secondary.</summary>
    ControlFillColorSecondary = 27,

    /// <summary>The control fill color tertiary.</summary>
    ControlFillColorTertiary = 28,

    /// <summary>The control fill color disabled.</summary>
    ControlFillColorDisabled = 29,

    /// <summary>The control fill color transparent.</summary>
    ControlFillColorTransparent = 30,

    /// <summary>The control fill color input active.</summary>
    ControlFillColorInputActive = 31,

    /// <summary>The control strong fill color default.</summary>
    ControlStrongFillColorDefault = 32,

    /// <summary>The control strong fill color disabled.</summary>
    ControlStrongFillColorDisabled = 33,

    /// <summary>The control solid fill color default.</summary>
    ControlSolidFillColorDefault = 34,

    /// <summary>The subtle fill color transparent.</summary>
    SubtleFillColorTransparent = 35,

    /// <summary>The subtle fill color secondary.</summary>
    SubtleFillColorSecondary = 36,

    /// <summary>The subtle fill color tertiary.</summary>
    SubtleFillColorTertiary = 37,

    /// <summary>The subtle fill color disabled.</summary>
    SubtleFillColorDisabled = 38,

    /// <summary>The control alt fill color transparent.</summary>
    ControlAltFillColorTransparent = 39,

    /// <summary>The control alt fill color secondary.</summary>
    ControlAltFillColorSecondary = 40,

    /// <summary>The control alt fill color tertiary.</summary>
    ControlAltFillColorTertiary = 41,

    /// <summary>The control alt fill color quarternary.</summary>
    ControlAltFillColorQuarternary = 42,

    /// <summary>The control alt fill color disabled.</summary>
    ControlAltFillColorDisabled = 43,

    /// <summary>The control on image fill color default.</summary>
    ControlOnImageFillColorDefault = 44,

    /// <summary>The control on image fill color secondary.</summary>
    ControlOnImageFillColorSecondary = 45,

    /// <summary>The control on image fill color tertiary.</summary>
    ControlOnImageFillColorTertiary = 46,

    /// <summary>The control on image fill color disabled.</summary>
    ControlOnImageFillColorDisabled = 47,

    /// <summary>The accent fill color disabled.</summary>
    AccentFillColorDisabled = 48,

    /// <summary>The control stroke color default.</summary>
    ControlStrokeColorDefault = 49,

    /// <summary>The control stroke color secondary.</summary>
    ControlStrokeColorSecondary = 50,

    /// <summary>The control stroke color tertiary.</summary>
    ControlStrokeColorTertiary = 51,

    /// <summary>The control stroke color on accent default.</summary>
    ControlStrokeColorOnAccentDefault = 52,

    /// <summary>The control stroke color on accent secondary.</summary>
    ControlStrokeColorOnAccentSecondary = 53,

    /// <summary>The control stroke color on accent tertiary.</summary>
    ControlStrokeColorOnAccentTertiary = 54,

    /// <summary>The control stroke color on accent disabled.</summary>
    ControlStrokeColorOnAccentDisabled = 55,

    /// <summary>The control stroke color for strong fill when on image.</summary>
    ControlStrokeColorForStrongFillWhenOnImage = 56,

    /// <summary>The card stroke color default.</summary>
    CardStrokeColorDefault = 57,

    /// <summary>The card stroke color default solid.</summary>
    CardStrokeColorDefaultSolid = 58,

    /// <summary>The control strong stroke color default.</summary>
    ControlStrongStrokeColorDefault = 59,

    /// <summary>The control strong stroke color disabled.</summary>
    ControlStrongStrokeColorDisabled = 60,

    /// <summary>The surface stroke color default.</summary>
    SurfaceStrokeColorDefault = 61,

    /// <summary>The surface stroke color flyout.</summary>
    SurfaceStrokeColorFlyout = 62,

    /// <summary>The surface stroke color inverse.</summary>
    SurfaceStrokeColorInverse = 63,

    /// <summary>The divider stroke color default.</summary>
    DividerStrokeColorDefault = 64,

    /// <summary>The focus stroke color outer.</summary>
    FocusStrokeColorOuter = 65,

    /// <summary>The focus stroke color inner.</summary>
    FocusStrokeColorInner = 66,

    /// <summary>The card background fill color default.</summary>
    CardBackgroundFillColorDefault = 67,

    /// <summary>The card background fill color secondary.</summary>
    CardBackgroundFillColorSecondary = 68,

    /// <summary>The smoke fill color default.</summary>
    SmokeFillColorDefault = 69,

    /// <summary>The layer fill color default.</summary>
    LayerFillColorDefault = 70,

    /// <summary>The layer fill color alt.</summary>
    LayerFillColorAlt = 71,

    /// <summary>The layer on acrylic fill color default.</summary>
    LayerOnAcrylicFillColorDefault = 72,

    /// <summary>The layer on accent acrylic fill color default.</summary>
    LayerOnAccentAcrylicFillColorDefault = 73,

    /// <summary>The layer on mica base alt fill color default.</summary>
    LayerOnMicaBaseAltFillColorDefault = 74,

    /// <summary>The layer on mica base alt fill color secondary.</summary>
    LayerOnMicaBaseAltFillColorSecondary = 75,

    /// <summary>The layer on mica base alt fill color tertiary.</summary>
    LayerOnMicaBaseAltFillColorTertiary = 76,

    /// <summary>The layer on mica base alt fill color transparent.</summary>
    LayerOnMicaBaseAltFillColorTransparent = 77,

    /// <summary>The solid background fill color base.</summary>
    SolidBackgroundFillColorBase = 78,

    /// <summary>The solid background fill color secondary.</summary>
    SolidBackgroundFillColorSecondary = 79,

    /// <summary>The solid background fill color tertiary.</summary>
    SolidBackgroundFillColorTertiary = 80,

    /// <summary>The solid background fill color quarternary.</summary>
    SolidBackgroundFillColorQuarternary = 81,

    /// <summary>The solid background fill color transparent.</summary>
    SolidBackgroundFillColorTransparent = 82,

    /// <summary>The solid background fill color base alt.</summary>
    SolidBackgroundFillColorBaseAlt = 83,

    /// <summary>The system fill color success.</summary>
    SystemFillColorSuccess = 84,

    /// <summary>The system fill color caution.</summary>
    SystemFillColorCaution = 85,

    /// <summary>The system fill color critical.</summary>
    SystemFillColorCritical = 86,

    /// <summary>The system fill color neutral.</summary>
    SystemFillColorNeutral = 87,

    /// <summary>The system fill color solid neutral.</summary>
    SystemFillColorSolidNeutral = 88,

    /// <summary>The system fill color attention background.</summary>
    SystemFillColorAttentionBackground = 89,

    /// <summary>The system fill color success background.</summary>
    SystemFillColorSuccessBackground = 90,

    /// <summary>The system fill color caution background.</summary>
    SystemFillColorCautionBackground = 91,

    /// <summary>The system fill color critical background.</summary>
    SystemFillColorCriticalBackground = 92,

    /// <summary>The system fill color neutral background.</summary>
    SystemFillColorNeutralBackground = 93,

    /// <summary>The system fill color solid attention background.</summary>
    SystemFillColorSolidAttentionBackground = 94,

    /// <summary>The system fill color solid neutral background.</summary>
    SystemFillColorSolidNeutralBackground = 95,

    /// <summary>The text fill color primary brush.</summary>
    TextFillColorPrimaryBrush = 96,

    /// <summary>The text fill color secondary brush.</summary>
    TextFillColorSecondaryBrush = 97,

    /// <summary>The text fill color tertiary brush.</summary>
    TextFillColorTertiaryBrush = 98,

    /// <summary>The text fill color disabled brush.</summary>
    TextFillColorDisabledBrush = 99,

    /// <summary>The text placeholder color brush.</summary>
    TextPlaceholderColorBrush = 100,

    /// <summary>The text fill color inverse brush.</summary>
    TextFillColorInverseBrush = 101,

    /// <summary>The accent text fill color disabled brush.</summary>
    AccentTextFillColorDisabledBrush = 102,

    /// <summary>The text on accent fill color selected text brush.</summary>
    TextOnAccentFillColorSelectedTextBrush = 103,

    /// <summary>The text on accent fill color primary brush.</summary>
    TextOnAccentFillColorPrimaryBrush = 104,

    /// <summary>The text on accent fill color secondary brush.</summary>
    TextOnAccentFillColorSecondaryBrush = 105,

    /// <summary>The text on accent fill color disabled brush.</summary>
    TextOnAccentFillColorDisabledBrush = 106,

    /// <summary>The control fill color default brush.</summary>
    ControlFillColorDefaultBrush = 107,

    /// <summary>The control fill color secondary brush.</summary>
    ControlFillColorSecondaryBrush = 108,

    /// <summary>The control fill color tertiary brush.</summary>
    ControlFillColorTertiaryBrush = 109,

    /// <summary>The control fill color disabled brush.</summary>
    ControlFillColorDisabledBrush = 110,

    /// <summary>The control fill color transparent brush.</summary>
    ControlFillColorTransparentBrush = 111,

    /// <summary>The control fill color input active brush.</summary>
    ControlFillColorInputActiveBrush = 112,

    /// <summary>The control strong fill color default brush.</summary>
    ControlStrongFillColorDefaultBrush = 113,

    /// <summary>The control strong fill color disabled brush.</summary>
    ControlStrongFillColorDisabledBrush = 114,

    /// <summary>The control solid fill color default brush.</summary>
    ControlSolidFillColorDefaultBrush = 115,

    /// <summary>The subtle fill color transparent brush.</summary>
    SubtleFillColorTransparentBrush = 116,

    /// <summary>The subtle fill color secondary brush.</summary>
    SubtleFillColorSecondaryBrush = 117,

    /// <summary>The subtle fill color tertiary brush.</summary>
    SubtleFillColorTertiaryBrush = 118,

    /// <summary>The subtle fill color disabled brush.</summary>
    SubtleFillColorDisabledBrush = 119,

    /// <summary>The control alt fill color transparent brush.</summary>
    ControlAltFillColorTransparentBrush = 120,

    /// <summary>The control alt fill color secondary brush.</summary>
    ControlAltFillColorSecondaryBrush = 121,

    /// <summary>The control alt fill color tertiary brush.</summary>
    ControlAltFillColorTertiaryBrush = 122,

    /// <summary>The control alt fill color quarternary brush.</summary>
    ControlAltFillColorQuarternaryBrush = 123,

    /// <summary>The control alt fill color disabled brush.</summary>
    ControlAltFillColorDisabledBrush = 124,

    /// <summary>The control on image fill color default brush.</summary>
    ControlOnImageFillColorDefaultBrush = 125,

    /// <summary>The control on image fill color secondary brush.</summary>
    ControlOnImageFillColorSecondaryBrush = 126,

    /// <summary>The control on image fill color tertiary brush.</summary>
    ControlOnImageFillColorTertiaryBrush = 127,

    /// <summary>The control on image fill color disabled brush.</summary>
    ControlOnImageFillColorDisabledBrush = 128,

    /// <summary>The accent fill color disabled brush.</summary>
    AccentFillColorDisabledBrush = 129,

    /// <summary>The control stroke color default brush.</summary>
    ControlStrokeColorDefaultBrush = 130,

    /// <summary>The control stroke color secondary brush.</summary>
    ControlStrokeColorSecondaryBrush = 131,

    /// <summary>The control stroke color tertiary brush.</summary>
    ControlStrokeColorTertiaryBrush = 132,

    /// <summary>The control stroke color on accent default brush.</summary>
    ControlStrokeColorOnAccentDefaultBrush = 133,

    /// <summary>The control stroke color on accent secondary brush.</summary>
    ControlStrokeColorOnAccentSecondaryBrush = 134,

    /// <summary>The control stroke color on accent tertiary brush.</summary>
    ControlStrokeColorOnAccentTertiaryBrush = 135,

    /// <summary>The control stroke color on accent disabled brush.</summary>
    ControlStrokeColorOnAccentDisabledBrush = 136,

    /// <summary>The control stroke color for strong fill when on image brush.</summary>
    ControlStrokeColorForStrongFillWhenOnImageBrush = 137,

    /// <summary>The card stroke color default brush.</summary>
    CardStrokeColorDefaultBrush = 138,

    /// <summary>The card stroke color default solid brush.</summary>
    CardStrokeColorDefaultSolidBrush = 139,

    /// <summary>The control strong stroke color default brush.</summary>
    ControlStrongStrokeColorDefaultBrush = 140,

    /// <summary>The control strong stroke color disabled brush.</summary>
    ControlStrongStrokeColorDisabledBrush = 141,

    /// <summary>The surface stroke color default brush.</summary>
    SurfaceStrokeColorDefaultBrush = 142,

    /// <summary>The surface stroke color flyout brush.</summary>
    SurfaceStrokeColorFlyoutBrush = 143,

    /// <summary>The surface stroke color inverse brush.</summary>
    SurfaceStrokeColorInverseBrush = 144,

    /// <summary>The divider stroke color default brush.</summary>
    DividerStrokeColorDefaultBrush = 145,

    /// <summary>The focus stroke color outer brush.</summary>
    FocusStrokeColorOuterBrush = 146,

    /// <summary>The focus stroke color inner brush.</summary>
    FocusStrokeColorInnerBrush = 147,

    /// <summary>The card background fill color default brush.</summary>
    CardBackgroundFillColorDefaultBrush = 148,

    /// <summary>The card background fill color secondary brush.</summary>
    CardBackgroundFillColorSecondaryBrush = 149,

    /// <summary>The smoke fill color default brush.</summary>
    SmokeFillColorDefaultBrush = 150,

    /// <summary>The layer fill color default brush.</summary>
    LayerFillColorDefaultBrush = 151,

    /// <summary>The layer fill color alt brush.</summary>
    LayerFillColorAltBrush = 152,

    /// <summary>The layer on acrylic fill color default brush.</summary>
    LayerOnAcrylicFillColorDefaultBrush = 153,

    /// <summary>The layer on accent acrylic fill color default brush.</summary>
    LayerOnAccentAcrylicFillColorDefaultBrush = 154,

    /// <summary>The layer on mica base alt fill color default brush.</summary>
    LayerOnMicaBaseAltFillColorDefaultBrush = 155,

    /// <summary>The layer on mica base alt fill color secondary brush.</summary>
    LayerOnMicaBaseAltFillColorSecondaryBrush = 156,

    /// <summary>The layer on mica base alt fill color tertiary brush.</summary>
    LayerOnMicaBaseAltFillColorTertiaryBrush = 157,

    /// <summary>The layer on mica base alt fill color transparent brush.</summary>
    LayerOnMicaBaseAltFillColorTransparentBrush = 158,

    /// <summary>The solid background fill color base brush.</summary>
    SolidBackgroundFillColorBaseBrush = 159,

    /// <summary>The solid background fill color secondary brush.</summary>
    SolidBackgroundFillColorSecondaryBrush = 160,

    /// <summary>The solid background fill color tertiary brush.</summary>
    SolidBackgroundFillColorTertiaryBrush = 161,

    /// <summary>The solid background fill color quarternary brush.</summary>
    SolidBackgroundFillColorQuarternaryBrush = 162,

    /// <summary>The solid background fill color base alt brush.</summary>
    SolidBackgroundFillColorBaseAltBrush = 163,

    /// <summary>The system fill color success brush.</summary>
    SystemFillColorSuccessBrush = 164,

    /// <summary>The system fill color caution brush.</summary>
    SystemFillColorCautionBrush = 165,

    /// <summary>The system fill color critical brush.</summary>
    SystemFillColorCriticalBrush = 166,

    /// <summary>The system fill color neutral brush.</summary>
    SystemFillColorNeutralBrush = 167,

    /// <summary>The system fill color solid neutral brush.</summary>
    SystemFillColorSolidNeutralBrush = 168,

    /// <summary>The system fill color attention background brush.</summary>
    SystemFillColorAttentionBackgroundBrush = 169,

    /// <summary>The system fill color success background brush.</summary>
    SystemFillColorSuccessBackgroundBrush = 170,

    /// <summary>The system fill color caution background brush.</summary>
    SystemFillColorCautionBackgroundBrush = 171,

    /// <summary>The system fill color critical background brush.</summary>
    SystemFillColorCriticalBackgroundBrush = 172,

    /// <summary>The system fill color neutral background brush.</summary>
    SystemFillColorNeutralBackgroundBrush = 173,

    /// <summary>The system fill color solid attention background brush.</summary>
    SystemFillColorSolidAttentionBackgroundBrush = 174,

    /// <summary>The system fill color solid neutral background brush.</summary>
    SystemFillColorSolidNeutralBackgroundBrush = 175,

    /// <summary>Gradient <see cref="Brush"/>.</summary>
    ControlElevationBorderBrush = 176,

    /// <summary>Gradient <see cref="Brush"/>.</summary>
    CircleElevationBorderBrush = 177,

    /// <summary>Gradient <see cref="Brush"/>.</summary>
    AccentControlElevationBorderBrush = 178,
}
