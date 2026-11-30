// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Provides a reference to this library's assembly.</summary>
public static class UiAssembly
{
    /// <summary>Gets the assembly that defines the WPF UI controls.</summary>
    public static Assembly Assembly => typeof(UiAssembly).Assembly;
}
