// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Tells how a <see cref="ListView"/> shows its items.</summary>
public enum ListViewViewState
{
    /// <summary>Each item is shown with the item template.</summary>
    Default = 0,

    /// <summary>Each item is a row of cells below column headers.</summary>
    GridView = 1,
}
