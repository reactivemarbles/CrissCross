// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Reads active frame content and clears back navigation history.</summary>
public static class FrameExtensions
{
    /// <summary>Adds access to a frame's active data context and back navigation history.</summary>
    /// <param name="frame">The frame to inspect or update.</param>
    extension(Frame frame)
    {
        /// <summary>Gets the data context of the active content element.</summary>
        /// <value>The element's data context, or <see langword="null"/> if the frame has no active framework element.</value>
        public object? DataContext => frame?.Content is not FrameworkElement element ? null : element.DataContext;

        /// <summary>Removes all back entries without navigating away from the current content.</summary>
        public void CleanNavigation()
        {
            while (frame?.CanGoBack == true)
            {
                _ = frame.RemoveBackEntry();
            }
        }
    }
}
