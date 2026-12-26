// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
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
