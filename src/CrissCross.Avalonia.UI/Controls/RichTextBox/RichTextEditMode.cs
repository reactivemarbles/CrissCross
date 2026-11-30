// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Defines whether RichTextBox behaves as an editor, a display surface, or switches on focus.</summary>
public enum RichTextEditMode
{
    /// <summary>Editing surface is enabled whenever the control is enabled.</summary>
    Edit = 0,

    /// <summary>Display surface is used and mutation commands are disabled.</summary>
    Display = 1,

    /// <summary>Display surface is shown until the control receives focus.</summary>
    EditOnFocus = 2,
}
