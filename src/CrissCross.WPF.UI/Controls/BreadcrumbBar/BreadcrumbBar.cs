// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows the path to the current view and lets users return to an earlier view in that path.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:BreadcrumbBar x:Name="BreadcrumbBar" /&gt;
/// </code>
/// </example>
[StyleTypedProperty(Property = nameof(ItemContainerStyle), StyleTargetType = typeof(BreadcrumbBarItem))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class BreadcrumbBar : System.Windows.Controls.ItemsControl, IUseHostedNavigation
{
    /// <summary>Property for <see cref="ItemClicked"/>.</summary>
    public static readonly RoutedEvent ItemClickedRoutedEvent = EventManager.RegisterRoutedEvent(
        nameof(ItemClicked),
        RoutingStrategy.Bubble,
        typeof(EventHandler<BreadcrumbBarItemClickedEventArgs>),
        typeof(BreadcrumbBar));

    /// <summary>The offset from the end used to update the item before the current last item.</summary>
    private const int PreviousItemOffset = 2;

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBar"/> class.</summary>
    public BreadcrumbBar()
    {
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<object?>(OnTemplateButtonClick));
        Loaded += (_, e) => OnLoaded(e);
        Unloaded += (_, e) => OnUnloaded(e);
    }

    /// <summary>Occurs when an item is clicked in the <see cref="BreadcrumbBar"/>.</summary>
    public event EventHandler<BreadcrumbBarItemClickedEventArgs> ItemClicked
    {
        add => AddHandler(ItemClickedRoutedEvent, value);
        remove => RemoveHandler(ItemClickedRoutedEvent, value);
    }

    /// <summary>Gets or sets the command to run after <see cref="ItemClicked"/>. The default is no command.</summary>
    /// <remarks>The bar calls the command with the clicked item, then with null. Each call runs only if the command accepts that argument.</remarks>
    [Bindable(true)]
    [Category("Action")]
    [Localizability(LocalizationCategory.NeverLocalize)]
    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Connects the bar to a navigation host and enables navigation when users click a breadcrumb item.</summary>
    /// <param name="hostName">The name registered for the navigation host.</param>
    /// <remarks>Call once per bar. Every call adds a click handler.</remarks>
    public void SetupNavigation(string hostName)
    {
        _hostName = hostName;
        ItemClicked += (_, args) =>
        {
            if (args.Item is not BreadcrumbBarItem item)
            {
                return;
            }

            NavigateTo(item.NavigationType);
        };
    }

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

        this.NavigateToView(
            type,
            new NavigationRequestOptions { HostName = _hostName, Contract = contract, Parameter = parameter, });
    }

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

        if (Items.IsEmpty)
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
        RaiseEvent(new BreadcrumbBarItemClickedEventArgs(ItemClickedRoutedEvent, this, item, index));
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

    /// <summary>Finds the item that navigates to a type.</summary>
    /// <param name="typeName">The navigation type.</param>
    /// <returns>The item, or null when no item navigates to the type.</returns>
    private BreadcrumbBarItem? FindItem(Type typeName)
    {
        foreach (var item in Items)
        {
            if (item is BreadcrumbBarItem navigationItem && navigationItem.NavigationType == typeName)
            {
                return navigationItem;
            }
        }

        return null;
    }

    /// <summary>Trims the path after an existing destination or appends an item for a new destination.</summary>
    /// <param name="typeName">The destination view model type.</param>
    /// <param name="content">The label for a new item, or null to use the type name.</param>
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

    /// <summary>Tracks item containers while the bar is loaded and marks its last item.</summary>
    /// <param name="e">The load notification. The handler does not use it.</param>
    private void OnLoaded(RoutedEventArgs e)
    {
        _ = e;
        ItemContainerGenerator.ItemsChanged += ItemContainerGeneratorOnItemsChanged;
        ItemContainerGenerator.StatusChanged += ItemContainerGeneratorOnStatusChanged;

        UpdateLastContainer();
    }

    /// <summary>Stops listening to the item container generator when the bar unloads.</summary>
    /// <param name="e">The unload notification. The handler does not use it.</param>
    private void OnUnloaded(RoutedEventArgs e)
    {
        _ = e;
        ItemContainerGenerator.ItemsChanged -= ItemContainerGeneratorOnItemsChanged;
        ItemContainerGenerator.StatusChanged -= ItemContainerGeneratorOnStatusChanged;
    }

    /// <summary>Moves the last-item marker to the end of the path after containers are generated.</summary>
    /// <param name="sender">The container generator that raised the event.</param>
    /// <param name="e">The status notification. Read the current status from the generator.</param>
    private void ItemContainerGeneratorOnStatusChanged(object? sender, EventArgs e)
    {
        if (ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
        {
            return;
        }

        if (ItemContainerGenerator.Items.Count <= 1)
        {
            UpdateLastContainer();
            return;
        }

        InteractWithItemContainer(PreviousItemOffset, static item => item.IsLast = false);
        UpdateLastContainer();
    }

    /// <summary>Marks the last remaining item when the generator reports a removal.</summary>
    /// <param name="sender">The container generator that raised the event.</param>
    /// <param name="e">The change notification that identifies the collection action.</param>
    private void ItemContainerGeneratorOnItemsChanged(object sender, ItemsChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Remove)
        {
            return;
        }

        UpdateLastContainer();
    }

    /// <summary>Finds the clicked item's position and passes both to <see cref="OnItemClicked"/>.</summary>
    /// <param name="obj">The item supplied by the clicked button.</param>
    /// <exception cref="ArgumentNullException">The clicked button supplied no item.</exception>
    private void OnTemplateButtonClick(object? obj)
    {
        if (obj is null)
        {
            throw new ArgumentNullException("Item content is null");
        }

        var container = ItemContainerGenerator.ContainerFromItem(obj);
        var index = container is null ? -1 : ItemContainerGenerator.IndexFromContainer(container);

        OnItemClicked(obj, index);
    }

    /// <summary>Runs an action on a generated container if the bar has any items.</summary>
    /// <param name="offsetFromEnd">The position counting back from the end, where 1 is the last item.</param>
    /// <param name="action">The action to run on that container.</param>
    private void InteractWithItemContainer(int offsetFromEnd, Action<BreadcrumbBarItem> action)
    {
        if (ItemContainerGenerator.Items.Count == 0)
        {
            return;
        }

        var item = ItemContainerGenerator.Items[^offsetFromEnd];
        var container = (BreadcrumbBarItem)ItemContainerGenerator.ContainerFromItem(item);

        action.Invoke(container);
    }

    /// <summary>Marks the last item's container when the bar is not empty.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateLastContainer() => InteractWithItemContainer(1, static item => item.IsLast = true);
}
