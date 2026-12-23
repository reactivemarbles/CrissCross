// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Used to initialize the library controls with static values.</summary>
public static class ControlsServices
{
    /// <summary>Gets the ControlsServiceProvider value.</summary>
    internal static IServiceProvider? ControlsServiceProvider { get; private set; }

    /// <summary>Accepts a ServiceProvider for configuring dependency injection.</summary>
    /// <param name="serviceProvider">The service provider.</param>
    public static void Initialize(IServiceProvider serviceProvider)
    {
        ArgumentExceptionHelper.ThrowIfNull(serviceProvider);
        ControlsServiceProvider = serviceProvider;
    }
}
