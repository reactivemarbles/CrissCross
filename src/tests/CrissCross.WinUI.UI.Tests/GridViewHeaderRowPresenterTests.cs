// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks column header realization and horizontal layout.</summary>
public sealed class GridViewHeaderRowPresenterTests
{
    /// <summary>The failure message when the template does not create a required element.</summary>
    private const string MissingTemplateElement = "The expected template element is missing.";

    /// <summary>The FirstColumnWidth test value.</summary>
    private const double FirstColumnWidth = 120D;

    /// <summary>The EmptyChildCount test value.</summary>
    private const int EmptyChildCount = 2;

    /// <summary>The RemainingChildCount test value.</summary>
    private const int RemainingChildCount = 3;

    /// <summary>The InitialChildCount test value.</summary>
    private const int InitialChildCount = 4;

    /// <summary>The SecondColumnWidth test value.</summary>
    private const double SecondColumnWidth = 160D;

    /// <summary>The HeaderHeight test value.</summary>
    private const double HeaderHeight = 40D;

    /// <summary>The HorizontalOffset test value.</summary>
    private const double HorizontalOffset = 30D;

    /// <summary>Headers follow columns and changes to their common settings.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HeadersFollowColumnsAndCommonSettings()
    {
        var emptyChildCount = 0;
        await WinUiThread.Run(async () =>
        {
            var view = new GridView { ColumnHeaderToolTip = "Column help" };
            view.Columns.Add(new GridViewColumn { Header = "First", Width = FirstColumnWidth });
            view.Columns.Add(new GridViewColumn { Header = "Second", Width = SecondColumnWidth });
            var presenter = new GridViewHeaderRowPresenter { View = view, Height = HeaderHeight };
            await TestWindow.Show(presenter, async () =>
            {
                await Assert.That(presenter.Children.Count).IsEqualTo(InitialChildCount);
                var first = await Assert.That(presenter.Children[0]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(first.Content).IsEqualTo("First");
                await Assert.That(ToolTipService.GetToolTip(first)).IsEqualTo("Column help");
                await Assert.That(first.ActualWidth).IsEqualTo(FirstColumnWidth);
                presenter.HorizontalOffset = HorizontalOffset;
                presenter.UpdateLayout();
                await Assert.That(first.TransformToVisual(presenter).TransformPoint(default).X).IsEqualTo(-HorizontalOffset);
                var clip = await Assert.That(presenter.Clip).IsTypeOf<RectangleGeometry>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(clip.Rect.Width).IsEqualTo(presenter.ActualWidth);
                view.AllowsColumnReorder = false;
                first = await Assert.That(presenter.Children[0]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException("The header is missing.");
                await Assert.That(first.ManipulationMode).IsEqualTo(ManipulationModes.System);
                view.Columns.RemoveAt(0);
                await Assert.That(presenter.Children.Count).IsEqualTo(RemainingChildCount);
                var remaining = await Assert.That(presenter.Children[0]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(remaining.Content).IsEqualTo("Second");
                presenter.View = null;
                emptyChildCount = presenter.Children.Count;
            });
        });
        await Assert.That(emptyChildCount).IsEqualTo(EmptyChildCount);
    }
}
