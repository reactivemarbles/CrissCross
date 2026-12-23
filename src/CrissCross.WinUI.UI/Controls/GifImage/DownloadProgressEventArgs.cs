// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Reports how much of an image has been downloaded.</summary>
/// <param name="source">The image that waits for the download.</param>
/// <param name="progress">The download percentage, or -1 if the size is unknown.</param>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class DownloadProgressEventArgs(object source, int progress) : AnimationEventArgs(source)
{
    /// <summary>Gets or sets the download percentage. It is -1 if the size is unknown.</summary>
    public int Progress { get; set; } = progress;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
