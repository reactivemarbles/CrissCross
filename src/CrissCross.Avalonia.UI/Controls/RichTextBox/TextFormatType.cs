// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Specifies the type of text formatting.</summary>
public enum TextFormatType
{
    /// <summary>Bold formatting.</summary>
    Bold = 0,

    /// <summary>Italic formatting.</summary>
    Italic = 1,

    /// <summary>Underline formatting.</summary>
    Underline = 2,

    /// <summary>Strikethrough formatting.</summary>
    Strikethrough = 3,
}
