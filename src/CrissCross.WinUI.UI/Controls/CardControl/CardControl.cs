// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.AutomationPeers;
#else
using CrissCross.WinUI.UI.AutomationPeers;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a clickable card with a header, content and an optional icon.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconAndContent")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconOnly")]
[TemplateVisualState(GroupName = "IconStates", Name = "NoIcon")]
[TemplateVisualState(GroupName = "ContentStates", Name = "WithContent")]
[TemplateVisualState(GroupName = "ContentStates", Name = "WithoutContent")]
public partial class CardControl : Microsoft.UI.Xaml.Controls.Button, IIconControl
{
    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(CardControl),
        new(null, static (d, _) => ((CardControl)d).UpdateStates()));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(CardControl),
        new(null, static (d, _) => ((CardControl)d).UpdateStates()));

    /// <summary>Initializes a new instance of the <see cref="CardControl"/> class.</summary>
    public CardControl() => DefaultStyleKey = typeof(CardControl);

    /// <summary>Gets or sets the header content for the card. The default is no header.</summary>
    [Bindable(true)]
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the icon shown on the card. The default is no icon.</summary>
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

    /// <summary>Creates the accessibility peer for this card.</summary>
    /// <returns>A peer that exposes the card to Windows UI Automation.</returns>
    protected override AutomationPeer OnCreateAutomationPeer() => new CardControlAutomationPeer(this);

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

    /// <summary>Shows the icon and leaves out the space of parts that are empty.</summary>
    private void UpdateStates()
    {
        IconFontSize.Inherit(GetTemplateChild("ControlIcon") as ContentPresenter, Icon);
        IconStates.Update(this, Icon, Header);
        _ = VisualStateManager.GoToState(this, Content is null or "" ? "WithoutContent" : "WithContent", false);
    }
}
