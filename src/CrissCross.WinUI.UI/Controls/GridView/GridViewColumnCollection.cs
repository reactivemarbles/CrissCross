// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Holds the columns of a <see cref="GridView"/> in display order.</summary>
[DebuggerDisplay("Count = {Count}")]
public sealed class GridViewColumnCollection : ObservableCollection<GridViewColumn>;
