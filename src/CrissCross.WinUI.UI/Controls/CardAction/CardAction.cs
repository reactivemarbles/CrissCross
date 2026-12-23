// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Inherited from the ButtonBase interactive card styled according to Fluent Design.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconAndContent")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconOnly")]
[TemplateVisualState(GroupName = "IconStates", Name = "NoIcon")]
[TemplateVisualState(GroupName = "ChevronStates", Name = "ChevronVisible")]
[TemplateVisualState(GroupName = "ChevronStates", Name = "ChevronCollapsed")]
public partial class CardAction : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>Property for <see cref="IsChevronVisible"/>.</summary>
    public static readonly DependencyProperty IsChevronVisibleProperty = DependencyProperty.Register(
        nameof(IsChevronVisible),
        typeof(bool),
        typeof(CardAction),
        new(true, static (d, _) => ((CardAction)d).UpdateStates()));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(CardAction),
        new(null, static (d, _) => ((CardAction)d).UpdateStates()));

    /// <summary>Initializes a new instance of the <see cref="CardAction"/> class.</summary>
    public CardAction() => DefaultStyleKey = typeof(CardAction);

    /// <summary>Gets or sets a value indicating whether gets or sets information whether to display the chevron icon on
    /// the right side of the card.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public bool IsChevronVisible
    {
        get => (bool)GetValue(IsChevronVisibleProperty);
        set => SetValue(IsChevronVisibleProperty, value);
    }

    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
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

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateStates();
    }

    /// <summary>Shows the icon and the chevron.</summary>
    private void UpdateStates()
    {
        IconFontSize.Inherit(GetTemplateChild("ControlIcon") as ContentPresenter, Icon);
        IconStates.Update(this, Icon, Content);
        _ = VisualStateManager.GoToState(this, IsChevronVisible ? "ChevronVisible" : "ChevronCollapsed", false);
    }
}
