// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Window = Microsoft.UI.Xaml.Window;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the window materials of <see cref="WindowBackdrop"/>.</summary>
public sealed class WindowBackdropTests
{
    /// <summary>Each material has the value that the Desktop Window Manager documents for it.</summary>
    /// <param name="backdropType">The material.</param>
    /// <param name="expected">The documented value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(WindowBackdropType.Auto, 0)]
    [Arguments(WindowBackdropType.None, 1)]
    [Arguments(WindowBackdropType.Mica, 2)]
    [Arguments(WindowBackdropType.Acrylic, 3)]
    [Arguments(WindowBackdropType.Tabbed, 4)]
    public async Task GetNativeValue_IsTheDocumentedValue(WindowBackdropType backdropType, int expected) =>
        await Assert.That(WindowBackdrop.GetNativeValue(backdropType)).IsEqualTo(expected);

    /// <summary>Every version of Windows can show a window without a material.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task IsSupported_WithoutAMaterial_IsTrue() =>
        await Assert.That(WindowBackdrop.IsSupported(WindowBackdropType.None)).IsTrue();

    /// <summary>A missing window is ignored.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Changes_WithoutAWindow_AreRefused()
    {
        const Window? window = null;

        await Assert.That(WindowBackdrop.ApplyBackdrop(window, WindowBackdropType.None)).IsFalse();
        await Assert.That(WindowBackdrop.ApplyBackdrop(0, WindowBackdropType.Mica)).IsFalse();
        await Assert.That(WindowBackdrop.RemoveBackdrop(window)).IsFalse();
        await Assert.That(WindowBackdrop.RemoveBackdrop(0)).IsFalse();
        await Assert.That(WindowBackdrop.RemoveBackground(window)).IsFalse();
        await Assert.That(WindowBackdrop.RemoveTitlebarBackground(window)).IsFalse();
        await Assert.That(WindowBackdrop.ApplyCornerPreference(window, WindowCornerPreference.Round)).IsFalse();
    }
}
