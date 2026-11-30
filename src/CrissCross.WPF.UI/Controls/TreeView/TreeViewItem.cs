// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows an optional CrissCross icon beside a WPF tree item.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class TreeViewItem : System.Windows.Controls.TreeViewItem
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(TreeViewItem),
        new(null, IconPropertyChanged));

    /// <summary>Identifies the dependency property that controls whether the icon is shown.</summary>
    /// <remarks>Styles, templates, and code can set this property. The default collapses the icon. Hidden keeps its layout space.</remarks>
    public static readonly DependencyProperty IconVisibilityProperty = DependencyProperty.Register(
        nameof(IconVisibility),
        typeof(Visibility),
        typeof(TreeViewItem),
        new(Visibility.Collapsed));

    /// <summary>Gets or sets the icon shown beside this item. Null collapses the icon.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set
        {
            SetValue(IconVisibilityProperty, value is null ? Visibility.Collapsed : Visibility.Visible);
            SetValue(IconProperty, value);
        }
    }

    /// <summary>Gets or sets the visibility of the icon associated with the control.</summary>
    /// <remarks>A value of <see cref="Visibility.Visible"/> displays the icon, while <see
    /// cref="Visibility.Collapsed"/> hides it. Changing this property may affect the layout of the control.</remarks>
    public Visibility IconVisibility
    {
        get => (Visibility)GetValue(IconVisibilityProperty);
        set => SetValue(IconVisibilityProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc/>
    protected override DependencyObject GetContainerForItemOverride() => new TreeViewItem();

    /// <inheritdoc/>
    protected override bool IsItemItsOwnContainerOverride(object item) => item is TreeViewItem;

    /// <summary>Shows the icon when one is assigned and collapses it when none is assigned.</summary>
    /// <param name="d">The object whose icon changed. The callback acts only on CrissCross tree items.</param>
    /// <param name="e">The change data that supplies the new icon.</param>
    private static void IconPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TreeViewItem item)
        {
            return;
        }

        item.IconVisibility = e.NewValue is null ? Visibility.Collapsed : Visibility.Visible;
    }
}
