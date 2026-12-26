// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the visual states that <see cref="NavigationViewItemStates"/> selects.</summary>
public sealed class NavigationViewItemStatesTests
{
    /// <summary>A disabled item ignores input, and a press wins over the pointer.</summary>
    /// <param name="isEnabled">Whether the item accepts input.</param>
    /// <param name="isActive">Whether the item is the current destination.</param>
    /// <param name="isPointerOver">Whether the pointer is over the item.</param>
    /// <param name="isPressed">Whether the item is pressed.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, false, false, "Normal")]
    [Arguments(true, false, true, false, "PointerOver")]
    [Arguments(true, false, true, true, "Pressed")]
    [Arguments(true, false, false, true, "Pressed")]
    [Arguments(true, true, false, false, "Active")]
    [Arguments(true, true, true, false, "ActivePointerOver")]
    [Arguments(true, true, true, true, "ActivePressed")]
    [Arguments(true, true, false, true, "ActivePressed")]
    [Arguments(false, false, false, false, "Disabled")]
    [Arguments(false, true, true, true, "Disabled")]
    public async Task GetCommonState_FollowsTheInput(bool isEnabled, bool isActive, bool isPointerOver, bool isPressed, string expected) =>
        await Assert.That(NavigationViewItemStates.GetCommonState(isEnabled, isActive, isPointerOver, isPressed)).IsEqualTo(expected);

    /// <summary>A badge is beside the label only when the pane shows labels.</summary>
    /// <param name="hasInfoBadge">Whether the item has a badge.</param>
    /// <param name="isPaneOpen">Whether the pane shows the labels.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, false, "NoInfoBadge")]
    [Arguments(false, true, "NoInfoBadge")]
    [Arguments(true, true, "InfoBadgeInline")]
    [Arguments(true, false, "InfoBadgeOverIcon")]
    public async Task GetInfoBadgeState_FollowsThePane(bool hasInfoBadge, bool isPaneOpen, string expected) =>
        await Assert.That(NavigationViewItemStates.GetInfoBadgeState(hasInfoBadge, isPaneOpen)).IsEqualTo(expected);

    /// <summary>Text stays as it is, and other content becomes trimmed lower-case text.</summary>
    /// <param name="content">The item content.</param>
    /// <param name="expected">The expected tag.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(" Home ", " Home ")]
    [Arguments(true, "true")]
    [Arguments(DayOfWeek.Monday, "monday")]
    [Arguments(null, "")]
    public async Task GetDefaultTag_ComesFromTheContent(object? content, string expected) =>
        await Assert.That(NavigationViewItemStates.GetDefaultTag(content)).IsEqualTo(expected);
}
