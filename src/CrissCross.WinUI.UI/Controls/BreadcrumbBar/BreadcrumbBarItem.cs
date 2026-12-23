// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents an item in a <see cref="BreadcrumbBar"/> control.</summary>
[DebuggerDisplay("BreadcrumbBarItem: {Content}")]
[TemplatePart(Name = ButtonPartName, Type = typeof(Microsoft.UI.Xaml.Controls.Button))]
[TemplateVisualState(GroupName = "PositionStates", Name = InnerState)]
[TemplateVisualState(GroupName = "PositionStates", Name = LastState)]
public partial class BreadcrumbBarItem : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(BreadcrumbBarItem),
        new(null, static (d, e) => _ = IconValue.TryUnwrap(d, IconProperty!, e.NewValue)));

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
        new(false, static (d, _) => ((BreadcrumbBarItem)d).UpdatePositionState()));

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

    /// <summary>The size of the default icon.</summary>
    private const double DefaultIconSize = 18D;

    /// <summary>The name of the button that shows the content.</summary>
    private const string ButtonPartName = "PART_Button";

    /// <summary>The state of an item with other items after it.</summary>
    private const string InnerState = "Inner";

    /// <summary>The state of the last item.</summary>
    private const string LastState = "Last";

    /// <summary>The button of the applied template.</summary>
    private Microsoft.UI.Xaml.Controls.Button? _button;

    /// <summary>The bar that shows this item, or null before the bar adds it.</summary>
    private BreadcrumbBar? _owner;

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBarItem"/> class.</summary>
    public BreadcrumbBarItem()
    {
        DefaultStyleKey = typeof(BreadcrumbBarItem);
        Self = this;
    }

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

    /// <summary>Gets or sets the icon beside the item content. The default is an arrow that points to the next item.</summary>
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

    /// <summary>Gives the item the command and content template of the bar that shows it.</summary>
    /// <param name="owner">The bar, or null when it removes the item.</param>
    internal void SetOwner(BreadcrumbBar? owner)
    {
        _owner = owner;
        ConnectButton();
    }

    /// <summary>Connects the button of a new template to the bar.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (Icon is null && ReadLocalValue(IconProperty) == DependencyProperty.UnsetValue)
        {
            Icon = new SymbolIcon(SymbolRegular.ChevronRight24, DefaultIconSize, false) { FontWeight = Microsoft.UI.Text.FontWeights.SemiBold };
        }

        _button = GetTemplateChild(ButtonPartName) as Microsoft.UI.Xaml.Controls.Button;
        ConnectButton();
        UpdatePositionState();
    }

    /// <summary>Copies the settings of the bar to the button.</summary>
    private void ConnectButton()
    {
        if (_button is not { } button)
        {
            return;
        }

        button.Command = (System.Windows.Input.ICommand?)_owner?.TemplateButtonCommand;
        button.ContentTemplate = _owner?.ItemTemplate;
        button.ContentTemplateSelector = _owner?.ItemTemplateSelector;
    }

    /// <summary>Shows the item as the current one if it is last.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdatePositionState() => _ = VisualStateManager.GoToState(this, IsLast ? LastState : InnerState, false);
}
