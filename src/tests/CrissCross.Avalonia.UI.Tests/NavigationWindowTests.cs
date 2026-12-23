// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks navigation windows and controls that are shown on the screen.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationWindowTests
{
    /// <summary>The name of the window or control.</summary>
    private const string Main = "shown-main";

    /// <summary>Checks a window shows its frame, and names it after itself until it is given a host name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Window_ShowsItsFrame()
    {
        const string other = "shown-other";
        var window = new NavigationWindow { Name = Main };
        await Assert.That(window.HostName).IsEqualTo(Main);
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var frame = window.NavigationFrame!;
            await Assert.That(TopLevel.GetTopLevel(frame)).IsSameReferenceAs(window);
            await Assert.That(frame.HostName).IsEqualTo(Main);
            await Assert.That(window.CanNavigateBack).IsNotNull();
            await Assert.That(frame.NavigateBackIsEnabled).IsTrue();
            window.NavigateBackIsEnabled = false;
            await Assert.That(frame.NavigateBackIsEnabled).IsFalse();

            window.HostName = other;
            await Assert.That(frame.HostName).IsEqualTo(other);
            window.HostName = " ";
            await Assert.That(frame.HostName).IsEqualTo(Main);
            await Assert.That(((ISetNavigation)window).Name).IsEqualTo(Main);
        }
        finally
        {
            window.Close();
        }

        await Assert.That(window.NavigationFrame!.IsDisposed).IsTrue();
    }

    /// <summary>Checks showing a named window is enough for its frame to use that name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownWindow_NamesItsFrame()
    {
        const string shown = "shown-only";
        var window = new NavigationWindow { Name = shown };
        window.Show();
        try
        {
            await Assert.That(window.NavigationFrame!.HostName).IsEqualTo(shown);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a control shows its frame under its own name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Control_ShowsItsFrame()
    {
        var control = new NavigationUserControl { Name = Main, NavigateBackIsEnabled = false };
        await Assert.That(control.CanNavigateBack).IsNull();
        using var host = new ControlHost(control);
        var frame = control.NavigationFrame!;
        await Assert.That(frame.GetVisualAncestors()).Contains(control);
        await Assert.That(frame.HostName).IsEqualTo(Main);
        await Assert.That(frame.NavigateBackIsEnabled).IsFalse();
        await Assert.That(control.CanNavigateBack).IsNotNull();
        await Assert.That(((ISetNavigation)control).Name).IsEqualTo(Main);
        await Assert.That(((IUseNavigation)control).Name).IsEqualTo(Main);
    }

    /// <summary>Checks a typed window or control makes its view model when it is shown, and keeps one it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedViews_HaveAViewModel()
    {
        var given = new PageViewModel();
        var control = new NavigationUserControl<PageViewModel>();
        IViewFor view = control;
        using (new ControlHost(control))
        {
            await Assert.That(control.BindingRoot).IsNotNull();
            await Assert.That(view.ViewModel).IsSameReferenceAs(control.ViewModel);
        }

        var window = new NavigationWindow<PageViewModel>();
        view = window;
        view.ViewModel = given;
        window.Show();
        await Assert.That(window.BindingRoot).IsSameReferenceAs(given);
        await Assert.That(view.ViewModel).IsSameReferenceAs(given);
        window.Close();
    }

    /// <summary>Checks a missing presenter is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingPresenter_IsRefused()
    {
        await Assert.That(new OpenWindow().Register(null!)).IsFalse();
        await Assert.That(new OpenControl().Register(null!)).IsFalse();
    }

    /// <summary>The view model of the typed views.</summary>
    private sealed class PageViewModel : RxObject;

    /// <summary>Exposes the protected parts of a window.</summary>
    private sealed class OpenWindow : NavigationWindow
    {
        /// <summary>Registers a presenter.</summary>
        /// <param name="presenter">The presenter.</param>
        /// <returns>Whether it was accepted.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Register(ContentPresenter presenter) => RegisterContentPresenter(presenter);
    }

    /// <summary>Exposes the protected parts of a control.</summary>
    private sealed class OpenControl : NavigationUserControl
    {
        /// <summary>Registers a presenter.</summary>
        /// <param name="presenter">The presenter.</param>
        /// <returns>Whether it was accepted.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Register(ContentPresenter presenter) => RegisterContentPresenter(presenter);
    }
}
