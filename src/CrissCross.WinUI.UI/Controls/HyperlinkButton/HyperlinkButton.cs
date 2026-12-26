// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button that opens a link.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class HyperlinkButton : Button
{
    /// <summary>Property for <see cref="NavigateUri"/>.</summary>
    public static readonly DependencyProperty NavigateUriProperty = DependencyProperty.Register(
        nameof(NavigateUri),
        typeof(string),
        typeof(HyperlinkButton),
        new(string.Empty));

    /// <summary>Initializes a new instance of the <see cref="HyperlinkButton"/> class.</summary>
    public HyperlinkButton()
    {
        DefaultStyleKey = typeof(HyperlinkButton);
        Click += (_, _) => OnClick();
    }

    /// <summary>Gets or sets the URL (or application shortcut) to open.</summary>
    public string NavigateUri
    {
        get => (GetValue(NavigateUriProperty) as string) ?? string.Empty;
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Opens the link in its default application after the normal click action.</summary>
    protected virtual void OnClick()
    {
        if (!Uri.TryCreate(NavigateUri, UriKind.Absolute, out var uri))
        {
            return;
        }

        _ = LaunchAsync(uri);
    }

    /// <summary>Opens a link. A link that cannot be opened is written to the trace output.</summary>
    /// <param name="uri">The link.</param>
    /// <returns>A task that completes when Windows has handled the link.</returns>
    private static async Task LaunchAsync(Uri uri)
    {
        try
        {
            if (await Launcher.LaunchUriAsync(uri))
            {
                return;
            }

            Trace.TraceError("The link could not be opened.");
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException or ArgumentException)
        {
            Trace.TraceError(exception.ToString());
        }
    }
}
