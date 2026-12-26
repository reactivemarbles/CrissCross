// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the notification and dismissal states of <see cref="InfoBar"/>.</summary>
public sealed class InfoBarTests
{
    /// <summary>The bar uses the expected template states for each severity, and the close command hides it.</summary>
    /// <param name="severity">The notification severity.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(InfoBarSeverity.Informational)]
    [Arguments(InfoBarSeverity.Success)]
    [Arguments(InfoBarSeverity.Warning)]
    [Arguments(InfoBarSeverity.Error)]
    public async Task Template_ReflectsTheSeverityAndDismissalState(InfoBarSeverity severity)
    {
        const int SeverityStateGroup = 2;
        var closed = false;
        await WinUiThread.Run(async () =>
        {
            var bar = new InfoBar { IsOpen = true, Title = "Transfer", Message = "The file was transferred." };
            await TestWindow.Show(bar, async () =>
            {
                var root = TestWindow.Find<NativeGrid>(bar, "InfoBarRoot")!;
                var close = TestWindow.Find<Button>(bar, "CloseButton")!;
                var groups = VisualStateManager.GetVisualStateGroups(root);
                bar.Severity = severity;
                await Assert.That(groups[SeverityStateGroup].CurrentState.Name).IsEqualTo(severity.ToString());
                await Assert.That(root.Visibility).IsEqualTo(Visibility.Visible);
                bar.IsClosable = false;
                await Assert.That(close.Visibility).IsEqualTo(Visibility.Collapsed);
                bar.IsClosable = true;
                await Assert.That(close.Visibility).IsEqualTo(Visibility.Visible);
                ((ICommand)bar.TemplateButtonCommand).Execute(null);
                closed = !bar.IsOpen && root.Visibility == Visibility.Collapsed;
            });
        });

        await Assert.That(closed).IsTrue();
    }
}
