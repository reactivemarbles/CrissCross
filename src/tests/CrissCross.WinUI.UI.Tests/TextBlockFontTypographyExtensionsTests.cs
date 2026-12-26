// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the style names of <see cref="TextBlockFontTypographyExtensions"/>.</summary>
public sealed class TextBlockFontTypographyExtensionsTests
{
    /// <summary>Each preset has the style of the same name.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ToResourceValue_ContainsTheNameOfThePreset() =>
        await Assert.That(Array.TrueForAll(
            Enum.GetValues<FontTypography>(),
            static typography => typography.ToResourceValue() == $"{typography}TextBlockStyle")).IsTrue();

    /// <summary>An unknown preset has no style.</summary>
    /// <param name="typography">The preset.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments((FontTypography)99)]
    public async Task ToResourceValue_OfAnUnknownPreset_Throws(FontTypography typography) =>
        await Assert.That(() => typography.ToResourceValue()).Throws<ArgumentOutOfRangeException>();
}
