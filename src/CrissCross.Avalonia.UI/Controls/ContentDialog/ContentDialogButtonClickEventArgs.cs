// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides data for the <see cref="ContentDialog.ButtonClicked"/> event.</summary>
/// <param name="button">The button that was clicked.</param>
[System.Diagnostics.DebuggerDisplay("ContentDialogButtonClickEventArgs: {Button}")]
public class ContentDialogButtonClickEventArgs(ContentDialogButton button) : RoutedEventArgs
{
    /// <summary>Gets or sets the button that was clicked.</summary>
    public ContentDialogButton Button { get; set; } = button;
}
