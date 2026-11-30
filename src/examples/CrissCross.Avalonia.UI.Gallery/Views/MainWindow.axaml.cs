// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using Avalonia.Media;
using CrissCross.Avalonia.UI.Gallery.ViewModels;
using ReactiveUI;

namespace CrissCross.Avalonia.UI.Gallery.Views;

/// <summary>The main window of the gallery application, with a navigation menu on the left and the selected page beside it.</summary>
[System.Diagnostics.DebuggerDisplay("MainWindow: {ToString(),nq}")]
public partial class MainWindow : NavigationWindow<MainViewModel>
{
    /// <summary>The base name of the navigation host, which is the area that shows the pages.</summary>
    private const string NavHostName = "mainNavHost";

    /// <summary>Width of the navigation pane.</summary>
    private const double NavigationPaneWidth = 250;

    /// <summary>Large title font size.</summary>
    private const double TitleFontSize = 24;

    /// <summary>Navigation section header font size.</summary>
    private const double NavigationHeaderFontSize = 16;

    /// <summary>Large horizontal padding for title and buttons.</summary>
    private const double LargeHorizontalSpacing = 16;

    /// <summary>Medium spacing used by the navigation layout.</summary>
    private const double MediumSpacing = 8;

    /// <summary>Small spacing used by compact navigation buttons.</summary>
    private const double SmallSpacing = 4;

    /// <summary>Right border thickness for the navigation pane.</summary>
    private const double NavigationBorderThickness = 1;

    /// <summary>Title bar vertical padding.</summary>
    private const double TitleVerticalPadding = 12;

    /// <summary>Initializes a new instance of the <see cref="MainWindow"/> class with a unique navigation host name.</summary>
    public MainWindow()
    {
        // Set the window name for navigation registration BEFORE InitializeComponent
        Name = NavHostName;
        HostName = $"{NavHostName}_{Guid.NewGuid():N}";

        InitializeComponent();

        if (NavigationFrame is not null)
        {
            NavigationFrame.Name = NavHostName;
            NavigationFrame.HostName = HostName;
            this.SetMainNavigationHost(NavigationFrame);
        }

        // Set the DataContext to the MainViewModel
        ViewModel = new() { NavigationHostName = HostName };
        DataContext = ViewModel;
    }

