// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Describes a failure to open a document hyperlink.</summary>
/// <param name="navigationUri">The requested navigation address.</param>
/// <param name="message">The failure explanation.</param>
[System.Diagnostics.DebuggerDisplay("RichTextHyperlinkNavigationFailedEventArgs: {NavigationUri}")]
public sealed class RichTextHyperlinkNavigationFailedEventArgs(string navigationUri, string message) : EventArgs
{
    /// <summary>Gets the requested navigation address.</summary>
    public string NavigationUri { get; } = navigationUri;

    /// <summary>Gets the failure explanation.</summary>
    public string Message { get; } = message;
}
