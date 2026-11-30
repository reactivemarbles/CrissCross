// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

// Copyright (c) Chris Pulman. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using UIKit;

namespace CrissCross.MAUI.Test
{
    /// <summary>Holds the startup method of the Mac Catalyst test app.</summary>
    public static class Program
    {
        /// <summary>Starts the application and uses <see cref="AppDelegate"/> as its application delegate.</summary>
        /// <param name="args">The command-line arguments, which the method passes to the platform.</param>
        private static void Main(string[] args)
        {
            // if you want to use a different Application Delegate class from "AppDelegate"
            // you can specify it here.
            UIApplication.Main(args, null, typeof(AppDelegate));
        }
    }
}
