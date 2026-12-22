// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Shows a breadcrumb trail, which is a row of items for the path the user took, and updates it as you navigate a hosted view.</summary>
[System.Diagnostics.DebuggerDisplay("BreadcrumbBar: {TemplateButtonCommand}")]
public class BreadcrumbBar : ItemsControl, IUseHostedNavigation
{
    /// <summary>Identifies the <see cref="Command"/> styled property.</summary>
    public static readonly StyledProperty<ICommand> CommandProperty = AvaloniaProperty.Register<
        BreadcrumbBar,
        ICommand
    >(nameof(Command));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> styled property.</summary>
    public static readonly StyledProperty<IReactiveCommand> TemplateButtonCommandProperty = AvaloniaProperty.Register<
        BreadcrumbBar,
        IReactiveCommand
    >(nameof(TemplateButtonCommand));

    /// <summary>Identifies the <see cref="ItemClicked"/> routed event. The event bubbles up the control tree.</summary>
    public static readonly RoutedEvent ItemClickedEvent = RoutedEvent.Register<BreadcrumbBarItemClickedEventArgs>(
        nameof(ItemClicked),
        RoutingStrategies.Bubble,
        typeof(BreadcrumbBar));

    /// <summary>The error message used when navigation runs before <see cref="SetupNavigation"/> sets a host name.</summary>
    private const string MissingHostNameMessage =
        "Host name is not set. Call SetupNavigation and pass the Host Name of the Navigation host.";

    /// <summary>The name of the navigation host, or <see langword="null"/> before <see cref="SetupNavigation"/> is called.</summary>
    private string? _hostName;

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBar"/> class.</summary>
    public BreadcrumbBar() => _ = SetValue(
            TemplateButtonCommandProperty,
            ReactiveCommand.Create<object>(static content => ArgumentExceptionHelper.ThrowIfNull(content)));

    /// <summary>Occurs when an item is clicked in the <see cref="BreadcrumbBar"/>. <see cref="OnItemClicked"/> raises this event.</summary>
    public event EventHandler<BreadcrumbBarItemClickedEventArgs> ItemClicked
    {
        add => AddHandler(ItemClickedEvent, value);
        remove => RemoveHandler(ItemClickedEvent, value);
    }

    /// <summary>Gets the <see cref="ReactiveCommand{Tin, Tout}"/> for item buttons in the control template. The built-in command only rejects null content.</summary>
    public IReactiveCommand TemplateButtonCommand => GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets your own command to run when an item is clicked. It can run twice: with the item and with null, if it allows each.</summary>
    public ICommand Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(BreadcrumbBar);

    /// <summary>Sets the navigation host that this breadcrumb bar controls. Call it before you navigate.</summary>
    /// <param name="hostName">The name of the navigation host.</param>
    public void SetupNavigation(string hostName) => _hostName = hostName;

    /// <summary>Navigates to the view registered for a view model type and updates the breadcrumb trail.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model type requires runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model type may require members removed by trimming.")]
    public void NavigateTo(Type type) => NavigateTo(type, null, null, null);

    /// <summary>Navigates to the view registered for a view model type and contract, and updates the breadcrumb trail.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <param name="contract">The contract, a name that picks one of several registrations, or <see langword="null"/> for the default.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model type requires runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model type may require members removed by trimming.")]
    public void NavigateTo(Type type, string? contract) => NavigateTo(type, contract, null, null);

    /// <summary>Navigates to the view registered for a view model type, passes a parameter, and updates the breadcrumb trail.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <param name="contract">The contract, a name that picks one of several registrations, or <see langword="null"/> for the default.</param>
    /// <param name="parameter">A value to pass with the navigation request, or <see langword="null"/>.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model type requires runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model type may require members removed by trimming.")]
    public void NavigateTo(Type type, string? contract, object? parameter) =>
        NavigateTo(type, contract, parameter, null);

    /// <summary>Updates the breadcrumb trail and then navigates to the view registered for a view model type.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <param name="contract">The contract, a name that picks one of several registrations, or <see langword="null"/> for the default.</param>
    /// <param name="parameter">A value to pass with the navigation request, or <see langword="null"/>.</param>
    /// <param name="breadcrumbItemContent">The content of a new breadcrumb item. <see langword="null"/> uses the type name. An existing item keeps its content.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    /// <remarks>If the trail already has an item for the type, the items after it are removed. Otherwise, a new item is added at the end.</remarks>
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model type requires runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model type may require members removed by trimming.")]
    public void NavigateTo(Type type, string? contract, object? parameter, string? breadcrumbItemContent)
    {
        if (string.IsNullOrEmpty(_hostName))
        {
            throw new InvalidOperationException(MissingHostNameMessage);
        }

        ArgumentExceptionHelper.ThrowIfNull(type);

        UpdateItems(type, breadcrumbItemContent);

        this.NavigateToView(
            type,
            new NavigationRequestOptions { HostName = _hostName, Contract = contract, Parameter = parameter, });
    }

