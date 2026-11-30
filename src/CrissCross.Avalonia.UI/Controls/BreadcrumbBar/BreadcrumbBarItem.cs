// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents an item in a <see cref="BreadcrumbBar"/> control.</summary>
[System.Diagnostics.DebuggerDisplay("BreadcrumbBarItem: {NavigationType}")]
public class BreadcrumbBarItem : global::Avalonia.Controls.ContentControl
{
    /// <summary>Identifies the <see cref="Icon"/> styled property.</summary>
    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<BreadcrumbBarItem, object?>(
        nameof(Icon));

    /// <summary>Identifies the <see cref="IconMargin"/> styled property. The default is no margin.</summary>
    public static readonly StyledProperty<Thickness> IconMarginProperty = AvaloniaProperty.Register<
        BreadcrumbBarItem,
        Thickness
    >(nameof(IconMargin), new(0));

    /// <summary>Identifies the <see cref="IsLast"/> styled property. The default value is <see langword="false"/>.</summary>
    public static readonly StyledProperty<bool> IsLastProperty = AvaloniaProperty.Register<BreadcrumbBarItem, bool>(
        nameof(IsLast),
        false);

    /// <summary>Identifies the <see cref="Self"/> styled property.</summary>
    public static readonly StyledProperty<BreadcrumbBarItem> SelfProperty = AvaloniaProperty.Register<
        BreadcrumbBarItem,
        BreadcrumbBarItem
    >(nameof(Self));

    /// <summary>Identifies the <see cref="NavigationType"/> styled property.</summary>
    public static readonly StyledProperty<Type> NavigationTypeProperty = AvaloniaProperty.Register<
        BreadcrumbBarItem,
        Type
    >(nameof(NavigationType));

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBarItem"/> class.</summary>
    public BreadcrumbBarItem() => Self = this;

    /// <summary>Gets or sets the view model type that this item stands for in the breadcrumb trail.</summary>
    public Type NavigationType
    {
        get => GetValue(NavigationTypeProperty);
        set => SetValue(NavigationTypeProperty, value);
    }

    /// <summary>Gets this item. Use it in a binding that needs to pass the item itself.</summary>
    public BreadcrumbBarItem Self
    {
        get => GetValue(SelfProperty);
        private set => SetValue(SelfProperty, value);
    }

    /// <summary>Gets or sets the icon shown with the item, or <see langword="null"/> for no icon.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the space around the icon, in device-independent pixels. The default is zero.</summary>
    public Thickness IconMargin
    {
        get => GetValue(IconMarginProperty);
        set => SetValue(IconMarginProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether this item is the last one in the trail. The default is <see langword="false"/>.</summary>
    public bool IsLast
    {
        get => GetValue(IsLastProperty);
        set => SetValue(IsLastProperty, value);
    }
}
