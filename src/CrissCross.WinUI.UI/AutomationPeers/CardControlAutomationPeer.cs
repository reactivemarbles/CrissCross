// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.AutomationPeers;
#else
namespace CrissCross.WinUI.UI.AutomationPeers;
#endif

/// <summary>Exposes a card as a pane that can be invoked to assistive technology.</summary>
/// <param name="owner">The card whose header can supply its accessible label or name.</param>
internal sealed partial class CardControlAutomationPeer(CardControl owner) : ButtonAutomationPeer(owner)
{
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
