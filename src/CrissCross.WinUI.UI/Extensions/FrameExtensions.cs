// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#else
namespace CrissCross.WinUI.UI.Extensions;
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
        public object? ContentDataContext => frame?.Content is not FrameworkElement element ? null : element.DataContext;

        /// <summary>Removes all back entries without navigating away from the current content.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void CleanNavigation() => frame?.BackStack.Clear();
    }
}
