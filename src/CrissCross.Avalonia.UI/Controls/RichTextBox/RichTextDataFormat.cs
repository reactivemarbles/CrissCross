// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Defines explicit rich text import and export formats.</summary>
public enum RichTextDataFormat
{
    /// <summary>Plain text content with formatting removed.</summary>
    PlainText = 0,

    /// <summary>HTML fragment content.</summary>
    Html = 1,

    /// <summary>Markdown content.</summary>
    Markdown = 2,

    /// <summary>Rich Text Format content.</summary>
    Rtf = 3,

    /// <summary>Office Open XML Word document package.</summary>
    Docx = 4,
}
