// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

// Copyright (c) Chris Pulman. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using Foundation;

namespace CrissCross.MAUI.Test
{
    /// <summary>The Mac Catalyst application delegate that starts the .NET Multi-platform App UI (MAUI) test app.</summary>
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        /// <summary>Creates and configures the MAUI app.</summary>
        /// <returns>The configured app that <c>MauiProgram</c> builds.</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
