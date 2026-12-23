// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Navigates and creates objects from types that are known only at run time.</summary>
internal static class RuntimeTypeNavigation
{
    /// <summary>The configuration switch that turns lookups by run-time type on or off.</summary>
    private const string SwitchName = "CrissCross.WinUI.UI.IsRuntimeTypeLookupSupported";

    /// <summary>The reason a run-time lookup is unsafe in a trimmed application.</summary>
    private const string LookupMessage = "The members of a type that is known only at run time may be removed by trimming.";

    /// <summary>Gets a value indicating whether the application can inspect types that are known only at run time.</summary>
    /// <value>The value of the configuration switch, or true when the runtime can generate code.</value>
    [FeatureSwitchDefinition(SwitchName)]
    [FeatureGuard(typeof(RequiresUnreferencedCodeAttribute))]
    [FeatureGuard(typeof(RequiresDynamicCodeAttribute))]
    internal static bool IsLookupSupported { get; } =
        AppContext.TryGetSwitch(SwitchName, out var isEnabled) ? isEnabled : RuntimeFeature.IsDynamicCodeSupported;

    /// <summary>Opens the view of a view model type in a navigation host.</summary>
    /// <param name="navigation">The object that sends the request.</param>
    /// <param name="viewModelType">The view model type.</param>
    /// <param name="options">The host, contract and parameter of the request.</param>
    /// <remarks>Applications compiled ahead of time resolve the type through the navigation registry instead of the view locator.</remarks>
    internal static void NavigateTo(IUseHostedNavigation navigation, Type viewModelType, NavigationRequestOptions options)
    {
        if (IsLookupSupported)
        {
            navigation.NavigateToView(viewModelType, options);
            return;
        }

        navigation.NavigateTo(viewModelType, options);
    }

    /// <summary>Creates a page from its type.</summary>
    /// <param name="pageType">The page type.</param>
    /// <param name="dataContext">The optional context that can supply a constructor argument or be assigned to the page.</param>
    /// <returns>The page, or null if the constructor returned no element.</returns>
    /// <exception cref="InvalidOperationException">The application cannot inspect types at run time, or no constructor fits.</exception>
    internal static FrameworkElement? CreatePage(Type pageType, object? dataContext) => IsLookupSupported
        ? CreatePageFromConstructors(pageType, dataContext)
        : throw new InvalidOperationException(
            $"The application was trimmed, so {pageType} cannot be created from its type. Set a page service or a service provider.");

    /// <summary>Creates a page with one of its constructors.</summary>
    /// <param name="pageType">The page type.</param>
    /// <param name="dataContext">The optional context for the page.</param>
    /// <returns>The page, or null if the constructor returned no element.</returns>
    [RequiresUnreferencedCode(LookupMessage)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static FrameworkElement? CreatePageFromConstructors(Type pageType, object? dataContext) =>
        NavigationViewActivator.CreateInstance(pageType, dataContext);
}
