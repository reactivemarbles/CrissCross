// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using UIKit;

namespace CrissCross.Avalonia.Test.IOS;

/// <summary>Starts the iOS version of the Avalonia test application.</summary>
public static class Program
{
    /// <summary>The entry point of the application. It starts iOS with <c>AppDelegate</c> as the application delegate.</summary>
    /// <param name="args">The command-line arguments, which are passed to iOS.</param>
    public static void Main(string[] args)
    {
        // if you want to use a different Application Delegate class from "AppDelegate"
        // you can specify it here.
        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
