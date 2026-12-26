// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Describes a navigation item that opens a view or toggles the expanded state of its group.</summary>
#if CRISSCROSS_WINUI
[DebuggerDisplay("NavigationModel: {Name}")]
#else
[DebuggerDisplay("{DebuggerDisplay,nq}")]
#endif
public partial class NavigationModel : RxObject
{
    /// <summary>The destination view model type, or null for an item that does not navigate.</summary>
    private readonly Type? _viewModel;

    /// <summary>The items whose selection or expansion state this item can update.</summary>
    private readonly ICollection<NavigationModel> _navigationModels;

    /// <summary>The service or breadcrumb bar that receives navigation requests.</summary>
    private readonly IUseHostedNavigation _navigationService;

    /// <summary>Stores the name visibility.</summary>
    private Visibility _isNameVisible;

    /// <summary>Stores the selected indicator visibility.</summary>
    private Visibility _isSelectedVisible;

    /// <summary>Stores the expander horizontal alignment.</summary>
    private HorizontalAlignment _isExpanderHorizontalAlignment;

    /// <summary>Stores the expander vertical alignment.</summary>
    private VerticalAlignment _isExpanderVerticalAlignment;

    /// <summary>Gets or sets the label shown for the item and passed to breadcrumb navigation.</summary>
    /// <value>The display name. It starts empty.</value>
    [Reactive]
    private string _name = string.Empty;

    /// <summary>Gets or sets the icon shown for the item, or null when there is no icon.</summary>
    [Reactive]
    private IconElement? _icon;

    /// <summary>Gets or sets a value indicating whether this item controls expansion instead of displaying a regular label.</summary>
    /// <value>True for an expander. If the item also has a destination view model, its command navigates to that destination.</value>
    [Reactive]
    private bool _isExpander;

    /// <summary>Gets or sets a value indicating whether this instance is selected.</summary>
    /// <value>
    ///   <c>true</c> if this instance is selected; otherwise, <c>false</c>.
    /// </value>
    [Reactive]
    private bool _isSelected;

    /// <summary>Gets or sets a value indicating whether the item is expanded. It starts expanded.</summary>
    [Reactive]
    private bool _isExpanded = true;

    /// <summary>Gets or sets the target host name for navigation that does not use a breadcrumb bar.</summary>
    /// <value>The host name. The default is <c>mainWindow</c>.</value>
    [Reactive]
    private string _navigationHost = "mainWindow";

    /// <summary>Gets or sets the item's visibility, including changes made by the navigation filter.</summary>
    [Reactive]
    private Visibility _visibility;

    /// <summary>Gets or sets the optional argument passed to the destination during navigation.</summary>
    [Reactive]
    private object? _parameter;

    /// <summary>Initializes a new instance of the <see cref="NavigationModel" /> class.</summary>
    /// <param name="viewModel">The destination view model type, or null for an item that does not navigate.</param>
    /// <param name="navigationModels">The group of items to update on selection or expansion.</param>
    /// <exception cref="ArgumentNullException">The navigation item group is null.</exception>
    public NavigationModel(Type? viewModel, ICollection<NavigationModel> navigationModels)
        : this(viewModel, navigationModels, null) { }

    /// <summary>Initializes a new instance of the <see cref="NavigationModel"/> class.</summary>
    /// <param name="viewModel">The destination view model type, or null for an item that does not navigate.</param>
    /// <param name="navigationModels">The group of items to update on selection or expansion.</param>
    /// <param name="navigationService">The service to use for navigation. Null uses this item's default routing.</param>
    /// <exception cref="ArgumentNullException">The navigation item group is null.</exception>
    public NavigationModel(
        Type? viewModel,
        ICollection<NavigationModel> navigationModels,
        IUseHostedNavigation? navigationService)
    {
        _viewModel = viewModel;
        _navigationModels = navigationModels ?? throw new ArgumentNullException(nameof(navigationModels));
        _navigationService = navigationService ?? this;
        NavigateCommand = ReactiveCommand.Create(Navigate);
        InitializeObservableProperties();
    }

    /// <summary>Gets the command that navigates to the destination or toggles expansion for an expander with no destination.</summary>
    public ReactiveCommand<Unit, Unit> NavigateCommand { get; }

    /// <summary>Gets the name visibility.</summary>
    public Visibility IsNameVisible
    {
        get => _isNameVisible;
        private set => this.RaiseAndSetIfChanged(ref _isNameVisible, value);
    }

