// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Button = Microsoft.UI.Xaml.Controls.Button;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the template of <see cref="BreadcrumbBar"/>.</summary>
public sealed class BreadcrumbBarTests
{
    /// <summary>The configured identifier used in these control tests.</summary>
    private const string BreadcrumbHostName = "breadcrumb-test-host";

    /// <summary>The FirstItem test value.</summary>
    private const string FirstItem = "First";

    /// <summary>The SecondItem test value.</summary>
    private const string SecondItem = "Second";

    /// <summary>The ButtonPart test value.</summary>
    private const string ButtonPart = "PART_Button";

    /// <summary>The number of clicks raised by the direct-parameter test.</summary>
    private const int DirectParameterClickCount = 2;

    /// <summary>Navigation requires a host, and an empty configured path has no previous destination.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigation_RequiresHostAndEmptyPathCannotGoBack()
    {
        var emptyBack = false;
        await WinUiThread.Run(async () =>
        {
            var bar = new BreadcrumbBar();
            await Assert.That(() => bar.NavigateTo(typeof(string), null, null, null)).Throws<InvalidOperationException>();
            await Assert.That(() => bar.NavigateBack(null)).Throws<InvalidOperationException>();
            bar.SetupNavigation(BreadcrumbHostName);
            await Assert.That(() => bar.NavigateTo(null!, null, null, null)).Throws<ArgumentNullException>();
            emptyBack = bar.NavigateBack(null) is null;
        });

        await Assert.That(emptyBack).IsTrue();
    }

    /// <summary>Configuring navigation leaves non-navigation items and items without a destination unchanged when clicked.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NavigationClick_WithoutDestination_LeavesItemsUnchanged()
    {
        var remaining = 0;
        await WinUiThread.Run(() =>
        {
            var bar = new BreadcrumbBar();
            var item = new BreadcrumbBarItem { Content = FirstItem };
            bar.Items.Add(item);
            bar.Items.Add(SecondItem);
            bar.SetupNavigation(BreadcrumbHostName);
            bar.SetupNavigation(BreadcrumbHostName);
            var command = (ICommand)bar.TemplateButtonCommand;
            command.Execute(item);
            command.Execute(SecondItem);
            remaining = bar.Items.Count;
            return Task.CompletedTask;
        });

        await Assert.That(remaining).IsEqualTo(DirectParameterClickCount);
    }

    /// <summary>An arrow separates the items.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Separator_ShowsTheIcon()
    {
        object? parent = null;
        await WinUiThread.Run(async () =>
        {
            var bar = new BreadcrumbBar();
            bar.Items.Add(FirstItem);
            bar.Items.Add(SecondItem);
            await TestWindow.Show(bar, () =>
            {
                var item = (BreadcrumbBarItem)bar.ContainerFromIndex(0);
                parent = item.Icon is { } icon ? Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(icon) : null;
            });
        });

        await Assert.That(parent).IsNotNull();
    }

    /// <summary>The last container changes when the path is extended and shortened.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ItemsChanged_MovesTheLastMarkerAndButtonState()
    {
        var initial = false;
        var extended = false;
        var shortened = false;
        await WinUiThread.Run(async () =>
        {
            var bar = new BreadcrumbBar();
            bar.Items.Add(FirstItem);
            await TestWindow.Show(bar, async () =>
            {
                var first = (BreadcrumbBarItem)bar.ContainerFromIndex(0);
                var firstButton = TestWindow.Find<Button>(first, ButtonPart)!;
                initial = first.IsLast && !firstButton.IsEnabled;

                bar.Items.Add(SecondItem);
                bar.UpdateLayout();
                extended = await TestWindow.WaitUntil(() =>
                    bar.ContainerFromIndex(1) is BreadcrumbBarItem second
                    && !first.IsLast && firstButton.IsEnabled && second.IsLast
                    && TestWindow.Find<Button>(second, ButtonPart) is { IsEnabled: false });

                bar.Items.RemoveAt(1);
                bar.UpdateLayout();
                shortened = await TestWindow.WaitUntil(() => first.IsLast && !firstButton.IsEnabled);
            });
        });

        await Assert.That(initial).IsTrue();
        await Assert.That(extended).IsTrue();
        await Assert.That(shortened).IsTrue();
    }

