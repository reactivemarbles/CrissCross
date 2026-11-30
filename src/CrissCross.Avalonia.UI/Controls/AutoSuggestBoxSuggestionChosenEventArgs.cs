// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;
#if REACTIVELIST_REACTIVE
using SuggestionChosenEventArgs =
    global::CrissCross.Reactive.Avalonia.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
#else
using SuggestionChosenEventArgs = global::CrissCross.Avalonia.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Holds the data for a routed event that reports a suggestion the user chose in an auto-suggestion box.</summary>
/// <remarks>Use this class to get the item that the user chose from the suggestion list. An event handler for a suggestion
/// chosen event can read the selected item and then act on it. For example, it can update the user interface or process the choice.</remarks>
[System.Diagnostics.DebuggerDisplay("AutoSuggestBoxSuggestionChosenEventArgs: {SelectedItem}")]
public sealed class AutoSuggestBoxSuggestionChosenEventArgs : RoutedEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="AutoSuggestBoxSuggestionChosenEventArgs"/> class.</summary>
    /// <param name="routedEvent">The routed event that this data belongs to. A routed event can travel through the control tree.</param>
    /// <param name="sender">The object that is the source of the event.</param>
    public AutoSuggestBoxSuggestionChosenEventArgs(RoutedEvent routedEvent, object sender)
        : base(routedEvent, sender) { }

    /// <summary>Gets the suggestion item that the user selected. If it is not set, the value is a new empty <see cref="object"/>.</summary>
    public object SelectedItem { get; init; } = new();
}