    /// <summary>Gets the selected indicator visibility.</summary>
    public Visibility IsSelectedVisible
    {
        get => _isSelectedVisible;
        private set => this.RaiseAndSetIfChanged(ref _isSelectedVisible, value);
    }

    /// <summary>Gets the expander horizontal alignment.</summary>
    public HorizontalAlignment IsExpanderHorizontalAlignment
    {
        get => _isExpanderHorizontalAlignment;
        private set => this.RaiseAndSetIfChanged(ref _isExpanderHorizontalAlignment, value);
    }

    /// <summary>Gets the expander vertical alignment.</summary>
    public VerticalAlignment IsExpanderVerticalAlignment
    {
        get => _isExpanderVerticalAlignment;
        private set => this.RaiseAndSetIfChanged(ref _isExpanderVerticalAlignment, value);
    }

    /// <summary>Gets the visibility of an unselected indicator.</summary>
#if CRISSCROSS_WINUI
    private static Visibility UnselectedVisibility => Visibility.Collapsed;
#else
    private static Visibility UnselectedVisibility => Visibility.Hidden;
#endif

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif

    /// <summary>Tracks when the item should display its name.</summary>
    /// <returns>A stream that shows the name for expanded regular items. Otherwise, it collapses the name.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<Visibility> ObserveIsNameVisible() =>
        this.WhenAnyValue(
            static x => x.IsExpanded,
            static x => x.IsExpander,
            static (isExpanded, isExpander) => isExpanded && !isExpander ? Visibility.Visible : Visibility.Collapsed);

    /// <summary>Maps selection changes to the selection indicator's visibility.</summary>
    /// <returns>A stream that shows the indicator for a selected item and hides it otherwise.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<Visibility> ObserveIsSelectedVisible() =>
        this.WhenAnyValue(static x => x.IsSelected).Select(static x => x ? Visibility.Visible : UnselectedVisibility);

    /// <summary>Tracks horizontal alignment for expander and regular items.</summary>
    /// <returns>A stream that aligns an expander to the left and stretches a regular item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<HorizontalAlignment> ObserveIsExpanderHorizontalAlignment() =>
        this.WhenAnyValue(static x => x.IsExpander).Select(static x => x ? HorizontalAlignment.Left : HorizontalAlignment.Stretch);

    /// <summary>Tracks vertical alignment for expander and regular items.</summary>
    /// <returns>A stream that aligns an expander to the top and stretches a regular item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<VerticalAlignment> ObserveIsExpanderVerticalAlignment() =>
        this.WhenAnyValue(static x => x.IsExpander).Select(static x => x ? VerticalAlignment.Top : VerticalAlignment.Stretch);

    /// <summary>Connects the derived observable properties for this model.</summary>
    private void InitializeObservableProperties()
    {
        _ = ObserveIsNameVisible().Subscribe(value => IsNameVisible = value).DisposeWith(Disposables);
        _ = ObserveIsSelectedVisible().Subscribe(value => IsSelectedVisible = value).DisposeWith(Disposables);
        _ = ObserveIsExpanderHorizontalAlignment()
            .Subscribe(value => IsExpanderHorizontalAlignment = value)
            .DisposeWith(Disposables);
        _ = ObserveIsExpanderVerticalAlignment()
            .Subscribe(value => IsExpanderVerticalAlignment = value)
            .DisposeWith(Disposables);
    }

    /// <summary>Navigates then marks the destination selected. An expander with no destination toggles each item instead.</summary>
    private void Navigate()
    {
        if (_viewModel is null)
        {
            if (IsExpander)
            {
                foreach (var item in _navigationModels)
                {
                    item.IsExpanded = !item.IsExpanded;
                }
            }

            return;
        }

        foreach (var item in _navigationModels)
        {
            item.IsSelected = false;
        }

        if (_navigationService is BreadcrumbBar breadcrumbBar)
        {
            breadcrumbBar.NavigateTo(_viewModel, null, Parameter, Name);
        }
        else
        {
            var navigationParameter = Parameter;
#if CRISSCROSS_WINUI
            RuntimeTypeNavigation.NavigateTo(
                _navigationService,
                _viewModel,
                new() { HostName = NavigationHost, Parameter = navigationParameter });
#else
            _navigationService.NavigateToView(
                _viewModel,
                new NavigationRequestOptions { HostName = NavigationHost, Parameter = navigationParameter });
#endif
        }

        IsSelected = true;
    }
}
