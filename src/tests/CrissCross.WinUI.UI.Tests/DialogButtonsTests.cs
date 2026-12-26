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

/// <summary>Checks the row of <see cref="DialogButtons"/>.</summary>
public sealed class DialogButtonsTests
{
    /// <summary>There is a space only between two visible buttons. The close button is always visible.</summary>
    /// <param name="hasPrimary">Whether the primary button is shown.</param>
    /// <param name="hasSecondary">Whether the secondary button is shown.</param>
    /// <param name="hasFirst">Whether a space follows the primary button.</param>
    /// <param name="hasSecond">Whether a space precedes the close button.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, true, true, true)]
    [Arguments(true, false, false, true)]
    [Arguments(false, true, false, true)]
    [Arguments(false, false, false, false)]
    public async Task GetSpacing_SeparatesTheVisibleButtons(bool hasPrimary, bool hasSecondary, bool hasFirst, bool hasSecond)
    {
        var (first, second) = DialogButtons.GetSpacing(hasPrimary, hasSecondary);

        await Assert.That(first > 0D).IsEqualTo(hasFirst);
        await Assert.That(second > 0D).IsEqualTo(hasSecond);
    }

    /// <summary>A button needs a label and must be turned on.</summary>
    /// <param name="isEnabled">Whether the button is on.</param>
    /// <param name="text">The label.</param>
    /// <param name="expected">Whether the button is shown.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, "Save", true)]
    [Arguments(true, "", false)]
    [Arguments(true, null, false)]
    [Arguments(false, "Save", false)]
    public async Task IsShown_NeedsALabel(bool isEnabled, string? text, bool expected) =>
        await Assert.That(DialogButtons.IsShown(isEnabled, text)).IsEqualTo(expected);
}
