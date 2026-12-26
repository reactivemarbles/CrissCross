// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Reports which button the user activated in a content dialog.</summary>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("ContentDialogButtonClickEventArgs: {Button}")]
public class ContentDialogButtonClickEventArgs : EventArgs
{
    /// <summary>Gets the dialog button that raised the event: primary, secondary, or close.</summary>
    public required ContentDialogButton Button { get; init; }
}
