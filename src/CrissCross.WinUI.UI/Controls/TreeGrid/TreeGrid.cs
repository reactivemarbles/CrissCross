// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows selectable rows below a row of configurable headers.</summary>
[TemplatePart(Name = PartHeaders, Type = typeof(ItemsControl))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class TreeGrid : Microsoft.UI.Xaml.Controls.ListView
{
    /// <summary>The name of the control that shows the headers in the template.</summary>
    private const string PartHeaders = "PART_Headers";

    /// <summary>The control that shows the headers in the current template.</summary>
    private ItemsControl? _headersPart;

    /// <summary>Initializes a new instance of the <see cref="TreeGrid"/> class.</summary>
    public TreeGrid()
    {
        DefaultStyleKey = typeof(TreeGrid);
        Headers.CollectionChanged += (_, _) => OnHeadersChanged();
    }

    /// <summary>Gets the headers of the grid in display order.</summary>
    public ObservableCollection<TreeGridHeader> Headers { get; } = [];

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Headers.Count} headers";

    /// <summary>Lets a derived grid respond when headers are added, removed or moved.</summary>
    protected virtual void OnHeadersChanged()
    {
    }

    /// <summary>Lets a derived grid respond when the rows change.</summary>
    protected virtual void OnContentChanged()
    {
    }

    /// <summary>Shows the headers in the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // A header can have only one parent, so the previous template must release it first.
        _headersPart?.ItemsSource = null;
        _headersPart = GetTemplateChild(PartHeaders) as ItemsControl;
        _headersPart?.ItemsSource = Headers;
    }

    /// <summary>Reports a change of the rows.</summary>
    /// <param name="e">The change data.</param>
    protected override void OnItemsChanged(object e)
    {
        base.OnItemsChanged(e);
        OnContentChanged();
    }

    /// <summary>Creates the container for a row.</summary>
    /// <returns>A new <see cref="TreeGridItem"/>.</returns>
    protected override DependencyObject GetContainerForItemOverride() => new TreeGridItem();
}
