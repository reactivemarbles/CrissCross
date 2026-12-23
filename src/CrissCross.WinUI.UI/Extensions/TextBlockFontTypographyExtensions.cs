// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#else
namespace CrissCross.WinUI.UI.Extensions;
#endif

/// <summary>Maps typography presets to WinUI text block style resources.</summary>
public static class TextBlockFontTypographyExtensions
{
    /// <summary>Looks up the style name for a typography preset.</summary>
    /// <param name="typography">The typography preset to look up.</param>
    extension(FontTypography typography)
    {
        /// <summary>Gets the resource key for the preset's text block style.</summary>
        /// <returns>The name to use when looking up the style in a resource dictionary.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The value has no matching resource.</exception>
        public string ToResourceValue() =>
            typography switch
            {
                FontTypography.Caption => "CaptionTextBlockStyle",
                FontTypography.Body => "BodyTextBlockStyle",
                FontTypography.BodyStrong => "BodyStrongTextBlockStyle",
                FontTypography.Subtitle => "SubtitleTextBlockStyle",
                FontTypography.Title => "TitleTextBlockStyle",
                FontTypography.TitleLarge => "TitleLargeTextBlockStyle",
                FontTypography.Display => "DisplayTextBlockStyle",
                _ => throw new ArgumentOutOfRangeException(nameof(typography), typography, null),
            };
    }
}