    /// <summary>The template command raises the click before executing an accepted command parameter.</summary>
    /// <param name="accept">Which parameter the command accepts.</param>
    /// <param name="expected">The expected event and command calls.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("item", "event:0|command:First")]
    [Arguments("null", "event:0|command:<null>")]
    [Arguments("none", "event:0")]
    public async Task TemplateButtonCommand_RaisesClickAndRunsAcceptedCommand(string accept, string expected)
    {
        var calls = new List<string>();
        var connected = false;
        await WinUiThread.Run(async () =>
        {
            var bar = new BreadcrumbBar { Command = new RecordingCommand(accept, calls) };
            bar.Items.Add(FirstItem);
            bar.Items.Add(SecondItem);
            bar.ItemClicked += (_, args) => calls.Add($"event:{args.Index}");
            await TestWindow.Show(bar, () =>
            {
                var container = (BreadcrumbBarItem)bar.ContainerFromIndex(0);
                var button = TestWindow.Find<Button>(container, ButtonPart)!;
                connected = ReferenceEquals(button.Command, bar.TemplateButtonCommand)
                    && ReferenceEquals(button.CommandParameter, container);
                button.Command!.Execute(button.CommandParameter);
            });
        });

        await Assert.That(connected).IsTrue();
        await Assert.That(string.Join('|', calls)).IsEqualTo(expected);
    }

    /// <summary>Direct item parameters raise the click with their index, including -1 for an item outside the bar.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TemplateButtonCommand_WithDataItem_ReportsItemAndIndex()
    {
        var calls = new List<(object Item, int Index)>();
        await WinUiThread.Run(() =>
        {
            var bar = new BreadcrumbBar();
            bar.Items.Add(FirstItem);
            bar.ItemClicked += (_, args) => calls.Add((args.Item, args.Index));

            var command = (ICommand)bar.TemplateButtonCommand;
            command.Execute(FirstItem);
            command.Execute(SecondItem);
            return Task.CompletedTask;
        });

        await Assert.That(calls.Count).IsEqualTo(DirectParameterClickCount);
        await Assert.That(calls[0].Item).IsEqualTo(FirstItem);
        await Assert.That(calls[0].Index).IsEqualTo(0);
        await Assert.That(calls[1].Item).IsEqualTo(SecondItem);
        await Assert.That(calls[1].Index).IsEqualTo(-1);
    }

    /// <summary>An explicitly null icon stays empty when the item template is applied.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Item_WithExplicitNullIcon_DoesNotCreateDefaultIcon()
    {
        var iconIsNull = false;
        await WinUiThread.Run(async () =>
        {
            var item = new BreadcrumbBarItem { Icon = null };
            await TestWindow.Show(item, () => iconIsNull = item.Icon is null);
        });

        await Assert.That(iconIsNull).IsTrue();
    }

    /// <summary>Removing an item disconnects its template button from the bar's command.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RemovedItem_DisconnectsTemplateButtonCommand()
    {
        var connected = false;
        var disconnected = false;
        await WinUiThread.Run(async () =>
        {
            var bar = new BreadcrumbBar();
            bar.Items.Add(FirstItem);
            bar.Items.Add(SecondItem);
            await TestWindow.Show(bar, async () =>
            {
                var item = (BreadcrumbBarItem)bar.ContainerFromIndex(0);
                var button = TestWindow.Find<Button>(item, ButtonPart)!;
                connected = ReferenceEquals(button.Command, bar.TemplateButtonCommand);

                bar.Items.RemoveAt(0);
                bar.UpdateLayout();
                disconnected = await TestWindow.WaitUntil(() => button.Command is null);
            });
        });

        await Assert.That(connected).IsTrue();
        await Assert.That(disconnected).IsTrue();
    }

    /// <summary>A command that records its accepted parameter.</summary>
    /// <param name="accept">The accepted parameter kind.</param>
    /// <param name="calls">The recorded calls.</param>
    private sealed class RecordingCommand(string accept, List<string> calls) : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        public bool CanExecute(object? parameter) =>
            (accept == "item" && parameter is not null) || (accept == "null" && parameter is null);

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => calls.Add($"command:{parameter ?? "<null>"}");
    }
}
