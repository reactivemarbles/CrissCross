// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Handles a routed event for an animated GIF failure.</summary>
/// <param name="d">The WPF object handling the event.</param>
/// <param name="e">The source, exception, and stage at which the animation failed.</param>
public delegate void AnimationErrorEventHandler(DependencyObject d, AnimationErrorEventArgs e);
