// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays content between an optional header and footer.</summary>
[TemplateVisualState(GroupName = "HeaderStates", Name = "WithHeader")]
[TemplateVisualState(GroupName = "HeaderStates", Name = "WithoutHeader")]
[TemplateVisualState(GroupName = "FooterStates", Name = "WithFooter")]
[TemplateVisualState(GroupName = "FooterStates", Name = "WithoutFooter")]
public partial class Card : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Initializes a new instance of the <see cref="Card"/> class.</summary>
    public Card() => DefaultStyleKey = typeof(Card);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows the header and the footer when the card has them.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, HasHeader ? "WithHeader" : "WithoutHeader", false);
        _ = VisualStateManager.GoToState(this, HasFooter ? "WithFooter" : "WithoutFooter", false);
    }
}
