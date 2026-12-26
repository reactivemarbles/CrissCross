// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Holds the animation event handlers of one element.</summary>
internal sealed class AnimationEventHandlers
{
    /// <summary>Gets or sets the handlers for the end of playback.</summary>
    internal AnimationCompletedEventHandler? Completed { get; set; }

    /// <summary>Gets or sets the handlers for the start of playback.</summary>
    internal AnimationStartedEventHandler? Started { get; set; }

    /// <summary>Gets or sets the handlers for download updates.</summary>
    internal DownloadProgressEventHandler? DownloadProgress { get; set; }

    /// <summary>Gets or sets the handlers for failures.</summary>
    internal AnimationErrorEventHandler? Error { get; set; }

    /// <summary>Gets or sets the handlers for a loaded source.</summary>
    internal AnimationLoadedEventHandler? Loaded { get; set; }

    /// <summary>Calls the handlers that match the event data.</summary>
    /// <param name="element">The element that holds the handlers.</param>
    /// <param name="e">The event data. Its type decides which handlers run.</param>
    internal void Invoke(DependencyObject element, AnimationEventArgs e)
    {
        switch (e)
        {
            case AnimationCompletedEventArgs completed:
            {
                Completed?.Invoke(element, completed);
                break;
            }

            case AnimationStartedEventArgs started:
            {
                Started?.Invoke(element, started);
                break;
            }

            case DownloadProgressEventArgs progress:
            {
                DownloadProgress?.Invoke(element, progress);
                break;
            }

            case AnimationErrorEventArgs error:
            {
                Error?.Invoke(element, error);
                break;
            }

            case AnimationLoadedEventArgs loaded:
            {
                Loaded?.Invoke(element, loaded);
                break;
            }
        }
    }
}
