// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Identifies the host window for message boxes requested by a view or view model.</summary>
public interface ICanShowMessages
{
    /// <summary>Gets the name of the window registered to display this requester's message boxes.</summary>
    string Owner { get; }
}
