// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Lays out one element per column, with the widths that all rows and the headers share.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public abstract class GridViewRowPresenterBase : Panel
{
    /// <summary>Identifies the <see cref="View"/> dependency property.</summary>
    public static readonly DependencyProperty ViewProperty = DependencyProperty.Register(
        nameof(View),
        typeof(GridView),
        typeof(GridViewRowPresenterBase),
        new(null, OnViewPropertyChanged));

    /// <summary>The columns whose changes are observed.</summary>
    private readonly List<GridViewColumn> _observedColumns = [];

    /// <summary>The view whose header settings are observed.</summary>
    private GridView? _observedView;

    /// <summary>The collection whose changes are observed.</summary>
    private GridViewColumnCollection? _observedCollection;

    /// <summary>Whether a measure pass of this presenter is running.</summary>
    private bool _isMeasuring;

    /// <summary>Initializes a new instance of the <see cref="GridViewRowPresenterBase"/> class.</summary>
    private protected GridViewRowPresenterBase()
    {
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<GridViewRowPresenterBase>(static element => element.OnUnloaded());
    }

    /// <summary>Gets or sets the view that supplies the columns.</summary>
    public GridView? View
    {
        get => (GridView?)GetValue(ViewProperty);
        set => SetValue(ViewProperty, value);
    }

    /// <summary>Gets the columns to show.</summary>
    public GridViewColumnCollection? Columns => View?.Columns;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Children.Count} children";

    /// <summary>Creates the element for a column.</summary>
    /// <param name="column">The column to show.</param>
    /// <returns>The new element.</returns>
    private protected abstract UIElement CreateCell(GridViewColumn column);

    /// <summary>Adds the elements that do not belong to a column, after all cells.</summary>
    private protected virtual void AddExtraChildren()
    {
    }

    /// <summary>Applies changed header settings of the view.</summary>
    private protected virtual void ApplyHeaderSettings()
    {
    }

    /// <summary>Releases an element before it is removed.</summary>
    /// <param name="cell">The element that is no longer used.</param>
    private protected virtual void ReleaseCell(UIElement cell)
    {
    }

    /// <summary>Creates all elements again.</summary>
    private protected void RebuildCells()
    {
        foreach (var child in Children)
        {
            ReleaseCell(child);
        }

        Children.Clear();
        if (Columns is { } columns)
        {
            foreach (var column in columns)
            {
                Children.Add(CreateCell(column));
            }
        }

        AddExtraChildren();
        InvalidateMeasure();
    }

    /// <summary>Measures the cells and widens automatic columns to fit them.</summary>
    /// <param name="availableSize">The space that is available for the row.</param>
    /// <returns>The size that all columns need together.</returns>
    private protected Size MeasureCells(Size availableSize)
    {
        if (Columns is not { } columns)
        {
            return default;
        }

        var width = 0D;
        var height = 0D;
        _isMeasuring = true;
        for (var i = 0; i < columns.Count && i < Children.Count; i++)
        {
            var column = columns[i];
            var cell = Children[i];
            if (double.IsFinite(column.Width))
            {
                cell.Measure(new(column.ActualWidth, availableSize.Height));
            }
            else
            {
                cell.Measure(new(column.MaxWidth, availableSize.Height));
                column.IncludeContentWidth(cell.DesiredSize.Width);
            }

            width += column.ActualWidth;
            height = Math.Max(height, cell.DesiredSize.Height);
        }

        _isMeasuring = false;
        return new(width, height);
    }

    /// <summary>Places the cells next to each other.</summary>
    /// <param name="finalSize">The space of the row.</param>
    /// <param name="offset">The left edge of the first column.</param>
    /// <returns>The right edge of the last column.</returns>
    private protected double ArrangeCells(Size finalSize, double offset)
    {
        if (Columns is not { } columns)
        {
            return offset;
        }

        for (var i = 0; i < columns.Count && i < Children.Count; i++)
        {
            var width = columns[i].ActualWidth;
            Children[i].Arrange(new(offset, 0D, width, finalSize.Height));
            offset += width;
        }

        return offset;
    }

    /// <summary>Shows the columns of the new view.</summary>
    /// <param name="d">The presenter whose view changed.</param>
    /// <param name="e">The property change data.</param>
    private static void OnViewPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var presenter = (GridViewRowPresenterBase)d;
        presenter.StopObserving();
        presenter.StartObserving();
        presenter.RebuildCells();
    }

    /// <summary>Observes the columns again after the presenter returned to the screen.</summary>
    /// <param name="sender">The presenter.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_observedCollection is not null || Columns is null)
        {
            return;
        }

        StartObserving();
        RebuildCells();
    }

    /// <summary>Stops observing the columns, so that they do not keep the presenter alive.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded() => StopObserving();

    /// <summary>Starts observing the collection and each column in it.</summary>
    private void StartObserving()
    {
        if (Columns is not { } columns)
        {
            return;
        }

        _observedCollection = columns;
        _observedView = View;
        _observedView?.HeaderSettingsChanged += OnHeaderSettingsChanged;
        columns.CollectionChanged += OnCollectionChanged;
        foreach (var column in columns)
        {
            column.ActualWidthChanged += OnColumnWidthChanged;
            column.ContentChanged += OnColumnContentChanged;
            _observedColumns.Add(column);
        }
    }

    /// <summary>Stops observing the collection and its columns.</summary>
    private void StopObserving()
    {
        _observedView?.HeaderSettingsChanged -= OnHeaderSettingsChanged;
        _observedView = null;
        _observedCollection?.CollectionChanged -= OnCollectionChanged;
        _observedCollection = null;
        foreach (var column in _observedColumns)
        {
            column.ActualWidthChanged -= OnColumnWidthChanged;
            column.ContentChanged -= OnColumnContentChanged;
        }

        _observedColumns.Clear();
    }

    /// <summary>Shows columns that were added, removed or moved.</summary>
    /// <param name="sender">The column collection.</param>
    /// <param name="e">The collection change data.</param>
    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        StopObserving();
        StartObserving();
        RebuildCells();
    }

    /// <summary>Lays out the row again with the new column width.</summary>
    /// <param name="sender">The column that changed.</param>
    /// <param name="e">The event data.</param>
    private void OnColumnWidthChanged(object? sender, EventArgs e)
    {
        // The running measure pass already uses the new width.
        if (_isMeasuring)
        {
            return;
        }

        InvalidateMeasure();
        InvalidateArrange();
    }

    /// <summary>Applies changed header settings of the view.</summary>
    /// <param name="sender">The view.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnHeaderSettingsChanged(object? sender, EventArgs e) => ApplyHeaderSettings();

    /// <summary>Creates the elements again when a column shows its content in another way.</summary>
    /// <param name="sender">The column that changed.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnColumnContentChanged(object? sender, EventArgs e) => RebuildCells();
}
