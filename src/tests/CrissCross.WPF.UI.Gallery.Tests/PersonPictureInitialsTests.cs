// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Verifies mixed scripts preserve the initials character-set precedence.</summary>
public sealed class PersonPictureInitialsTests
{
    /// <summary>Checks that WPF keeps empty words when selecting the first and last initials.</summary>
    /// <param name="displayName">The display name to project.</param>
    /// <param name="expected">The resulting initials.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("John Smith", "JS")]
    [Arguments(" John Smith", "S")]
    [Arguments("John Smith ", "J")]
    [Arguments("  John   Smith  ", "")]
    [Arguments("John Smith (OSG)", "J")]
    [Arguments("Iva\u0301n E\u0301lan", "IE\u0301")]
    [Arguments("Aا", "")]
    public async Task InitialsFromDisplayName_PreservesWpfWordSelection(string displayName, string expected) =>
        await Assert.That(displayName.InitialsFromDisplayName()).IsEqualTo(expected);

    /// <summary>Verifies glyph and symbolic characters prevent unsafe truncation even when followed by Latin characters.</summary>
    /// <param name="displayName">The display name to project.</param>
    /// <param name="expectedInitials">The safe initials or null for the generic picture glyph.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("John Smith", "JS")]
    [Arguments("中A", null)]
    [Arguments("اA", null)]
    [Arguments("Aا", null)]
    public async Task DisplayName_WithMixedScripts_PreservesCharacterPrecedence(string displayName, string? expectedInitials)
    {
        var initials = await WpfTestDispatcher.RunAsync(() =>
        {
            using var picture = new PersonPicture { DisplayName = displayName };
            return picture.TemplateSettings.ActualInitials;
        });

        await Assert.That(initials).IsEqualTo(expectedInitials);
    }
}
