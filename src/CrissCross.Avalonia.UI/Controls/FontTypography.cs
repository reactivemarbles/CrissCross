// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Defines several predefined text styles that you can apply to some elements responsible for displaying it.
/// <para><see href="https://learn.microsoft.com/en-us/windows/apps/design/style/typography"/>.</para>
/// </summary>
public enum FontTypography
{
    /// <summary>The caption.</summary>
    Caption = 0,

    /// <summary>The body.</summary>
    Body = 1,

    /// <summary>The body strong.</summary>
    BodyStrong = 2,

    /// <summary>The subtitle.</summary>
    Subtitle = 3,

    /// <summary>The title.</summary>
    Title = 4,

    /// <summary>The title large.</summary>
    TitleLarge = 5,

    /// <summary>The display.</summary>
    Display = 6,
}
