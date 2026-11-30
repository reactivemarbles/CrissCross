// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Identifies a typed navigation lookup key and its request options.</summary>
/// <typeparam name="TKey">The navigation lookup key type.</typeparam>
[System.Diagnostics.DebuggerDisplay("NavigationKeyRequest: {Key}")]
public sealed class NavigationKeyRequest<TKey>
    where TKey : class
{
    /// <summary>Gets the runtime navigation lookup key.</summary>
    public System.Type Key => typeof(TKey);

    /// <summary>Gets or sets the navigation request options.</summary>
    public NavigationRequestOptions Options { get; set; } = new();
}
