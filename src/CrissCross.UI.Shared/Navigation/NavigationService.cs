// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A service that provides methods related to navigation.</summary>
/// <param name="serviceProvider">Service provider providing page instances.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="NavigationService"/> class.
/// </remarks>
#if CRISSCROSS_WINUI
[DebuggerDisplay("NavigationService: {_navigationControl}")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public class NavigationService(IServiceProvider serviceProvider) : INavigationService
{
    /// <summary>Control representing navigation.</summary>
    private INavigationView? _navigationControl;

    /// <summary>Locally attached page service.</summary>
    private IPageService? _pageService;

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif

    /// <inheritdoc />
    public INavigationView GetNavigationControl() =>
        _navigationControl ?? throw new ArgumentNullException(nameof(_navigationControl));

    /// <inheritdoc />
    public void SetNavigationControl(INavigationView navigation)
    {
        _navigationControl = navigation;

        if (_pageService is not null)
        {
            _navigationControl.SetPageService(_pageService);

            return;
        }

        _navigationControl.SetServiceProvider(serviceProvider);
    }

    /// <inheritdoc />
    public void SetPageService(IPageService pageService)
    {
        ArgumentExceptionHelper.ThrowIfNull(pageService);
        _pageService = pageService;
        if (_navigationControl is null)
        {
            return;
        }

        _navigationControl.SetPageService(pageService);

        // The control asks a service provider first, and it may have one already.
        _navigationControl.SetServiceProvider(new PageServiceProvider(pageService));
    }

    /// <inheritdoc />
    public bool Navigate(Type pageType)
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.Navigate(pageType);
    }

    /// <inheritdoc />
    public bool Navigate(Type pageType, object? dataContext)
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.Navigate(pageType, dataContext);
    }

    /// <inheritdoc />
    public bool Navigate(string pageIdOrTargetTag)
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.Navigate(pageIdOrTargetTag);
    }

    /// <inheritdoc />
    public bool Navigate(string pageIdOrTargetTag, object? dataContext)
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.Navigate(pageIdOrTargetTag, dataContext);
    }

    /// <inheritdoc />
    public bool GoBack()
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.GoBack();
    }

    /// <inheritdoc />
    public bool GoForward()
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.GoForward();
    }

    /// <inheritdoc />
    public bool NavigateWithHierarchy(Type pageType)
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.NavigateWithHierarchy(pageType);
    }

    /// <inheritdoc />
    public bool NavigateWithHierarchy(Type pageType, object? dataContext)
    {
        ThrowIfNavigationControlIsNull();

        return _navigationControl!.NavigateWithHierarchy(pageType, dataContext);
    }

    /// <summary>Throws if navigation control is null.</summary>
    /// <exception cref="ArgumentNullException">Navigation control.</exception>
    protected void ThrowIfNavigationControlIsNull()
    {
        if (_navigationControl is not null)
        {
            return;
        }

        throw new ArgumentNullException(nameof(_navigationControl));
    }

    /// <summary>Throws if page service is null.</summary>
    /// <exception cref="ArgumentNullException">_pageService.</exception>
    protected void ThrowIfPageServiceIsNull()
    {
        if (_pageService is not null)
        {
            return;
        }

        throw new ArgumentNullException(nameof(_pageService));
    }

    /// <summary>Supplies the pages of a page service to a control that asks for a service provider.</summary>
    /// <param name="pageService">The page service.</param>
    private sealed class PageServiceProvider(IPageService pageService) : IServiceProvider
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => pageService.GetPage(serviceType);
    }
}
