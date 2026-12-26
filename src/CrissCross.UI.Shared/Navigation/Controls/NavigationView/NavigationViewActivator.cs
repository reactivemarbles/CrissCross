// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if !CRISSCROSS_WINUI
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Designer;
#else
using CrissCross.WPF.UI.Designer;
#endif
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Internal activator for creating content instances of the navigation view items.</summary>
#if CRISSCROSS_WINUI
[RequiresUnreferencedCode("The constructors of a page type may be removed by trimming.")]
#endif
internal static class NavigationViewActivator
{
    /// <summary>Creates a page using its available constructors and the configured services.</summary>
    /// <param name="pageType">The type of page to instantiate.</param>
    /// <param name="dataContext">The optional context that can supply a constructor argument or be assigned to the page.</param>
    /// <returns>The created page, a placeholder in the designer, or null if no element is returned.</returns>
    /// <exception cref="InvalidCastException">The page type does not derive from <see cref="FrameworkElement"/>.</exception>
    /// <exception cref="InvalidOperationException">No public constructor can be called with the available arguments.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FrameworkElement? CreateInstance(Type pageType, object? dataContext = null) =>
#if CRISSCROSS_WINUI || NET472_OR_GREATER || NETCOREAPP3_0_OR_GREATER
        CreateInstance(pageType, dataContext, ControlsServices.ControlsServiceProvider);
#else
        CreateInstance(pageType, dataContext, null);
#endif

    /// <summary>Creates a page using one service provider throughout constructor selection and invocation.</summary>
    /// <param name="pageType">The type of page to instantiate.</param>
    /// <param name="dataContext">The optional context to pass into the page.</param>
    /// <param name="services">The provider for constructor arguments, or null when services are unavailable.</param>
    /// <returns>The created page, a designer placeholder, or null if no element is returned.</returns>
    /// <exception cref="InvalidCastException">The page type does not derive from <see cref="FrameworkElement"/>.</exception>
    /// <exception cref="InvalidOperationException">No public constructor can be called with the available arguments.</exception>
    internal static FrameworkElement? CreateInstance(Type pageType, object? dataContext, IServiceProvider? services)
    {
        if (!typeof(FrameworkElement).IsAssignableFrom(pageType))
        {
            throw new InvalidCastException(
                $"PageType of {typeof(INavigationViewItem)} must be derived from "
                    + $"{typeof(FrameworkElement)}. {pageType} is not.");
        }

#if !CRISSCROSS_WINUI
        if (DesignerHelper.IsInDesignMode)
        {
            return new Page { Content = new TextBlock { Text = "Pages are not rendered while using the Designer. Edit the page template directly.", }, };
        }
#endif

        FrameworkElement? instance;

        if (TryCreateFromServiceProvider(pageType, dataContext, services, out instance))
        {
            return instance;
        }

        if (services is null && dataContext is not null)
        {
            instance = InvokeElementConstructor(pageType, dataContext);

            if (instance is not null)
            {
                return instance;
            }
        }

        var emptyConstructor =
            FindParameterlessConstructor(pageType)
            ?? throw new InvalidOperationException(
                $"The {pageType} page does not have a parameterless constructor. If you are using "
                    + $"{typeof(IPageService)}, do not navigate initially or use Cache or Precache.");

        instance = emptyConstructor.Invoke(null) as FrameworkElement;
        SetDataContext(instance, dataContext);

        return instance;
    }

    /// <summary>Tries to create the page using the configured service provider.</summary>
    /// <param name="pageType">The page type.</param>
    /// <param name="dataContext">The data context.</param>
    /// <param name="services">The provider to use when resolving constructor arguments.</param>
    /// <param name="instance">The created instance.</param>
    /// <returns><c>true</c> if an instance was created; otherwise, <c>false</c>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>FitBestConstructor(pageConstructors, dataContext)</c> is <see langword="null"/>.</exception>
    private static bool TryCreateFromServiceProvider(Type pageType, object? dataContext, IServiceProvider? services, out FrameworkElement? instance)
    {
        instance = null;
        if (services is null)
        {
            return false;
        }

        var pageConstructors = pageType.GetConstructors();
        var parameterlessCount = 0;
        foreach (var constructor in pageConstructors)
        {
            if (constructor.GetParameters().Length == 0)
            {
                parameterlessCount++;
            }
        }

        var parameterfullCount = pageConstructors.Length - parameterlessCount;

        if (parameterlessCount == 1)
        {
            instance = FindParameterlessConstructor(pageType)?.Invoke(null) as FrameworkElement;
#if CRISSCROSS_WINUI
            SetDataContext(instance, dataContext);
#endif
            return true;
        }

        if (parameterlessCount != 0 || parameterfullCount <= 0)
        {
            return false;
        }

        var selectedCtor =
            FitBestConstructor(pageConstructors, dataContext, services)
            ?? throw new InvalidOperationException(CreateMissingConstructorMessage(pageType));

        instance = InvokeElementConstructor(selectedCtor, dataContext, services);
        SetDataContext(instance, dataContext);
        return true;
    }

