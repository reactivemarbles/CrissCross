// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Provides a reference to this library's assembly.</summary>
public static class UiAssembly
{
    /// <summary>Gets the assembly that defines the WinUI UI controls.</summary>
    public static Assembly Assembly => typeof(UiAssembly).Assembly;
}
