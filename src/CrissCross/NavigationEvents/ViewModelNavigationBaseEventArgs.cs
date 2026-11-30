// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.Serialization;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>View Model Navigation Base Event Args.</summary>
/// <param name="from">The navigation source.</param>
/// <param name="to">The navigation destination.</param>
/// <param name="navigationParameter">The navigation parameter.</param>
/// <remarks>Initializes shared navigation event state.</remarks>
/// <seealso cref="EventArgs" />
[System.Diagnostics.DebuggerDisplay("ViewModelNavigationBaseEventArgs: {From}")]
[DataContract]
public class ViewModelNavigationBaseEventArgs(
    IRxObject? from = null,
    IRxObject? to = null,
    object? navigationParameter = null) : EventArgs, IViewModelNavigationBaseEventArgs
{
    /// <summary>Gets where navigation starts.</summary>
    /// <value>From.</value>
    [DataMember]
    public IRxObject? From { get; protected set; } = from;

    /// <summary>Gets the navigation parameter.</summary>
    /// <value>The navigation parameter.</value>
    [DataMember]
    public object? NavigationParameter { get; protected set; } = navigationParameter;

    /// <summary>Gets where navigation ends.</summary>
    /// <value>To.</value>
    [DataMember]
    public IRxObject? To { get; protected set; } = to;
}
