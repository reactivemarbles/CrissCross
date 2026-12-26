// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Provides the external URI requested by a BBCode hyperlink.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class BBCodeExternalLinkRequestedEventArgs : EventArgs
{
    /// <summary>Initializes a new instance of the <see cref="BBCodeExternalLinkRequestedEventArgs"/> class.</summary>
    /// <param name="uri">The allowed external URI requested by the user.</param>
    /// <exception cref="ArgumentNullException">Thrown when <c>uri</c> is <see langword="null"/>.</exception>
    public BBCodeExternalLinkRequestedEventArgs(Uri uri) => Uri = uri ?? throw new ArgumentNullException(nameof(uri));

    /// <summary>Gets the external URI requested by the user.</summary>
    public Uri Uri { get; }

    /// <summary>Gets or sets a value indicating whether the application opened the link itself. The default is <c>false</c>, which opens the link in the user's browser or mail program.</summary>
    public bool Handled { get; set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
