// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a descriptor-driven property inspector surface.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplatePart(Name = CategoriesPart, Type = typeof(ItemsControl))]
public partial class PropertyGridLite : Control
{
    /// <summary>Property for <see cref="InspectorState"/>.</summary>
    public static readonly DependencyProperty InspectorStateProperty = DependencyProperty.Register(
        nameof(InspectorState),
        typeof(PropertyGridState),
        typeof(PropertyGridLite),
        new(null, static (d, _) => ((PropertyGridLite)d).OnInspectorStateChanged()));

    /// <summary>Property for <see cref="SearchText"/>.</summary>
    public static readonly DependencyProperty SearchTextProperty = DependencyProperty.Register(
        nameof(SearchText),
        typeof(string),
        typeof(PropertyGridLite),
        new(null, static (d, _) => ((PropertyGridLite)d).UpdateVisibleProperties()));

    /// <summary>The name of the list of categories.</summary>
    private const string CategoriesPart = "PART_Categories";

    /// <summary>The list of categories.</summary>
    private ItemsControl? _categories;

    /// <summary>Initializes a new instance of the <see cref="PropertyGridLite"/> class.</summary>
    public PropertyGridLite()
    {
        DefaultStyleKey = typeof(PropertyGridLite);
        _commitCommand = new(CommitChanges, () => InspectorState is { CanCommit: true });
        _resetCommand = new(ResetChanges, () => InspectorState is { CanReset: true });
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _categories = GetTemplateChild(CategoriesPart) as ItemsControl;
        UpdateVisibleProperties();
    }

    /// <summary>Shows the new state and checks the commands again.</summary>
    private void OnInspectorStateChanged()
    {
        UpdateVisibleProperties();
        _commitCommand.RaiseCanExecuteChanged();
        _resetCommand.RaiseCanExecuteChanged();
    }

    /// <summary>Shows the properties that match the search text. Without search text, the filter of the state applies.</summary>
    private void UpdateVisibleProperties()
    {
        if (_categories is null)
        {
            return;
        }

        _categories.ItemsSource = string.IsNullOrWhiteSpace(SearchText) ? InspectorState?.Categories : CreateVisibleState().Categories;
    }
}
