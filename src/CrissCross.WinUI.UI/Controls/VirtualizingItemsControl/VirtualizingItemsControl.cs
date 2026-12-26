// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows wrapped items and creates elements only for those near the visible area.</summary>
/// <remarks>
/// Each element comes from the item template and has no container, so item container styles do not apply.
/// </remarks>
[TemplatePart(Name = PartItemsPanel, Type = typeof(VirtualizingPanelBase))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class VirtualizingItemsControl : ItemsControl
{
    /// <summary>Property for <see cref="CacheLengthUnit"/>.</summary>
    public static readonly DependencyProperty CacheLengthUnitProperty = DependencyProperty.Register(
        nameof(CacheLengthUnit),
        typeof(VirtualizationCacheLengthUnit),
        typeof(VirtualizingItemsControl),
        new(VirtualizationCacheLengthUnit.Page, static (d, _) => ((VirtualizingItemsControl)d).UpdatePanel()));

    /// <summary>The name of the panel in the template.</summary>
    private const string PartItemsPanel = "PART_ItemsPanel";

    /// <summary>The panel of the current template.</summary>
    private VirtualizingPanelBase? _panel;

    /// <summary>Initializes a new instance of the <see cref="VirtualizingItemsControl"/> class.</summary>
    public VirtualizingItemsControl()
    {
        DefaultStyleKey = typeof(VirtualizingItemsControl);
        _ = RegisterPropertyChangedCallback(ItemsSourceProperty, static (d, _) => ((VirtualizingItemsControl)d).UpdatePanel());
    }

    /// <summary>Gets or sets the unit of the cache around the visible area. The cache has a length of one unit.</summary>
    public VirtualizationCacheLengthUnit CacheLengthUnit
    {
        get => (VirtualizationCacheLengthUnit)GetValue(CacheLengthUnitProperty);
        set => SetValue(CacheLengthUnitProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Items.Count} items";

    /// <summary>Shows the items in the panel of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _panel?.ItemsSource = null;
        _panel = GetTemplateChild(PartItemsPanel) as VirtualizingPanelBase;
        UpdatePanel();
    }

    /// <summary>Shows the items with the new template.</summary>
    /// <param name="oldItemTemplate">The previous template.</param>
    /// <param name="newItemTemplate">The new template.</param>
    protected override void OnItemTemplateChanged(DataTemplate oldItemTemplate, DataTemplate newItemTemplate)
    {
        base.OnItemTemplateChanged(oldItemTemplate, newItemTemplate);
        UpdatePanel();
    }

    /// <summary>Shows the items with the templates of the new selector.</summary>
    /// <param name="oldItemTemplateSelector">The previous selector.</param>
    /// <param name="newItemTemplateSelector">The new selector.</param>
    protected override void OnItemTemplateSelectorChanged(
        DataTemplateSelector oldItemTemplateSelector,
        DataTemplateSelector newItemTemplateSelector)
    {
        base.OnItemTemplateSelectorChanged(oldItemTemplateSelector, newItemTemplateSelector);
        UpdatePanel();
    }

    /// <summary>Passes the items, their template and the cache unit to the panel.</summary>
    private void UpdatePanel()
    {
        if (_panel is not { } panel)
        {
            return;
        }

        panel.CacheLengthUnit = CacheLengthUnit;
        object? template = ItemTemplate;
        template ??= ItemTemplateSelector;
        if (!ReferenceEquals(panel.ItemTemplate, template))
        {
            panel.ItemTemplate = template;
        }

        var items = ItemsSource ?? Items;
        if (ReferenceEquals(panel.ItemsSource, items))
        {
            return;
        }

        panel.ItemsSource = items;
    }
}
