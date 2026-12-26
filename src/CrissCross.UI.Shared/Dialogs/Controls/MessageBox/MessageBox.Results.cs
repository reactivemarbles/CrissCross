// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a message in a separate window and returns the selected button.</summary>
public partial class MessageBox
{
    /// <summary>Gets the result for a button.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The result. The close button has none.</returns>
    internal static MessageBoxResult GetResult(MessageBoxButton button) => button switch
    {
        MessageBoxButton.Primary => MessageBoxResult.Primary,
        MessageBoxButton.Secondary => MessageBoxResult.Secondary,
        _ => MessageBoxResult.None,
    };
}
