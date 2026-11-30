// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Lets an object control how the settings store tracks its properties.</summary>
public interface ITrackingAware
{
    /// <summary>Allows an object to configure its tracking.</summary>
    /// <param name="configuration">The settings to update with tracked properties, identifiers and event triggers.</param>
    void ConfigureTracking(TrackingConfiguration configuration);
}
