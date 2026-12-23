// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using AvaloniaNavigationUserControl = CrissCross.Reactive.Avalonia.NavigationUserControl;
#else
using AvaloniaNavigationUserControl = CrissCross.Avalonia.NavigationUserControl;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Regression tests for Avalonia navigation host setup.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public class AvaloniaNavigationUserControlRegressionTests
{
    /// <summary>The configured navigation host name.</summary>
    private const string MainWindowHostName = "mainWindow";

    /// <summary>Verifies that initialization uses the control's existing name for the host and navigation frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_WhenControlHasName_UsesExistingNameForNavigationHost()
    {
        var control = new TestNavigationUserControl { Name = MainWindowHostName };

        control.InitializeForTest();

        await Assert.That(control.Name).IsEqualTo(MainWindowHostName);
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(MainWindowHostName);
        await Assert.That(control.NavigationFrame?.HostName).IsEqualTo(MainWindowHostName);
        await Assert.That(control.NavigationFrame?.Name).IsEqualTo(MainWindowHostName);
    }

    /// <summary>Verifies that an unnamed control gets a generated host name without changing its element name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_WhenControlHasNoName_UsesGeneratedHostNameWithoutSettingElementName()
    {
        var control = new TestNavigationUserControl();

        control.InitializeForTest();

        var hostName = ((IUseNavigation)control).Name;

        await Assert.That(control.Name).IsNull();
        await Assert.That(string.IsNullOrWhiteSpace(hostName)).IsFalse();
        await Assert
            .That(hostName!.StartsWith("__crisscross_navhost_NavigationUserControl_", StringComparison.Ordinal))
            .IsTrue();
        await Assert.That(control.NavigationFrame?.HostName).IsEqualTo(hostName);
        await Assert.That(control.NavigationFrame?.Name).IsEqualTo(hostName);
    }

    /// <summary>Exposes the navigation control's initialization hook for tests.</summary>
    private sealed class TestNavigationUserControl : AvaloniaNavigationUserControl
    {
        /// <summary>Runs the control's initialization hook without attaching it to a window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void InitializeForTest() => OnInitialized();
    }
}
