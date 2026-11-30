// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Holds the data for a routed event that reports a text change in an auto-suggestion box.</summary>
/// <remarks>Use this class to get the current text and the reason for the change. Event handlers can use this data to decide
/// how to update suggestions or respond to user input in the auto-suggestion box.</remarks>
[System.Diagnostics.DebuggerDisplay("AutoSuggestBoxTextChangedEventArgs: {Text}")]
public sealed class AutoSuggestBoxTextChangedEventArgs : RoutedEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="AutoSuggestBoxTextChangedEventArgs"/> class.</summary>
    /// <param name="routedEvent">The routed event that this data belongs to. A routed event can travel through the control tree.</param>
    /// <param name="sender">The object that is the source of the event.</param>
    public AutoSuggestBoxTextChangedEventArgs(RoutedEvent routedEvent, object sender)
        : base(routedEvent, sender)
    {
    }

    /// <summary>Gets the current text of the auto-suggestion box. The default is an empty string.</summary>
    public string Text { get; init; } = string.Empty;

    /// <summary>Gets the reason the text changed, such as user input, code, or a chosen suggestion. The default is user input.</summary>
    public AutoSuggestionBoxTextChangeReason Reason { get; init; }
}
