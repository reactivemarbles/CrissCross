// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>Service that provides pages for navigation.</summary>
/// <param name="serviceProvider">The service provider.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="PageService" /> class.
/// Creates new instance and attaches the <see cref="IServiceProvider" />.
/// </remarks>
internal sealed class PageService(IServiceProvider serviceProvider) : IPageService
{
    /// <inheritdoc />
    public T? GetPage<T>(PageNavigationRequest<T> request)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(request);
        return (T?)serviceProvider.GetService(CheckIsControl(request.PageType));
    }

    /// <inheritdoc />
    public Control? GetPage(Type pageType) =>
        serviceProvider.GetService(CheckIsControl(pageType)) as Control;

    /// <summary>Provides the CheckIsControl member.</summary>
    /// <param name="pageType">The pageType value.</param>
    /// <returns>The result.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>!typeof(Control).IsAssignableFrom(pageType)</c>.</exception>
    private static Type CheckIsControl(Type pageType)
    {
        if (!typeof(Control).IsAssignableFrom(pageType))
        {
            throw new InvalidOperationException("The page should be an Avalonia control.");
        }

        return pageType;
    }
}
