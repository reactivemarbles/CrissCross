// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Handles the event raised when an image shows its source.</summary>
/// <param name="d">The object handling the event.</param>
/// <param name="e">The event data that identifies the image.</param>
public delegate void AnimationLoadedEventHandler(DependencyObject d, AnimationLoadedEventArgs e);
