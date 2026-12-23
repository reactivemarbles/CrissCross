// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks clicking a breadcrumb reports it and runs the command once.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class BreadcrumbBarTests
{
    /// <summary>Checks a left click reports the item and its position, and other buttons do nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_ReportsTheItem()
    {
        var home = new BreadcrumbBarItem { Content = "Home" };
        var settings = new BreadcrumbBarItem { Content = "Settings" };
        var command = new RecordingCommand(acceptsItems: true);
        var bar = new BreadcrumbBar { Command = command };
        _ = bar.Items.Add(home);
        _ = bar.Items.Add(settings);
        List<(object Item, int Index)> clicks = [];
        EventHandler<BreadcrumbBarItemClickedEventArgs> record = (_, e) => clicks.Add((e.Item, e.Index));
        bar.ItemClicked += record;
        using var host = new ControlHost(bar);

        host.Click(settings, MouseButton.Right);
        host.Click(settings);
        bar.ItemClicked -= record;
        host.Click(home);

        await Assert.That(clicks.SequenceEqual([(settings, 1)])).IsTrue();
        await Assert.That(command.Parameters.SequenceEqual([settings, home])).IsTrue();
    }

    /// <summary>Checks a command that does not accept the item runs without one, and a refusing or missing command is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_RunsTheCommandWithoutTheItemWhenRefused()
    {
        var item = new BreadcrumbBarItem { Content = "Home" };
        var withoutItem = new RecordingCommand(acceptsItems: false);
        var refusing = new RecordingCommand(acceptsItems: null);
        var bar = new BreadcrumbBar();
        _ = bar.Items.Add(item);
        using var host = new ControlHost(bar);

        host.Click(item);
        bar.Command = withoutItem;
        host.Click(item);
        bar.Command = refusing;
        host.Click(item);

        await Assert.That(withoutItem.Parameters.SequenceEqual([null])).IsTrue();
        await Assert.That(refusing.Parameters).IsEmpty();
    }

    /// <summary>Checks navigation needs a host name first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_NeedsAHostName()
    {
        var bar = new BreadcrumbBar();
        await Assert.That(() => bar.NavigateBack()).Throws<InvalidOperationException>();

        bar.SetupNavigation("breadcrumb-host");
        await Assert.That(bar.NavigateBack()).IsNull();
    }

    /// <summary>Records what it is run with.</summary>
    /// <param name="acceptsItems">Whether it accepts items, only null, or nothing at all.</param>
    private sealed class RecordingCommand(bool? acceptsItems) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <summary>Gets the parameters it was run with.</summary>
        internal List<object?> Parameters { get; } = [];

        /// <inheritdoc/>
        public bool CanExecute(object? parameter) => acceptsItems is { } accepts && accepts == parameter is not null;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => Parameters.Add(parameter);
    }
}
