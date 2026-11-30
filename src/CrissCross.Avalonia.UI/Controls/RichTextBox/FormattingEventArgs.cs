// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Event arguments for formatting events.</summary>
/// <param name="routedEvent">The routed event.</param>
/// <param name="source">The source.</param>
/// <param name="formatType">The type of formatting applied.</param>
/// <param name="affectedText">The text that was formatted.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="FormattingEventArgs"/> class.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("FormattingEventArgs: {FormatType}")]
public class FormattingEventArgs(RoutedEvent routedEvent, object source, TextFormatType formatType, string affectedText) : RoutedEventArgs(routedEvent, source)
{
    /// <summary>Gets the type of formatting that was applied.</summary>
    public TextFormatType FormatType { get; } = formatType;

    /// <summary>Gets the text that was formatted.</summary>
    public string AffectedText { get; } = affectedText;
}
