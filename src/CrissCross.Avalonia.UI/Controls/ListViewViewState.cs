// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The kind of view a list view is using to lay out its items.</summary>
public enum ListViewViewState
{
    /// <summary>The list view uses its default layout.</summary>
    Default = 0,

    /// <summary>The list view uses a grid view, which lays out item details in columns.</summary>
    GridView = 1,
}
