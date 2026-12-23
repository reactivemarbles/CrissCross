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

/// <summary>Checks the brush names of <see cref="TextColorExtensions"/>.</summary>
public sealed class TextColorExtensionsTests
{
    /// <summary>Each role has the text brush of the same name.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ToResourceValue_ContainsTheNameOfTheRole() =>
        await Assert.That(Array.TrueForAll(
            Enum.GetValues<TextColor>(),
            static color => color.ToResourceValue() == $"TextFillColor{color}Brush")).IsTrue();

    /// <summary>An unknown role has no brush.</summary>
    /// <param name="color">The role.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments((TextColor)99)]
    public async Task ToResourceValue_OfAnUnknownRole_Throws(TextColor color) =>
        await Assert.That(() => color.ToResourceValue()).Throws<ArgumentOutOfRangeException>();
}
