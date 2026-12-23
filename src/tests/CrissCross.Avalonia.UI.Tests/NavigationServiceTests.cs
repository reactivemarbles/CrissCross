// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Border = Avalonia.Controls.Border;
using TextBlock = Avalonia.Controls.TextBlock;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the navigation service opens pages on its navigation control.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationServiceTests
{
    /// <summary>The text of a page from the service provider.</summary>
    private const string FromProvider = "provider";

    /// <summary>The text of a page from the page service.</summary>
    private const string FromPageService = "page service";

    /// <summary>Checks pages come from the service provider until a page service is set, before or after the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageService_ReplacesTheServiceProvider()
    {
        var late = new NavigationService(new Pages(FromProvider));
        late.SetNavigationControl(CreateView());
        _ = late.Navigate(typeof(TextBlock));
        await Assert.That(GetText(late)).IsEqualTo(FromProvider);
        late.SetPageService(new Pages(FromPageService));
        _ = late.Navigate(typeof(Border));
        _ = late.Navigate(typeof(TextBlock));
        await Assert.That(GetText(late)).IsEqualTo(FromPageService);

        var early = new NavigationService(new Pages(FromProvider));
        early.SetPageService(new Pages(FromPageService));
        early.SetNavigationControl(CreateView());
        _ = early.Navigate(typeof(TextBlock));
        await Assert.That(GetText(early)).IsEqualTo(FromPageService);
        await Assert.That(() => early.SetPageService(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks every way to navigate reaches the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_ReachesTheControl()
    {
        const string Data = "data";
        var service = new NavigationService(new Pages(FromProvider));
        var view = CreateView();
        var id = ((INavigationViewItem)view.MenuItems[0]!).Id;
        service.SetNavigationControl(view);

        await Assert.That(service.GetNavigationControl()).IsSameReferenceAs(view);
        await Assert.That(service.GoBack()).IsFalse();
        await Assert.That(service.Navigate(typeof(TextBlock), Data)).IsTrue();
        await Assert.That(((TextBlock)view.Content!).DataContext).IsEqualTo(Data);
        await Assert.That(service.NavigateWithHierarchy(typeof(Border))).IsTrue();
        await Assert.That(service.GoBack()).IsTrue();
        await Assert.That(view.Content).IsTypeOf<TextBlock>();
        await Assert.That(service.GoForward()).IsTrue();
        await Assert.That(view.Content).IsTypeOf<Border>();
        await Assert.That(service.Navigate(id)).IsTrue();
        await Assert.That(service.NavigateWithHierarchy(typeof(Border), Data)).IsTrue();
        await Assert.That(((Border)view.Content!).DataContext).IsEqualTo(Data);
        await Assert.That(service.Navigate(id, Data)).IsTrue();
        await Assert.That(service.Navigate("missing")).IsFalse();
    }

    /// <summary>Creates a control with two pages.</summary>
    /// <returns>The control.</returns>
    private static NavigationView CreateView()
    {
        var view = new NavigationView();
        _ = view.MenuItems.Add(new NavigationViewItem("Text", typeof(TextBlock)));
        _ = view.MenuItems.Add(new NavigationViewItem(nameof(Border), typeof(Border)));
        return view;
    }

    /// <summary>Gets the text of the page that is open.</summary>
    /// <param name="service">The navigation service.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string? GetText(NavigationService service) => ((TextBlock)((NavigationView)service.GetNavigationControl()).Content!).Text;

    /// <summary>Creates pages that say where they came from.</summary>
    /// <param name="source">The text of each page.</param>
    private sealed class Pages(string source) : IServiceProvider, IPageService
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(typeof(T)) as T;

        /// <inheritdoc/>
        public Control? GetPage(Type pageType) => pageType == typeof(TextBlock) ? new TextBlock { Text = source } : new Border();
    }
}
