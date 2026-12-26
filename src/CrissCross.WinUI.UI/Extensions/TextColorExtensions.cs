// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#else
namespace CrissCross.WinUI.UI.Extensions;
#endif

/// <summary>Maps text color roles to WinUI brush resources.</summary>
public static class TextColorExtensions
{
    /// <summary>Looks up the brush name for a text color role.</summary>
    /// <param name="textColor">The role to look up, such as primary or disabled text.</param>
    extension(TextColor textColor)
    {
        /// <summary>Gets the resource key for the role's text brush.</summary>
        /// <returns>The name to use when looking up the brush in a resource dictionary.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The value has no matching resource.</exception>
        public string ToResourceValue() =>
            textColor switch
            {
                TextColor.Primary => "TextFillColorPrimaryBrush",
                TextColor.Secondary => "TextFillColorSecondaryBrush",
                TextColor.Tertiary => "TextFillColorTertiaryBrush",
                TextColor.Disabled => "TextFillColorDisabledBrush",
                _ => throw new ArgumentOutOfRangeException(nameof(textColor), textColor, null),
            };
    }
}
