// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Gallery.Views;
using ReactiveUI.SourceGenerators;
using Splat;

namespace CrissCross.WPF.UI.Gallery.ViewModels;

/// <summary>Represents the view model for the gallery's main window, including its title, navigation list and view registrations.</summary>
/// <seealso cref="CrissCross.RxObject" />
[System.Diagnostics.DebuggerDisplay("MainWindowViewModel: {ApplicationTitle}")]
public partial class MainWindowViewModel : RxObject
{
    /// <summary>Saves the main window's size, position and state so that they can be kept between runs.</summary>
    private readonly Tracker? _tracker;

    /// <summary>Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// It sets up window tracking, builds the navigation list, registers the gallery views and completes the service locator setup.</summary>
    public MainWindowViewModel()
    {
        _tracker = new();
        SetupTracker();
        NavigationModels = [];
        NavigationModels.AddRange([
            CreateNavigationModel(null, null, SymbolRegular.LineHorizontal320, isExpander: true),
            CreateNavigationModel(typeof(MainViewModel), "Main", SymbolRegular.Home20, isSelected: true),
            CreateNavigationModel(typeof(AllControlsViewModel), "All Controls", SymbolRegular.ControlButton20),
            CreateNavigationModel(typeof(ControlCatalogViewModel), "Control Catalog", SymbolRegular.AppFolder20),
            CreateNavigationModel(typeof(InputControlsViewModel), "Input", SymbolRegular.Keyboard20),
            CreateNavigationModel(typeof(DateTimeControlsViewModel), "Date / Time", SymbolRegular.CalendarLtr20),
            CreateNavigationModel(typeof(MediaControlsViewModel), "Media", SymbolRegular.Image20),
            CreateNavigationModel(typeof(ColorControlsViewModel), "Color", SymbolRegular.Color24),
            CreateNavigationModel(typeof(IndicatorsViewModel), "Indicators", SymbolRegular.Gauge20),
            CreateNavigationModel(typeof(NavigationControlsViewModel), "Navigation", SymbolRegular.Navigation20),
            CreateNavigationModel(typeof(ContainerControlsViewModel), "Containers", SymbolRegular.AppFolder20),
            CreateNavigationModel(
                typeof(FeaturePlaygroundViewModel),
                "Feature Playground",
                SymbolRegular.ControlButton20),
            CreateNavigationModel(typeof(TreeViewViewModel), "TreeViews", SymbolRegular.DataTreemap20),]);

        RegisterBasicViews();
        RegisterCategoryViews();

        AppLocator.CurrentMutable.SetupComplete();
    }

    /// <summary>Gets or sets the application title. The default is "CrissCross UI Gallery".</summary>
    [Reactive]
    public partial string ApplicationTitle { get; set; } = "CrissCross UI Gallery";

    /// <summary>Gets the entries shown in the main window's navigation list.</summary>
    /// <value>
    /// The entries in display order. The first entry is the expander, and the "Main" page entry is selected at first.
    /// </value>
    public List<NavigationModel> NavigationModels { get; }

    /// <summary>Registers the main, catalog and single-control demo pages with the service locator.</summary>
    private static void RegisterBasicViews()
    {
        Register<MainViewModel, MainView>();
        Register<AllControlsViewModel, AllControlsView>();
        Register<ControlCatalogViewModel, ControlCatalogView>();
        Register<AppBarButtonViewModel, AppBarButtonView>();
        Register<BBCodeBlockViewModel, BBCodeBlockView>();
        Register<ButtonsViewModel, ButtonsView>();
        Register<CheckBoxViewModel, CheckBoxView>();
        Register<ComboBoxViewModel, ComboBoxView>();
        Register<DatePickerViewModel, DatePickerView>();
        Register<ImageViewModel, ImageView>();
        Register<NumericPushButtonViewModel, NumericPushButtonView>();
        Register<PasswordBoxViewModel, PasswordBoxView>();
        Register<RadioButtonViewModel, RadioButtonView>();
        Register<SliderViewModel, SliderView>();
        Register<TextBlockViewModel, TextBlockView>();
        Register<TextBoxViewModel, TextBoxView>();
        Register<ToggleButtonViewModel, ToggleButtonView>();
        Register<ColorPickersViewModel, ColorPickersView>();
    }

    /// <summary>Registers the grouped control, feature playground and tree view demo pages with the service locator.</summary>
    private static void RegisterCategoryViews()
    {
        Register<InputControlsViewModel, InputControlsView>();
        Register<DateTimeControlsViewModel, DateTimeControlsView>();
        Register<MediaControlsViewModel, MediaControlsView>();
        Register<IndicatorsViewModel, IndicatorsView>();
        Register<NavigationControlsViewModel, NavigationControlsView>();
        Register<ContainerControlsViewModel, ContainerControlsView>();
        Register<ColorControlsViewModel, ColorControlsView>();
        Register<FeaturePlaygroundViewModel, FeaturePlaygroundView>();
        Register<TreeViewViewModel, TreeViewView>();
    }

    /// <summary>Registers one view model and its view with the service locator.</summary>
    /// <typeparam name="TViewModel">The view model type. It is registered as a single shared instance that is created on first use.</typeparam>
    /// <typeparam name="TView">The view type for <typeparamref name="TViewModel"/>. A new view is created each time one is requested.</typeparam>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Register<TViewModel, TView>()
        where TViewModel : class, IRxObject, new()
        where TView : class, IViewFor<TViewModel>, new() =>
        AppLocator
            .CurrentMutable.RegisterLazySingletonAnd(static () => new TViewModel())
            .Register<IViewFor<TViewModel>>(static () => new TView());

    /// <summary>Creates an entry for the main window's navigation list.</summary>
    /// <param name="viewModelType">The view model type of the page to open, or <see langword="null"/> if the entry opens no page.</param>
    /// <param name="name">The label of the entry. A <see langword="null"/> value gives an empty label.</param>
    /// <param name="symbol">The symbol used as the entry's icon.</param>
    /// <param name="isSelected"><see langword="true"/> if the entry is selected at first; the default is <see langword="false"/>.</param>
    /// <param name="isExpander"><see langword="true"/> if the entry is an expander; the default is <see langword="false"/>.</param>
    /// <returns>The new entry. This method does not add it to <see cref="NavigationModels"/>.</returns>
    private NavigationModel CreateNavigationModel(
        Type? viewModelType,
        string? name,
        SymbolRegular symbol,
        bool isSelected = false,
        bool isExpander = false) =>
        new(viewModelType, NavigationModels, MainWindow.Navigation) { Name = name ?? string.Empty, Icon = new SymbolIcon(symbol), IsSelected = isSelected, IsExpander = isExpander };

    /// <summary>Registers the window tracker and sets it to save the main window's height, width, position and state when the window closes.</summary>
    private void SetupTracker()
    {
        AppLocator.CurrentMutable.RegisterConstant(_tracker);
        _tracker
            ?.Configure(new TrackingRequest<MainWindow>())
            .Id(
                static w => w.Name,
                $"[Width={SystemParameters.VirtualScreenWidth},Height{SystemParameters.VirtualScreenHeight}]")
            .Property(static w => w.Height)
            .Property(static w => w.Width)
            .Property(static w => w.Left)
            .Property(static w => w.Top)
            .Property(static w => w.WindowState)
            .PersistOn(static w => nameof(w.Closing))
            .StopTrackingOn(static w => nameof(w.Closing));
    }
}
