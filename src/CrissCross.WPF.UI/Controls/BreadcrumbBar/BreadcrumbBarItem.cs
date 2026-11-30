// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents an item in a <see cref="BreadcrumbBar"/> control.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class BreadcrumbBarItem : System.Windows.Controls.ContentControl
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(BreadcrumbBarItem),
        new(null, null, IconSourceElementConverter.ConvertToIconElement));

    /// <summary>Property for <see cref="IconMargin"/>.</summary>
    public static readonly DependencyProperty IconMarginProperty = DependencyProperty.Register(
        nameof(IconMargin),
        typeof(Thickness),
        typeof(BreadcrumbBarItem),
        new(new Thickness(0)));

    /// <summary>Property for <see cref="IsLast"/>.</summary>
    public static readonly DependencyProperty IsLastProperty = DependencyProperty.Register(
        nameof(IsLast),
        typeof(bool),
        typeof(BreadcrumbBarItem),
        new(false));

    /// <summary>Property for <see cref="Self"/>.</summary>
    public static readonly DependencyProperty SelfProperty = DependencyProperty.Register(
        nameof(Self),
        typeof(BreadcrumbBarItem),
        typeof(BreadcrumbBarItem),
        new(null));

    /// <summary>Property for <see cref="NavigationType"/>.</summary>
    public static readonly DependencyProperty NavigationTypeProperty = DependencyProperty.Register(
        nameof(NavigationType),
        typeof(Type),
        typeof(BreadcrumbBarItem),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBarItem"/> class.</summary>
    public BreadcrumbBarItem() => Self = this;

    /// <summary>Gets or sets the view model type that the bar navigates to when the item is clicked.</summary>
    /// <value>Set this to a type registered with the navigation host.</value>
    public Type NavigationType
    {
        get => (Type)GetValue(NavigationTypeProperty);
        set => SetValue(NavigationTypeProperty, value);
    }

    /// <summary>Gets a reference to this item for use in template bindings.</summary>
    public BreadcrumbBarItem Self
    {
        get => (BreadcrumbBarItem)GetValue(SelfProperty);
        private set => SetValue(SelfProperty, value);
    }

    /// <summary>Gets or sets the icon beside the item content. The default is no icon.</summary>
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the space around the icon in device-independent pixels. The default is zero.</summary>
    public Thickness IconMargin
    {
        get => (Thickness)GetValue(IconMarginProperty);
        set => SetValue(IconMarginProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the current item is the last one.</summary>
    public bool IsLast
    {
        get => (bool)GetValue(IsLastProperty);
        set => SetValue(IsLastProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
