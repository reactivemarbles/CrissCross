// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A control with commands for the buttons in its item templates.</summary>
internal interface IItemCommandSource
{
    /// <summary>Checks whether the control has a command for its items.</summary>
    /// <param name="name">The name of the command property.</param>
    /// <returns><see langword="true"/> when item buttons can use the property.</returns>
    bool HasItemCommand(string name);
}
