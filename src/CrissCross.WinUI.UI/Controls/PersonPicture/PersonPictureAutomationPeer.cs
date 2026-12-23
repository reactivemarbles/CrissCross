// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Exposes a person picture as text to assistive technology.</summary>
/// <param name="owner">The picture.</param>
/// <seealso cref="FrameworkElementAutomationPeer" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class PersonPictureAutomationPeer(PersonPicture owner) : FrameworkElementAutomationPeer(owner)
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Gets the control type for automation clients.</summary>
    /// <returns>The text control type.</returns>
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Text;

    /// <summary>Gets the class name for automation clients.</summary>
    /// <returns>The name of the picture class.</returns>
    protected override string GetClassNameCore() => nameof(PersonPicture);
}
