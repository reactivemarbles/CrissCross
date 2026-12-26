// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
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
    /// <summary>The configured identifier used in these control tests.</summary>
    private const string FirstHeader = "First";

    /// <summary>The configured identifier used in these control tests.</summary>
    private const string SecondHeader = "Second";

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

    /// <summary>Column templates override the shared template and follow column changes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ColumnTemplatesAndWidthsFollowChanges()
    {
        var finalWidth = 0D;
        await WinUiThread.Run(async () =>
        {
            var sharedTemplate = (DataTemplate)XamlReader.Load(
                "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'><TextBlock Text='Shared'/></DataTemplate>");
            var columnTemplate = (DataTemplate)XamlReader.Load(
                "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'><TextBlock Text='Column'/></DataTemplate>");
            var indicatorTemplate = (ControlTemplate)XamlReader.Load(
                "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='ContentControl'><Grid/></ControlTemplate>");
            var view = new GridView { ColumnHeaderTemplate = sharedTemplate };
            var firstColumn = new GridViewColumn { Header = FirstHeader, Width = FirstColumnWidth, HeaderTemplate = columnTemplate };
            var secondColumn = new GridViewColumn { Header = SecondHeader, Width = SecondColumnWidth };
            view.Columns.Add(firstColumn);
            view.Columns.Add(secondColumn);
            var presenter = new GridViewHeaderRowPresenter { View = view, Height = HeaderHeight, IndicatorTemplate = indicatorTemplate };
            await TestWindow.Show(presenter, async () =>
            {
                var first = await Assert.That(presenter.Children[0]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                var second = await Assert.That(presenter.Children[1]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                var indicator = await Assert.That(presenter.Children[RemainingChildCount]).IsTypeOf<ContentControl>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(first.ContentTemplate).IsSameReferenceAs(columnTemplate);
                await Assert.That(second.ContentTemplate).IsSameReferenceAs(sharedTemplate);
                await Assert.That(presenter.IndicatorTemplate).IsSameReferenceAs(indicatorTemplate);
                await Assert.That(indicator.Template).IsSameReferenceAs(indicatorTemplate);

                firstColumn.HeaderTemplate = null;
                firstColumn.Width = SecondColumnWidth;
                view.Columns.Move(0, 1);
                presenter.UpdateLayout();
                first = await Assert.That(presenter.Children[1]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(first.Content).IsEqualTo(FirstHeader);
                await Assert.That(first.ContentTemplate).IsSameReferenceAs(sharedTemplate);
                finalWidth = first.ActualWidth;
            });
        });

        await Assert.That(finalWidth).IsEqualTo(SecondColumnWidth);
    }

    /// <summary>Explicit header controls retain their content when common settings rebuild the cells.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ExplicitHeadersSurviveSettingsChangesAndViewReplacement()
    {
        var retainedContent = false;
        await WinUiThread.Run(async () =>
        {
            var content = new Microsoft.UI.Xaml.Controls.TextBlock { Text = "Explicit header" };
            var header = new GridViewColumnHeader { Content = content };
            var style = new Style { TargetType = typeof(GridViewColumnHeader) };
            var flyout = new MenuFlyout();
            var view = new GridView { ColumnHeaderContainerStyle = style, ColumnHeaderContextMenu = flyout, ColumnHeaderToolTip = "Shared help" };
            view.Columns.Add(new GridViewColumn { Header = header, Width = FirstColumnWidth });
            view.Columns.Add(new GridViewColumn { Header = "Generated", Width = SecondColumnWidth, HeaderContainerStyle = style });
            var presenter = new GridViewHeaderRowPresenter { View = view, Height = HeaderHeight };
            await TestWindow.Show(presenter, async () =>
            {
                await Assert.That(presenter.Children[0]).IsSameReferenceAs(header);
                await Assert.That(header.ContextFlyout).IsSameReferenceAs(flyout);
                await Assert.That(header.ManipulationMode).IsEqualTo(ManipulationModes.TranslateX);
                var generated = await Assert.That(presenter.Children[1]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(generated.Style).IsSameReferenceAs(style);
                var padding = await Assert.That(presenter.Children[2]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(padding.Style).IsSameReferenceAs(style);
                view.ColumnHeaderContainerStyle = null;
                view.ColumnHeaderToolTip = "Updated help";
                presenter.UpdateLayout();
                await Assert.That(ToolTipService.GetToolTip(header)).IsEqualTo("Updated help");
                await Assert.That(header.Content).IsSameReferenceAs(content);
                presenter.View = new();
                presenter.UpdateLayout();
                await Assert.That(presenter.Children.Count).IsEqualTo(EmptyChildCount);
                await Assert.That(generated.Content).IsNull();
                await Assert.That(header.Column).IsNull();
                retainedContent = ReferenceEquals(header.Content, content);
            });
        });
        await Assert.That(retainedContent).IsTrue();
    }

    /// <summary>Headers follow columns and changes to their common settings.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HeadersFollowColumnsAndCommonSettings()
    {
        var emptyChildCount = 0;
        await WinUiThread.Run(async () =>
        {
            var view = new GridView { ColumnHeaderToolTip = "Column help" };
            view.Columns.Add(new GridViewColumn { Header = FirstHeader, Width = FirstColumnWidth });
            view.Columns.Add(new GridViewColumn { Header = SecondHeader, Width = SecondColumnWidth });
            var presenter = new GridViewHeaderRowPresenter { View = view, Height = HeaderHeight };
            await TestWindow.Show(presenter, async () =>
            {
                await Assert.That(presenter.Children.Count).IsEqualTo(InitialChildCount);
                var first = await Assert.That(presenter.Children[0]).IsTypeOf<GridViewColumnHeader>() ?? throw new InvalidOperationException(MissingTemplateElement);
                await Assert.That(first.Content).IsEqualTo(FirstHeader);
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
                await Assert.That(remaining.Content).IsEqualTo(SecondHeader);
                presenter.View = null;
                emptyChildCount = presenter.Children.Count;
            });
        });
        await Assert.That(emptyChildCount).IsEqualTo(EmptyChildCount);
    }
}
