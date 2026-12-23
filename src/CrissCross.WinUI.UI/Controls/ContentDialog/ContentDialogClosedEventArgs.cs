// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Reports the outcome after a content dialog leaves its presenter.</summary>
/// <seealso cref="RoutedEventArgs" />
[DebuggerDisplay("ContentDialogClosedEventArgs: {Result}")]
public class ContentDialogClosedEventArgs : EventArgs
{
    /// <summary>Gets the outcome. It is none if the caller cancels the task.</summary>
    public required ContentDialogResult Result { get; init; }
}
