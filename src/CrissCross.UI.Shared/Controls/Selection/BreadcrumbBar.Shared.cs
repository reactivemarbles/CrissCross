// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides the shared BreadcrumbBar contract and behavior.</summary>
public partial class BreadcrumbBar
{
    /// <summary>Property for <see cref="Command"/>.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(BreadcrumbBar),
        new(null));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(BreadcrumbBar),
        new(null));

    /// <summary>The error reported when navigation has not been configured.</summary>
    private const string HostNotConfiguredMessage =
        "Host name is not set. Call SetupNavigation and pass the Host Name of the Navigation host.";

    /// <summary>The host that handles requests from this breadcrumb bar.</summary>
    private string? _hostName;

    /// <summary>Gets the command that the item template uses to raise a click for the selected item.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Navigates to the registered view and uses the view model type name as the label for a new breadcrumb.</summary>
    /// <typeparam name="T">The view model type registered for the destination.</typeparam>
    /// <param name="request">The request. The bar sets its host name to the host passed to <see cref="SetupNavigation"/>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo<T>(NavigationKeyRequest<T> request)
        where T : class, IRxObject => NavigateTo(request, null);

    /// <summary>Navigates to the registered view and updates the path shown in the bar.</summary>
    /// <typeparam name="T">The view model type registered for the destination.</typeparam>
    /// <param name="request">The request. The bar sets its host name to the host passed to <see cref="SetupNavigation"/>.</param>
    /// <param name="breadcrumbItemContent">The label for a new item. If null, the label is the destination type name.</param>
    /// <exception cref="InvalidOperationException">The bar has no navigation host name.</exception>
    /// <remarks>If an item for the destination type exists, the bar keeps its label and removes the items after it.</remarks>
    public void NavigateTo<T>(NavigationKeyRequest<T> request, string? breadcrumbItemContent)
        where T : class, IRxObject
    {
        if (string.IsNullOrEmpty(_hostName))
        {
            throw new InvalidOperationException(HostNotConfiguredMessage);
        }

        UpdateItems(request.Key, breadcrumbItemContent);
        request.Options.HostName = _hostName;
        this.NavigateToView(request);
    }

    /// <summary>Navigates to the registered view without a contract or parameter and updates the path shown in the bar.</summary>
    /// <param name="type">The view model type registered for the destination.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo(Type type) => NavigateTo(type, null, null, null);

    /// <summary>Navigates to the specified view and updates the breadcrumb.</summary>
    /// <param name="type">The view model type registered for the destination.</param>
    /// <param name="contract">The registration key for the view, or null to use the default registration.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo(Type type, string? contract) => NavigateTo(type, contract, null, null);

    /// <summary>Navigates to the specified view and updates the breadcrumb.</summary>
    /// <param name="type">The view model type registered for the destination.</param>
    /// <param name="contract">The registration key for the view, or null to use the default registration.</param>
    /// <param name="parameter">The value passed with the navigation request. It may be null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo(Type type, string? contract, object? parameter) =>
        NavigateTo(type, contract, parameter, null);

    /// <summary>Navigates back without a parameter and updates the bar if the host returns a destination.</summary>
    /// <returns>The destination view model, or null if the bar is empty or the host returns no destination.</returns>
    /// <exception cref="InvalidOperationException">The bar has no navigation host name. Call <see cref="SetupNavigation"/> first.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack() => NavigateBack(null);

    /// <summary>Checks whether the item can be displayed without creating a container.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True if the item is a <see cref="BreadcrumbBarItem"/>; otherwise, false.</returns>
    protected override bool IsItemItsOwnContainerOverride(object item) => item is BreadcrumbBarItem;

    /// <summary>Creates the container used to display an item that has no container of its own.</summary>
    /// <returns>A new <see cref="BreadcrumbBarItem"/>.</returns>
    protected override DependencyObject GetContainerForItemOverride() => new BreadcrumbBarItem();
}