    /// <summary>Navigates back and trims the breadcrumb trail to the view model that is shown.</summary>
    /// <returns>The view model navigated back to, or <see langword="null"/> when the trail is empty or there is nowhere to go back to.</returns>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack() => NavigateBack(null);

    /// <summary>Navigates back, passes a parameter, and trims the breadcrumb trail to the view model that is shown.</summary>
    /// <param name="parameter">A value to pass with the back navigation, or <see langword="null"/>.</param>
    /// <returns>The view model navigated back to, or <see langword="null"/> when the trail is empty or there is nowhere to go back to.</returns>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    public IRxObject? NavigateBack(object? parameter)
    {
        if (string.IsNullOrEmpty(_hostName))
        {
            throw new InvalidOperationException(MissingHostNameMessage);
        }

        if (Items.Count == 0)
        {
            return null;
        }

        var vm = this.NavigateBack(_hostName, parameter);
        if (vm is not null)
        {
            UpdateItems(vm.GetType(), vm.DisplayName);
        }

        return vm;
    }

    /// <summary>Raises <see cref="ItemClicked"/> and then runs <see cref="Command"/> once, with the item, or with null if the command does not accept the item.</summary>
    /// <param name="item">The item that was clicked.</param>
    /// <param name="index">The position of the clicked item, starting at zero.</param>
    protected virtual void OnItemClicked(object item, int index)
    {
        RaiseEvent(new BreadcrumbBarItemClickedEventArgs(ItemClickedEvent, this, item, index));
        if (Command is not { } command)
        {
            return;
        }

        if (command.CanExecute(item))
        {
            command.Execute(item);
        }
        else if (command.CanExecute(null))
        {
            command.Execute(null);
        }
    }

    /// <summary>Creates the element that is used to display the given item.</summary>
    /// <param name="item">The item to display. This method does not use it.</param>
    /// <param name="index">The position of the item. This method does not use it.</param>
    /// <param name="recycleKey">The key used to reuse containers. This method does not use it.</param>
    /// <returns>
    /// A new <see cref="BreadcrumbBarItem"/>.
    /// </returns>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new BreadcrumbBarItem();

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerReleased(e);
        if (e.InitialPressMouseButton != MouseButton.Left
            || (e.Source as Visual)?.FindAncestorOfType<BreadcrumbBarItem>(includeSelf: true) is not { } container)
        {
            return;
        }

        var index = IndexFromContainer(container);
        OnItemClicked(Items[index]!, index);
    }

    /// <summary>Called when the <see cref="BreadcrumbBar"/> is loaded. This override does nothing and does not call the base method.</summary>
    /// <param name="e">The routed event arguments.</param>
    protected override void OnLoaded(RoutedEventArgs e) { }

    /// <summary>Called when the <see cref="BreadcrumbBar"/> is unloaded. This override does nothing and does not call the base method.</summary>
    /// <param name="e">The routed event arguments.</param>
    protected override void OnUnloaded(RoutedEventArgs e) { }

    /// <summary>Finds the first breadcrumb item that navigates to a type.</summary>
    /// <param name="typeName">The view model type to look for.</param>
    /// <returns>The matching item, or <see langword="null"/> when no item navigates to the type.</returns>
    private BreadcrumbBarItem? FindItem(Type typeName)
    {
        foreach (var item in Items)
        {
            if (item is BreadcrumbBarItem breadcrumbItem && breadcrumbItem.NavigationType == typeName)
            {
                return breadcrumbItem;
            }
        }

        return null;
    }

    /// <summary>Removes the items after the one for a type, or adds a new item for the type when there is none.</summary>
    /// <param name="typeName">The view model type being shown.</param>
    /// <param name="content">The content of a new item, or <see langword="null"/> to use the type name.</param>
    private void UpdateItems(Type typeName, string? content = null)
    {
        var existingItem = FindItem(typeName);
        if (existingItem is not null)
        {
            var index = Items.IndexOf(existingItem);
            for (var i = Items.Count - 1; i > index; i--)
            {
                Items.RemoveAt(i);
            }
        }
        else
        {
            _ = Items.Add(new BreadcrumbBarItem { NavigationType = typeName, Content = content ?? typeName.Name });
        }
    }
}
