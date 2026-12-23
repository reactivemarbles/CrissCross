// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows active search filters as individual items.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class FilterBar : ItemsControl, IItemCommandSource
{
    /// <summary>Property for <see cref="QueryState"/>.</summary>
    public static readonly DependencyProperty QueryStateProperty = DependencyProperty.Register(
        nameof(QueryState),
        typeof(SearchQueryState),
        typeof(FilterBar),
        new(null, OnQueryStateChanged));

    /// <summary>Property for <see cref="RemoveFilterCommand"/>.</summary>
    public static readonly DependencyProperty RemoveFilterCommandProperty = DependencyProperty.Register(
        nameof(RemoveFilterCommand),
        typeof(ICommand),
        typeof(FilterBar),
        new(null));

    /// <summary>Property for <see cref="ClearAllCommand"/>.</summary>
    public static readonly DependencyProperty ClearAllCommandProperty = DependencyProperty.Register(
        nameof(ClearAllCommand),
        typeof(ICommand),
        typeof(FilterBar),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="FilterBar"/> class.</summary>
    public FilterBar() => DefaultStyleKey = typeof(FilterBar);

    /// <summary>Gets or sets the aggregate search state that supplies active filter tokens.</summary>
    public SearchQueryState? QueryState
    {
        get => (SearchQueryState?)GetValue(QueryStateProperty);
        set => SetValue(QueryStateProperty, value);
    }

    /// <summary>Gets or sets the command invoked for an individual removable filter token.</summary>
    public ICommand? RemoveFilterCommand
    {
        get => (ICommand?)GetValue(RemoveFilterCommandProperty);
        set => SetValue(RemoveFilterCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked to clear all active filters.</summary>
    public ICommand? ClearAllCommand
    {
        get => (ICommand?)GetValue(ClearAllCommandProperty);
        set => SetValue(ClearAllCommandProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    bool IItemCommandSource.HasItemCommand(string name) => name == nameof(RemoveFilterCommand);

    /// <summary>Uses the new search state's active filters as the source for the displayed items.</summary>
    /// <param name="dependencyObject">The filter bar whose search state changed.</param>
    /// <param name="args">The property change data. A null state leaves the item source unchanged.</param>
    private static void OnQueryStateChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not FilterBar filterBar || args.NewValue is not SearchQueryState state)
        {
            return;
        }

        filterBar.SetValue(ItemsSourceProperty, state.ActiveFilters);
    }
}
