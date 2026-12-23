// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the path to the current view and lets users return to an earlier view in that path.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:BreadcrumbBar x:Name="BreadcrumbBar" /&gt;
/// </code>
/// </example>
[DebuggerDisplay("BreadcrumbBar: {ItemsSource}")]
public partial class BreadcrumbBar : Microsoft.UI.Xaml.Controls.ItemsControl, IUseHostedNavigation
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

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBar"/> class.</summary>
    public BreadcrumbBar()
    {
        DefaultStyleKey = typeof(BreadcrumbBar);
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<object?>(OnTemplateButtonClick));
        Loaded += static (sender, _) => ((BreadcrumbBar)sender).UpdateLastContainer();
    }

    /// <summary>Occurs when an item is clicked in the <see cref="BreadcrumbBar"/>.</summary>
    public event EventHandler<BreadcrumbBarItemClickedEventArgs>? ItemClicked;

    /// <summary>Gets the command that the item template uses to raise a click for the selected item.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets the command to run after <see cref="ItemClicked"/>. The default is no command.</summary>
    /// <remarks>The bar runs the command once, with the clicked item, or with null if the command does not accept the item.</remarks>
    [Bindable(true)]
    [Category("Action")]
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Connects the bar to a navigation host and enables navigation when users click a breadcrumb item.</summary>
    /// <param name="hostName">The name registered for the navigation host.</param>
    /// <remarks>A later call changes the host.</remarks>
    public void SetupNavigation(string hostName)
    {
        _hostName = hostName;
        ItemClicked -= OnNavigationItemClicked;
        ItemClicked += OnNavigationItemClicked;
    }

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

    /// <summary>Navigates to the specified view and updates the breadcrumb.</summary>
    /// <param name="type">The view model type registered for the destination.</param>
    /// <param name="contract">The registration key for the view, or null to use the default registration.</param>
    /// <param name="parameter">The value passed with the navigation request. It may be null.</param>
    /// <param name="breadcrumbItemContent">The label for a new item. If null, the label is the destination type name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is null.</exception>
    /// <exception cref="InvalidOperationException">The bar has no navigation host name.</exception>
    /// <remarks>If an item for the destination type exists, the bar keeps its label and removes the items after it.</remarks>
    public void NavigateTo(Type type, string? contract, object? parameter, string? breadcrumbItemContent)
    {
        if (string.IsNullOrEmpty(_hostName))
        {
            throw new InvalidOperationException(HostNotConfiguredMessage);
        }

        ArgumentExceptionHelper.ThrowIfNull(type);

        UpdateItems(type, breadcrumbItemContent);

        RuntimeTypeNavigation.NavigateTo(
            this,
            type,
            new() { HostName = _hostName, Contract = contract, Parameter = parameter, });
    }

    /// <summary>Navigates back without a parameter and updates the bar if the host returns a destination.</summary>
    /// <returns>The destination view model, or null if the bar is empty or the host returns no destination.</returns>
    /// <exception cref="InvalidOperationException">The bar has no navigation host name. Call <see cref="SetupNavigation"/> first.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack() => NavigateBack(null);

    /// <summary>Navigates back and updates the bar if the host returns a destination.</summary>
    /// <param name="parameter">The value passed with the navigation request. It may be null.</param>
    /// <returns>The destination view model, or null if the bar is empty or the host returns no destination.</returns>
    /// <exception cref="InvalidOperationException">The bar has no navigation host name. Call <see cref="SetupNavigation"/> first.</exception>
    public IRxObject? NavigateBack(object? parameter)
    {
        if (string.IsNullOrEmpty(_hostName))
        {
            throw new InvalidOperationException(HostNotConfiguredMessage);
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
        ItemClicked?.Invoke(this, new(item, index));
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

    /// <summary>Checks whether the item can be displayed without creating a container.</summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True if the item is a <see cref="BreadcrumbBarItem"/>; otherwise, false.</returns>
    protected override bool IsItemItsOwnContainerOverride(object item) => item is BreadcrumbBarItem;

    /// <summary>Creates the container used to display an item that has no container of its own.</summary>
    /// <returns>A new <see cref="BreadcrumbBarItem"/>.</returns>
    protected override DependencyObject GetContainerForItemOverride() => new BreadcrumbBarItem();

    /// <summary>Connects a container to this bar and marks the last one.</summary>
    /// <param name="element">The container.</param>
    /// <param name="item">The item that the container shows.</param>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        if (element is not BreadcrumbBarItem container)
        {
            return;
        }

        container.SetOwner(this);
        UpdateLastContainer();

        // The bar cannot find the position of a container until this method returns.
        container.IsLast = Equals(item, Items[^1]);
    }

    /// <summary>Disconnects a container that no longer shows an item.</summary>
    /// <param name="element">The container.</param>
    /// <param name="item">The item that the container showed.</param>
    protected override void ClearContainerForItemOverride(DependencyObject element, object item)
    {
        (element as BreadcrumbBarItem)?.SetOwner(null);
        base.ClearContainerForItemOverride(element, item);
    }

    /// <summary>Moves the last-item marker to the end of the changed path.</summary>
    /// <param name="e">The change data.</param>
    protected override void OnItemsChanged(object e)
    {
        base.OnItemsChanged(e);
        UpdateLastContainer();
    }

    /// <summary>Opens the destination of a clicked item.</summary>
    /// <param name="sender">The bar.</param>
    /// <param name="e">The clicked item.</param>
    private void OnNavigationItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs e)
    {
        if (e.Item is not BreadcrumbBarItem { NavigationType: { } type })
        {
            return;
        }

        NavigateTo(type);
    }

    /// <summary>Finds the item that navigates to a type.</summary>
    /// <param name="typeName">The navigation type.</param>
    /// <returns>The position of the item, or -1 when no item navigates to the type.</returns>
    private int FindItem(Type typeName)
    {
        for (var index = 0; index < Items.Count; index++)
        {
            if (Items[index] is BreadcrumbBarItem item && item.NavigationType == typeName)
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Trims the path after an existing destination or appends an item for a new destination.</summary>
    /// <param name="typeName">The destination view model type.</param>
    /// <param name="content">The label for a new item, or null to use the type name.</param>
    private void UpdateItems(Type typeName, string? content = null)
    {
        var index = FindItem(typeName);
        if (index < 0)
        {
            Items.Add(new BreadcrumbBarItem { NavigationType = typeName, Content = content ?? typeName.Name });
            return;
        }

        for (var i = Items.Count - 1; i > index; i--)
        {
            Items.RemoveAt(i);
        }
    }

    /// <summary>Finds the clicked item and its position and passes both to <see cref="OnItemClicked"/>.</summary>
    /// <param name="obj">The container or the item supplied by the clicked button.</param>
    /// <exception cref="ArgumentNullException">The clicked button supplied no item.</exception>
    private void OnTemplateButtonClick(object? obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        if (obj is BreadcrumbBarItem container && IndexFromContainer(container) is var index and >= 0)
        {
            OnItemClicked(Items[index], index);
            return;
        }

        OnItemClicked(obj, Items.IndexOf(obj));
    }

    /// <summary>Marks the last item and clears the mark of the others.</summary>
    private void UpdateLastContainer()
    {
        for (var index = 0; index < Items.Count; index++)
        {
            if (ContainerFromIndex(index) is BreadcrumbBarItem container)
            {
                container.IsLast = index == Items.Count - 1;
            }
        }
    }
}
