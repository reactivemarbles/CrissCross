// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>Service that provides pages for navigation. Each page is an Avalonia control that comes from a service provider.</summary>
/// <param name="serviceProvider">The service provider that supplies the page instances.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="PageService" /> class.
/// Creates new instance and attaches the <see cref="IServiceProvider" />.
/// </remarks>
internal sealed class PageService(IServiceProvider serviceProvider) : IPageService
{
    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The requested page type is not an Avalonia control.</exception>
    public T? GetPage<T>(PageNavigationRequest<T> request)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(request);
        return (T?)serviceProvider.GetService(CheckIsControl(request.PageType));
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException"><paramref name="pageType"/> is not an Avalonia control.</exception>
    public Control? GetPage(Type pageType) =>
        serviceProvider.GetService(CheckIsControl(pageType)) as Control;

    /// <summary>Checks that a page type is an Avalonia control.</summary>
    /// <param name="pageType">The page type to check.</param>
    /// <returns>The same page type.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="pageType"/> does not derive from <see cref="Control"/>.</exception>
    private static Type CheckIsControl(Type pageType)
    {
        if (!typeof(Control).IsAssignableFrom(pageType))
        {
            throw new InvalidOperationException("The page should be an Avalonia control.");
        }

        return pageType;
    }
}
