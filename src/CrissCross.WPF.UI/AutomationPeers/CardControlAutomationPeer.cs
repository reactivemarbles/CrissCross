// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Automation;
using System.Windows.Automation.Peers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.AutomationPeers;
#else
namespace CrissCross.WPF.UI.AutomationPeers;
#endif

/// <summary>Exposes a card as a pane to assistive technology.</summary>
/// <param name="owner">The card whose header can supply its accessible label or name.</param>
internal sealed class CardControlAutomationPeer(CardControl owner) : FrameworkElementAutomationPeer(owner)
{
    /// <summary>Returns the card peer for the item container pattern.</summary>
    /// <param name="patternInterface">The requested UI Automation pattern.</param>
    /// <returns>This peer for <see cref="PatternInterface.ItemContainer"/>. Other requests use the base peer's result.</returns>
    public override object GetPattern(PatternInterface patternInterface) => patternInterface == PatternInterface.ItemContainer ? this : base.GetPattern(patternInterface);

    /// <summary>Returns the class name exposed to automation clients.</summary>
    /// <returns>The name <c>CardControl</c>.</returns>
    protected override string GetClassNameCore() => "CardControl";

    /// <summary>Classifies the card for automation clients.</summary>
    /// <returns>The pane control type.</returns>
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Pane;

    /// <summary>Uses a header element as the card's accessible label when available.</summary>
    /// <returns>The header's automation peer, or the base peer's label when the header is not a UI element.</returns>
    protected override AutomationPeer GetLabeledByCore() => owner.Header is UIElement element ? CreatePeerForElement(element) : base.GetLabeledByCore();

    /// <summary>Uses the base name, the card's automation name, or the header's automation name or text, in that order.</summary>
    /// <returns>The first non-empty accessible name, or an empty string if none is set.</returns>
    protected override string GetNameCore()
    {
        var result = base.GetNameCore() ?? string.Empty;

        if (result.Length == 0)
        {
            result = AutomationProperties.GetName(owner);
        }

        if (result.Length == 0 && owner.Header is DependencyObject d)
        {
            result = AutomationProperties.GetName(d);
        }

        if (result.Length == 0 && owner.Header is string s)
        {
            result = s;
        }

        return result;
    }
}
