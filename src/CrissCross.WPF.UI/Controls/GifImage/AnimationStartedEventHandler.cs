// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Handles the routed event raised when GIF playback starts.</summary>
/// <param name="d">The WPF object handling the event.</param>
/// <param name="e">The event data that identifies the animation source.</param>
public delegate void AnimationStartedEventHandler(DependencyObject d, AnimationStartedEventArgs e);
