// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Lets event handlers inspect the proposed result and keep the dialog open if needed.</summary>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("ContentDialogClosingEventArgs: {Result}")]
public class ContentDialogClosingEventArgs : EventArgs
{
    /// <summary>Gets the result that the dialog will return if this close request goes ahead.</summary>
    public required ContentDialogResult Result { get; init; }

    /// <summary>Gets or sets a value indicating whether to keep the dialog open.</summary>
    /// <value>True to cancel this close request. False to let it proceed.</value>
    public bool Cancel { get; set; }
}
