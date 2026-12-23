// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows its items with a template, or in columns when a <see cref="GridView"/> is assigned.</summary>
[TemplatePart(Name = PartScrollViewer, Type = typeof(ScrollViewer))]
[TemplateVisualState(GroupName = "EnabledStates", Name = "Enabled")]
[TemplateVisualState(GroupName = "EnabledStates", Name = "Disabled")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ListView : Microsoft.UI.Xaml.Controls.ListView, IDisposable
{
    /// <summary>Dependency property backing <see cref="ViewState"/>.</summary>
    public static readonly DependencyProperty ViewStateProperty = DependencyProperty.Register(
        nameof(ViewState),
        typeof(ListViewViewState),
        typeof(ListView),
        new(ListViewViewState.Default, OnViewStatePropertyChanged));

    /// <summary>Dependency property backing <see cref="View"/>.</summary>
    public static readonly DependencyProperty ViewProperty = DependencyProperty.Register(
        nameof(View),
        typeof(GridView),
        typeof(ListView),
        new(null, OnViewPropertyChanged));

    /// <summary>Dependency property backing <see cref="GridViewTemplate"/>.</summary>
    public static readonly DependencyProperty GridViewTemplateProperty = DependencyProperty.Register(
        nameof(GridViewTemplate),
        typeof(ControlTemplate),
        typeof(ListView),
        new(null, static (d, _) => ((ListView)d).ApplyViewTemplate()));

    /// <summary>The name of the scroll viewer in the template.</summary>
    private const string PartScrollViewer = "ScrollViewer";

    /// <summary>The name of the header row in the template.</summary>
    private const string PartHeaderRow = "PART_HeaderRow";

    /// <summary>The scroll viewer of the current template.</summary>
    private ScrollViewer? _scrollViewer;

    /// <summary>The header row of the current template.</summary>
    private GridViewHeaderRowPresenter? _headerRow;

    /// <summary>The token of the callback that follows horizontal scrolling.</summary>
    private long _offsetToken;

    /// <summary>Prevents cleanup from running more than once.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="ListView"/> class.</summary>
    public ListView()
    {
        DefaultStyleKey = typeof(ListView);
        IsEnabledChanged += OnIsEnabledChanged;
    }

    /// <summary>Occurs when the user clicks a column header. The sender is the <see cref="GridViewColumnHeader"/>.</summary>
    public event EventHandler<RoutedEventArgs>? ColumnHeaderClick;

    /// <summary>Gets or sets the current visual state of the list (Default or GridView).</summary>
    /// <remarks>A new <see cref="View"/> also sets this value.</remarks>
    public ListViewViewState ViewState
    {
        get => (ListViewViewState)GetValue(ViewStateProperty);
        set => SetValue(ViewStateProperty, value);
    }

    /// <summary>Gets or sets the columns to show, or <c>null</c> to show each item with the item template.</summary>
    public GridView? View
    {
        get => (GridView?)GetValue(ViewProperty);
        set => SetValue(ViewProperty, value);
    }

    /// <summary>Gets or sets the template used while the items are shown in columns.</summary>
    public ControlTemplate? GridViewTemplate
    {
        get => (ControlTemplate?)GetValue(GridViewTemplateProperty);
        set => SetValue(GridViewTemplateProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {ViewState}";

    /// <summary>Stops following the template parts.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Applies the column template while the items are rows of cells, or else the template of the style.</summary>
    /// <param name="control">The list or the list item.</param>
    /// <param name="state">How the items are shown.</param>
    /// <param name="gridViewTemplate">The template for rows of cells.</param>
    internal static void ApplyViewTemplate(Control control, ListViewViewState state, ControlTemplate? gridViewTemplate)
    {
        if (state == ListViewViewState.GridView && gridViewTemplate is not null)
        {
            control.Template = gridViewTemplate;
            return;
        }

        control.ClearValue(Control.TemplateProperty);
    }

    /// <summary>Lets a derived list respond when the visual state changes.</summary>
    /// <param name="e">The old and new visual states.</param>
    protected virtual void OnViewStateChanged(DependencyPropertyChangedEventArgs e)
    {
    }

    /// <summary>Stops following the template parts when the list is explicitly disposed.</summary>
    /// <param name="disposing">True to detach the event handlers. False leaves them untouched.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0 || !disposing)
        {
            return;
        }

        IsEnabledChanged -= OnIsEnabledChanged;
        DetachParts();
    }

    /// <summary>Connects the header row and the scroll viewer of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        DetachParts();
        _scrollViewer = GetTemplateChild(PartScrollViewer) as ScrollViewer;
        _headerRow = GetTemplateChild(PartHeaderRow) as GridViewHeaderRowPresenter;
        _headerRow?.HeaderClick += OnHeaderClick;
        if (_scrollViewer is not null)
        {
            _offsetToken = _scrollViewer.RegisterPropertyChangedCallback(ScrollViewer.HorizontalOffsetProperty, OnHorizontalOffsetChanged);
        }

        UpdateHeaderRow();
        UpdateEnabledState();
    }

    /// <summary>Creates the container for an item.</summary>
    /// <returns>A new <see cref="ListViewItem"/>.</returns>
    protected override DependencyObject GetContainerForItemOverride() => new ListViewItem();

    /// <summary>Shows an item in its container and passes the columns to it.</summary>
    /// <param name="element">The container.</param>
    /// <param name="item">The item to show.</param>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        UpdateContainer(element);
    }

    /// <summary>Applies a new visual state to the list and its items.</summary>
    /// <param name="d">The list whose visual state changed.</param>
    /// <param name="e">The change data passed to the list.</param>
    private static void OnViewStatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var list = (ListView)d;
        list.ApplyViewTemplate();
        list.UpdateContainers();
        list.OnViewStateChanged(e);
    }

    /// <summary>Shows the new view and selects the visual state that fits it.</summary>
    /// <param name="d">The list whose view changed.</param>
    /// <param name="e">The change data.</param>
    private static void OnViewPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var list = (ListView)d;
        list.ViewState = e.NewValue is null ? ListViewViewState.Default : ListViewViewState.GridView;
        list.UpdateHeaderRow();
        list.UpdateContainers();
    }

    /// <summary>Applies the template that fits the view state.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyViewTemplate() => ApplyViewTemplate(this, ViewState, GridViewTemplate);

    /// <summary>Disconnects the parts of the previous template.</summary>
    private void DetachParts()
    {
        _headerRow?.HeaderClick -= OnHeaderClick;
        _headerRow = null;
        _scrollViewer?.UnregisterPropertyChangedCallback(ScrollViewer.HorizontalOffsetProperty, _offsetToken);
        _scrollViewer = null;
    }

    /// <summary>Passes the columns and the view state to all existing containers.</summary>
    private void UpdateContainers()
    {
        if (ItemsPanelRoot is not { } panel)
        {
            return;
        }

        foreach (var container in panel.Children)
        {
            UpdateContainer(container);
        }
    }

    /// <summary>Passes the columns and the view state to a container.</summary>
    /// <param name="container">The container to update.</param>
    private void UpdateContainer(DependencyObject container)
    {
        if (container is not ListViewItem item)
        {
            return;
        }

        item.View = View;
        item.ViewState = ViewState;
    }

    /// <summary>Passes the view and the scroll position to the header row.</summary>
    private void UpdateHeaderRow()
    {
        if (_headerRow is not { } headerRow)
        {
            return;
        }

        headerRow.View = View;
        headerRow.HorizontalOffset = _scrollViewer?.HorizontalOffset ?? 0D;
    }

    /// <summary>Shows whether the list is enabled.</summary>
    private void UpdateEnabledState() => _ = VisualStateManager.GoToState(this, IsEnabled ? "Enabled" : "Disabled", false);

    /// <summary>Shows a change of the enabled state.</summary>
    /// <param name="sender">The list.</param>
    /// <param name="e">The change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e) => UpdateEnabledState();

    /// <summary>Moves the headers sideways together with the rows.</summary>
    /// <param name="sender">The scroll viewer.</param>
    /// <param name="property">The property that changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnHorizontalOffsetChanged(DependencyObject sender, DependencyProperty property) =>
        _headerRow?.HorizontalOffset = ((ScrollViewer)sender).HorizontalOffset;

    /// <summary>Reports a click on a column header.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnHeaderClick(object? sender, RoutedEventArgs e) => ColumnHeaderClick?.Invoke(sender, e);
}
