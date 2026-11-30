// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Handles updates while an animated image source downloads.</summary>
/// <param name="d">The element that raised the routed event.</param>
/// <param name="e">The download percentage, or -1 when the server does not report its length.</param>
public delegate void DownloadProgressEventHandler(DependencyObject d, DownloadProgressEventArgs e);