    /// <summary>Creates an actionable diagnostic when page activation cannot select a constructor.</summary>
    /// <param name="pageType">The page type being activated.</param>
    /// <returns>The activation error message.</returns>
    private static string CreateMissingConstructorMessage(Type pageType) =>
        $"""
         The {pageType} page does not have a parameterless constructor, or the required services
         have not been configured for dependency injection. Use the static {nameof(ControlsServices)} class
         to initialize the GUI library with your service provider. If you are using {typeof(IPageService)},
         do not navigate initially or use Cache or Precache.
         """;

    /// <summary>Uses the data context for an exact type match, then checks the service provider.</summary>
    /// <param name="parameterType">The constructor parameter's declared type.</param>
    /// <param name="dataContext">The optional context to check before the service provider.</param>
    /// <param name="services">The provider to check after the context.</param>
    /// <returns>The matching argument, or null if no value can be resolved.</returns>
    private static object? ResolveConstructorParameter(Type parameterType, object? dataContext, IServiceProvider services) =>
        dataContext is not null && dataContext.GetType() == parameterType ? dataContext : services.GetService(parameterType);

    /// <summary>Picks the constructor with the fewest parameters among those whose arguments can all be resolved.</summary>
    /// <param name="parameterfullCtors">The constructors to examine. Constructors without parameters are skipped.</param>
    /// <param name="dataContext">The optional value that can satisfy parameters of its exact type.</param>
    /// <param name="services">The provider for the remaining arguments.</param>
    /// <returns>The chosen constructor, or null if none can be called.</returns>
    private static ConstructorInfo? FitBestConstructor(ConstructorInfo[] parameterfullCtors, object? dataContext, IServiceProvider services)
    {
        ConstructorInfo? selectedConstructor = null;
        var selectedScore = int.MaxValue;

        foreach (var constructor in parameterfullCtors)
        {
            var parameters = constructor.GetParameters();
            var fullyResolved = true;
            foreach (var parameter in parameters)
            {
                if (ResolveConstructorParameter(parameter.ParameterType, dataContext, services) is not null)
                {
                    continue;
                }

                fullyResolved = false;
                break;
            }

            if (!fullyResolved || parameters.Length <= 0 || parameters.Length >= selectedScore)
            {
                continue;
            }

            selectedConstructor = constructor;
            selectedScore = parameters.Length;
        }

        return selectedConstructor;
    }

    /// <summary>Resolves the selected constructor's arguments and invokes it.</summary>
    /// <param name="ctor">The constructor with parameters that can be supplied.</param>
    /// <param name="dataContext">The optional value that can satisfy parameters of its exact type.</param>
    /// <param name="services">The provider for the remaining arguments.</param>
    /// <returns>The created element, or null if the result is not a framework element.</returns>
    private static FrameworkElement? InvokeElementConstructor(ConstructorInfo ctor, object? dataContext, IServiceProvider services)
    {
        var parameters = ctor.GetParameters();
        var arguments = new object?[parameters.Length];
        for (var index = 0; index < parameters.Length; index++)
        {
            arguments[index] = ResolveConstructorParameter(parameters[index].ParameterType, dataContext, services);
        }

        return ctor.Invoke(arguments) as FrameworkElement;
    }

    /// <summary>Tries to construct a page using a single argument of the context's exact runtime type.</summary>
    /// <param name="pageType">The page type to inspect for a public constructor.</param>
    /// <param name="dataContext">The context passed as the constructor argument.</param>
    /// <returns>The created element, or null if no constructor matches or the result is not a framework element.</returns>
    private static FrameworkElement? InvokeElementConstructor(Type pageType, object? dataContext)
    {
        var ctor = dataContext is null
            ? pageType.GetConstructor(Type.EmptyTypes)
            : pageType.GetConstructor([dataContext!.GetType()]);

        return ctor is null ? null : ctor.Invoke([dataContext]) as FrameworkElement;
    }

    /// <summary>Finds a public constructor that takes no arguments.</summary>
    /// <param name="pageType">The type to inspect, or null to skip the lookup.</param>
    /// <returns>The matching constructor, or null if none exists.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ConstructorInfo? FindParameterlessConstructor(Type? pageType) =>
        pageType?.GetConstructor(Type.EmptyTypes);

    /// <summary>Sets the element's data context only when both arguments are present.</summary>
    /// <param name="element">The created page, which may be null.</param>
    /// <param name="dataContext">The context to assign. Null leaves the existing context unchanged.</param>
    private static void SetDataContext(FrameworkElement? element, object? dataContext)
    {
        if (element is null || dataContext is null)
        {
            return;
        }

        element.DataContext = dataContext;
    }
}