    /// <inheritdoc/>
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        _ = this.WhenSetup()
            .Where(static x => x)
            .Take(1)
            .Subscribe(OnSetupCompleted);
    }

    /// <summary>Registers the content presenter. If the main presenter is empty, it first builds the title bar, navigation menu and page area.</summary>
    /// <param name="presenter">The content presenter to register. A null value is rejected.</param>
    /// <returns><see langword="false"/> if <paramref name="presenter"/> is null; otherwise, the result of the base registration.</returns>
    protected override bool RegisterContentPresenter(ContentPresenter presenter)
    {
        if (presenter is null)
        {
            return false;
        }

        // Create custom layout with navigation menu and navigation frame
        if (presenter.Name == "PART_ContentPresenter" && presenter.Content is null)
        {
            if (NavigationFrame is not null)
            {
                NavigationFrame.Name = NavHostName;
                NavigationFrame.HostName = NavHostName;
                this.SetMainNavigationHost(NavigationFrame);
            }

            // Create the main layout grid using CrissCross Grid
            var mainGrid = new UI.Controls.Grid();
            mainGrid.RowDefinitions.Add(new(GridLength.Auto));
            mainGrid.RowDefinitions.Add(new(GridLength.Star));

            // Title Bar using CrissCross Border
            var titleBorder = new UI.Controls.Border { Padding = new(LargeHorizontalSpacing, TitleVerticalPadding) };
            titleBorder.Classes.Add("gallery-title");
            var titleText = new UI.Controls.TextBlock { Text = "CrissCross Avalonia UI Gallery", FontSize = TitleFontSize, FontWeight = FontWeight.Bold };
            titleText.Classes.Add("gallery-shell-text");
            var titleGrid = new UI.Controls.Grid { ColumnDefinitions = new("*,Auto") };
            titleGrid.Children.Add(titleText);
            var newWindowButton = new UI.Controls.Button { Content = "New window", Command = ReactiveCommand.Create(static () => new MainWindow().Show()) };
            Grid.SetColumn(newWindowButton, 1);
            titleGrid.Children.Add(newWindowButton);
            titleBorder.Child = titleGrid;
            mainGrid.Children.Add(titleBorder);
            Grid.SetRow(titleBorder, 0);

            // Content area grid (navigation menu + content) using CrissCross Grid
            var contentGrid = new UI.Controls.Grid();
            contentGrid.ColumnDefinitions.Add(new(new(NavigationPaneWidth)));
            contentGrid.ColumnDefinitions.Add(new(GridLength.Star));
            mainGrid.Children.Add(contentGrid);
            Grid.SetRow(contentGrid, 1);

            var navBorder = CreateNavigationBorder();
            contentGrid.Children.Add(navBorder);
            Grid.SetColumn(navBorder, 0);

            // Content Display Area with NavigationFrame from base class using CrissCross Border
            var contentBorder = new UI.Controls.Border { Padding = new(0), Child = NavigationFrame };
            contentBorder.Classes.Add("gallery-content");
            contentGrid.Children.Add(contentBorder);
            Grid.SetColumn(contentBorder, 1);

            presenter.Content = mainGrid;
        }

        return base.RegisterContentPresenter(presenter);
    }

    /// <summary>Creates the gallery navigation pane.</summary>
    /// <returns>The navigation pane border.</returns>
    private static UI.Controls.Border CreateNavigationBorder()
    {
        var navStack = new UI.Controls.StackPanel { Margin = new(MediumSpacing) };
        var navHeader = new UI.Controls.TextBlock { Text = "Control Categories" };
        navHeader.FontSize = NavigationHeaderFontSize;
        navHeader.FontWeight = FontWeight.Bold;
        navHeader.Margin = new(MediumSpacing, MediumSpacing, MediumSpacing, LargeHorizontalSpacing);
        navHeader.Classes.Add("gallery-shell-text");
        navStack.Children.Add(navHeader);
        AddNavigationButton(navStack, "🏠 Home", static model => model.GotoHome);
        navStack.Children.Add(
            CreateNavigationExpander(
                "Basic Controls",
                includeTopMargin: true,
                [("Button", static model => model.GotoButtons), ("CheckBox", static model => model.GotoCheckBox), ("RadioButton", static model => model.GotoRadioButton)]));
        navStack.Children.Add(
            CreateNavigationExpander(
                "Input Controls",
                includeTopMargin: false,
                [("TextBox", static model => model.GotoInput), ("ComboBox", static model => model.GotoComboBox), ("Slider", static model => model.GotoSlider)]));
        navStack.Children.Add(
            CreateNavigationExpander("Date & Time", includeTopMargin: false, [("DatePicker", static model => model.GotoDatePicker)]));
        navStack.Children.Add(
            CreateNavigationExpander("Color Controls", includeTopMargin: false, [("ColorPicker", static model => model.GotoColorPicker)]));
        navStack.Children.Add(
            CreateNavigationExpander("Progress", includeTopMargin: false, [("ProgressBar", static model => model.GotoProgress)]));
        AddNavigationButton(navStack, "BBCodeBlock", static model => model.GotoBBCodeBlock);
        AddNavigationButton(navStack, "Workflow & Feedback", static model => model.GotoWorkflow);
        AddNavigationButton(navStack, "Industrial Controls", static model => model.GotoIndustrial);
        AddNavigationButton(navStack, "Control & Host Catalog", static model => model.GotoControlCatalog);
        AddNavigationButton(navStack, "✨ Reactive Feature Playground", static model => model.GotoFeaturePlayground);

        var border = new UI.Controls.Border { BorderThickness = new(0, 0, NavigationBorderThickness, 0), Child = new ScrollViewer { Content = navStack } };
        border.Classes.Add("gallery-navigation");
        return border;
    }

    /// <summary>Creates a navigation category and its bound navigation buttons.</summary>
    /// <param name="header">The category header.</param>
    /// <param name="includeTopMargin">Whether to include spacing above the category.</param>
    /// <param name="items">The button labels and their commands on the view model.</param>
    /// <returns>The configured navigation expander.</returns>
    private static UI.Controls.Expander CreateNavigationExpander(
        string header,
        bool includeTopMargin,
        (string Content, Func<MainViewModel, ICommand> SelectCommand)[] items)
    {
        var stack = new UI.Controls.StackPanel { Margin = new(LargeHorizontalSpacing, MediumSpacing, 0, MediumSpacing) };
        foreach (var item in items)
        {
            AddNavigationButton(stack, item.Content, item.SelectCommand);
        }

        return new() { Header = header, IsExpanded = true, Margin = new(0, includeTopMargin ? MediumSpacing : 0, 0, MediumSpacing), Content = stack };
    }

    /// <summary>Adds a navigation button that follows the panel's view model.</summary>
    /// <param name="stack">The panel that receives the button.</param>
    /// <param name="content">The button text.</param>
    /// <param name="selectCommand">Selects the command to run from the current view model.</param>
    private static void AddNavigationButton(UI.Controls.StackPanel stack, string content, Func<MainViewModel, ICommand> selectCommand)
    {
        var button = new UI.Controls.Button { Content = content };
        button.Margin = new(0, SmallSpacing);
        button.HorizontalAlignment = HorizontalAlignment.Stretch;
        button.HorizontalContentAlignment = HorizontalAlignment.Left;
        button.Padding = new(TitleVerticalPadding, MediumSpacing);
        var commands = button.GetObservable(StyledElement.DataContextProperty)
            .Select(context => context is MainViewModel model ? selectCommand(model) : null);
        _ = button.Bind(Button.CommandProperty, commands);
        stack.Children.Add(button);
    }

    /// <summary>Navigates to the home page when the gallery setup pipeline completes.</summary>
    /// <param name="isSetup">Whether the navigation system has finished setup.</param>
    private void OnSetupCompleted(bool isSetup)
    {
        if (!isSetup)
        {
            return;
        }

        this.NavigateToView(new NavigationKeyRequest<HomePageViewModel>());
    }
}
