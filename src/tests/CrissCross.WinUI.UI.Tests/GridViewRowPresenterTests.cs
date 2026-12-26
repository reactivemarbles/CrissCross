// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the cells of <see cref="GridViewRowPresenter"/>.</summary>
public sealed class GridViewRowPresenterTests
{
    /// <summary>The text of the only row.</summary>
    private const string RowText = "Pump";

    /// <summary>A column with a binding shows the value of the row.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task DisplayMemberBinding_ShowsTheValue()
    {
        var isShown = false;
        await WinUiThread.Run(async () =>
        {
            var view = new GridView();
            view.Columns.Add(new() { Header = "Name", DisplayMemberBinding = new() });
            var list = new ListView { View = view, ItemsSource = new[] { RowText } };
            await TestWindow.Show(list, async () => isShown = await TestWindow.WaitUntil(() => ContainsText(list)));
        });

        await Assert.That(isShown).IsTrue();
    }

    /// <summary>Checks whether an element shows the text of the row.</summary>
    /// <param name="element">The element.</param>
    /// <returns>True if the text is shown.</returns>
    private static bool ContainsText(DependencyObject element)
    {
        if (element is Microsoft.UI.Xaml.Controls.TextBlock { Text: RowText })
        {
            return true;
        }

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
        {
            if (ContainsText(VisualTreeHelper.GetChild(element, i)))
            {
                return true;
            }
        }

        return false;
    }
}
