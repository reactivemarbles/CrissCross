// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#else
namespace CrissCross.WinUI.UI.Extensions;
#endif

/// <summary>Applies system materials to context menus.</summary>
internal static class ContextMenuExtensions
{
    /// <summary>Provides extension members for context menus.</summary>
    /// <param name="contextMenu">The menu to extend.</param>
    extension(MenuFlyout contextMenu)
    {
        /// <summary>Shows the Mica material behind the menu. The material follows the light or dark theme of the menu.</summary>
        internal void ApplyMica() => contextMenu.SystemBackdrop = new MicaBackdrop();
    }
}
