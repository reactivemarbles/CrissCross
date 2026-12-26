// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Colors = Microsoft.UI.Colors;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that designer brushes never replace runtime appearance.</summary>
public sealed class DesignTests
{
    /// <summary>Attached designer colors are stored independently from the runtime brushes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AttachedBrushes_PreserveRuntimeAppearance()
    {
        var result = await WinUiThread.Run(static () =>
        {
            var runtimeBrush = new SolidColorBrush(Colors.Blue);
            var designBrush = new SolidColorBrush(Colors.Red);
            var control = new Button { Background = runtimeBrush, Foreground = runtimeBrush };
            var defaultsAreNull = Design.GetBackground(control) is null && Design.GetForeground(control) is null;
            Design.SetBackground(control, designBrush);
            Design.SetForeground(control, designBrush);
            var attachedAreStored = ReferenceEquals(Design.GetBackground(control), designBrush) && ReferenceEquals(Design.GetForeground(control), designBrush);
            var runtimeIsUnchanged = ReferenceEquals(control.Background, runtimeBrush) && ReferenceEquals(control.Foreground, runtimeBrush);
            Design.SetBackground(control, null);
            Design.SetForeground(control, null);
            return (
                DefaultsAreNull: defaultsAreNull,
                AttachedAreStored: attachedAreStored,
                RuntimeIsUnchanged: runtimeIsUnchanged,
                Cleared: Design.GetBackground(control) is null && Design.GetForeground(control) is null);
        });

        await Assert.That(result.DefaultsAreNull).IsTrue();
        await Assert.That(result.AttachedAreStored).IsTrue();
        await Assert.That(result.RuntimeIsUnchanged).IsTrue();
        await Assert.That(result.Cleared).IsTrue();
    }

    /// <summary>Missing designer targets are harmless for both attached brush APIs.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MissingTarget_HasNoAttachedBrush()
    {
        var result = await WinUiThread.Run(static () =>
        {
            Design.SetBackground(null!, null);
            Design.SetForeground(null!, null);
            return (Background: Design.GetBackground(null!), Foreground: Design.GetForeground(null!));
        });

        await Assert.That(result.Background).IsNull();
        await Assert.That(result.Foreground).IsNull();
    }
}
