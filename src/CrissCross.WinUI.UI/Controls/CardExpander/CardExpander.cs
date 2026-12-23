// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Inherited from the Expander control which can hide the collapsible content.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconAndContent")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconOnly")]
[TemplateVisualState(GroupName = "IconStates", Name = "NoIcon")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Normal")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Disabled")]
public partial class CardExpander : Expander
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(CardExpander),
        new(null, static (d, _) => ((CardExpander)d).UpdateStates()));

    /// <summary>Property for <see cref="ContentPadding"/>.</summary>
    public static readonly DependencyProperty ContentPaddingProperty = DependencyProperty.Register(
        nameof(ContentPadding),
        typeof(Thickness),
        typeof(CardExpander),
        new(default(Thickness)));

    /// <summary>Initializes a new instance of the <see cref="CardExpander"/> class.</summary>
    public CardExpander()
    {
        DefaultStyleKey = typeof(CardExpander);
        IsEnabledChanged += static (sender, _) => ((CardExpander)sender).UpdateStates();
    }

    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets content padding Property.</summary>
    [Bindable(true)]
    [Category("Layout")]
    public Thickness ContentPadding
    {
        get => (Thickness)GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows the icon and whether the card is enabled.</summary>
    private void UpdateStates()
    {
        IconFontSize.Inherit(GetTemplateChild("ControlIcon") as ContentPresenter, Icon);
        IconStates.Update(this, Icon, Header);
        _ = VisualStateManager.GoToState(this, IsEnabled ? "Normal" : "Disabled", false);
    }
}
