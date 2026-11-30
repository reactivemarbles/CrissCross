// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Identifies the logical name used when registering a navigation host.</summary>
public interface ISetNavigation
{
    /// <summary>Gets the logical name under which to register the navigation host.</summary>
    string? Name { get; }
}
