// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.System;
using Windows.UI.Core;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows the navigation bar, the menu, the current view and the app bar of a <see cref="ModernWindow"/>.</summary>
/// <remarks>A <see cref="ModernWindow"/> creates its own root. Style this type to change how all modern windows look.</remarks>
[TemplatePart(Name = BorderPart, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[TemplatePart(Name = DragAreaPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = BackButtonPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = NavBarPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = LogoPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = AppBarPart, Type = typeof(FrameworkElement))]
[TemplateVisualState(GroupName = "AppBarStates", Name = "AppBarOpen")]
[TemplateVisualState(GroupName = "AppBarStates", Name = "AppBarClosed")]
[TemplateVisualState(GroupName = "ActiveStates", Name = "WindowActive")]
[TemplateVisualState(GroupName = "ActiveStates", Name = "WindowInactive")]
[TemplateVisualState(GroupName = "LogoStates", Name = "LogoVisible")]
[TemplateVisualState(GroupName = "LogoStates", Name = "LogoCollapsed")]
[TemplateVisualState(GroupName = "TitleStates", Name = "TitleVisible")]
[TemplateVisualState(GroupName = "TitleStates", Name = "TitleCollapsed")]
[DebuggerDisplay("ModernWindowChrome: {MainTitle}")]
public partial class ModernWindowChrome : WindowChrome
{
    /// <summary>Property for <see cref="AppBarEnabled"/>.</summary>
    public static readonly DependencyProperty AppBarEnabledProperty = DependencyProperty.Register(
        nameof(AppBarEnabled),
        typeof(bool),
        typeof(ModernWindowChrome),
        new(true, static (d, e) => ((ModernWindowChrome)d).OnAppBarEnabledChanged((bool)e.NewValue)));

    /// <summary>Property for <see cref="AppBarIsSticky"/>.</summary>
    public static readonly DependencyProperty AppBarIsStickyProperty = DependencyProperty.Register(
        nameof(AppBarIsSticky),
        typeof(bool),
        typeof(ModernWindowChrome),
        new(false));

    /// <summary>Property for <see cref="AppBarLeft"/>.</summary>
    public static readonly DependencyProperty AppBarLeftProperty = DependencyProperty.Register(
        nameof(AppBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="AppBarRight"/>.</summary>
    public static readonly DependencyProperty AppBarRightProperty = DependencyProperty.Register(
        nameof(AppBarRight),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="BackgroundContent"/>.</summary>
    public static readonly DependencyProperty BackgroundContentProperty = DependencyProperty.Register(
        nameof(BackgroundContent),
        typeof(object),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="ForegroundContent"/>.</summary>
    public static readonly DependencyProperty ForegroundContentProperty = DependencyProperty.Register(
        nameof(ForegroundContent),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="IsTitleVisible"/>.</summary>
    public static readonly DependencyProperty IsTitleVisibleProperty = DependencyProperty.Register(
        nameof(IsTitleVisible),
        typeof(bool),
        typeof(ModernWindowChrome),
        new(false, static (d, _) => ((ModernWindowChrome)d).UpdateStates()));

    /// <summary>Property for <see cref="LogoData"/>.</summary>
    public static readonly DependencyProperty LogoDataProperty = DependencyProperty.Register(
        nameof(LogoData),
        typeof(Geometry),
        typeof(ModernWindowChrome),
        new(null, static (d, _) => ((ModernWindowChrome)d).UpdateStates()));

    /// <summary>Property for <see cref="Logo"/>.</summary>
    public static readonly DependencyProperty LogoProperty = DependencyProperty.Register(
        nameof(Logo),
        typeof(ImageSource),
        typeof(ModernWindowChrome),
        new(null, static (d, _) => ((ModernWindowChrome)d).UpdateStates()));

    /// <summary>Property for <see cref="MainMenuVisible"/>.</summary>
    public static readonly DependencyProperty MainMenuVisibleProperty = DependencyProperty.Register(
        nameof(MainMenuVisible),
        typeof(Visibility),
        typeof(ModernWindowChrome),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="MainTitleFont"/>.</summary>
    public static readonly DependencyProperty MainTitleFontProperty = DependencyProperty.Register(
        nameof(MainTitleFont),
        typeof(FontFamily),
        typeof(ModernWindowChrome),
        new(new FontFamily("Segoe UI")));

    /// <summary>Property for <see cref="MainTitle"/>.</summary>
    public static readonly DependencyProperty MainTitleProperty = DependencyProperty.Register(
        nameof(MainTitle),
        typeof(string),
        typeof(ModernWindowChrome),
        new("CrissCross"));

    /// <summary>Property for <see cref="MainMenu"/>.</summary>
    public static readonly DependencyProperty MainMenuProperty = DependencyProperty.Register(
        nameof(MainMenu),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="NavBarBackButtonVisible"/>.</summary>
    public static readonly DependencyProperty NavBarBackButtonVisibleProperty = DependencyProperty.Register(
        nameof(NavBarBackButtonVisible),
        typeof(Visibility),
        typeof(ModernWindowChrome),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="NavBarLeft"/>.</summary>
    public static readonly DependencyProperty NavBarLeftProperty = DependencyProperty.Register(
        nameof(NavBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="NavBarLogoVisible"/>.</summary>
    public static readonly DependencyProperty NavBarLogoVisibleProperty = DependencyProperty.Register(
        nameof(NavBarLogoVisible),
        typeof(Visibility),
        typeof(ModernWindowChrome),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="NavBar"/>.</summary>
    public static readonly DependencyProperty NavBarProperty = DependencyProperty.Register(
        nameof(NavBar),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="NavBarVisible"/>.</summary>
    public static readonly DependencyProperty NavBarVisibleProperty = DependencyProperty.Register(
        nameof(NavBarVisible),
        typeof(Visibility),
        typeof(ModernWindowChrome),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="StatusBar"/>.</summary>
    public static readonly DependencyProperty StatusBarProperty = DependencyProperty.Register(
        nameof(StatusBar),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="TitleLogoData"/>.</summary>
    public static readonly DependencyProperty TitleLogoDataProperty = DependencyProperty.Register(
        nameof(TitleLogoData),
        typeof(Geometry),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="TitleLogo"/>.</summary>
    public static readonly DependencyProperty TitleLogoProperty = DependencyProperty.Register(
        nameof(TitleLogo),
        typeof(ImageSource),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="TitleMargin"/>.</summary>
    public static readonly DependencyProperty TitleMarginProperty = DependencyProperty.Register(
        nameof(TitleMargin),
        typeof(Thickness),
        typeof(ModernWindowChrome),
        new(default(Thickness)));

    /// <summary>Property for <see cref="BrowseBack"/>.</summary>
    public static readonly DependencyProperty BrowseBackProperty = DependencyProperty.Register(
        nameof(BrowseBack),
        typeof(ICommand),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>Property for <see cref="NavigationFrame"/>.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(ModernWindowChrome),
        new(null));

    /// <summary>The name of the border around the window in the template.</summary>
    private const string BorderPart = "WindowBorder";

    /// <summary>The name of the area that moves the window in the template.</summary>
    private const string DragAreaPart = "PART_DragArea";

    /// <summary>The name of the back button in the template.</summary>
    private const string BackButtonPart = "BackButton";

    /// <summary>The name of the navigation elements in the template.</summary>
    private const string NavBarPart = "PART_NavBar";

    /// <summary>The name of the top right logo in the template.</summary>
    private const string LogoPart = "PART_Logo";

    /// <summary>The name of the app bar in the template.</summary>
    private const string AppBarPart = "BottomAppBar";

    /// <summary>The space between the logo and the window buttons.</summary>
    private const double LogoSpacing = 5;

    /// <summary>Tells Windows which parts of the drag area receive ordinary input.</summary>
    private TitleBarRegions? _regions;

    /// <summary>The area that moves the window.</summary>
    private FrameworkElement? _dragArea;

    /// <summary>The frame of the window.</summary>
    private AppWindow? _appWindow;

    /// <summary>The app bar.</summary>
    private FrameworkElement? _appBar;

    /// <summary>The logo in the top right corner.</summary>
    private FrameworkElement? _logo;

    /// <summary>Whether the app bar is open.</summary>
    private bool _isAppBarOpen;

    /// <summary>Whether the window is active.</summary>
    private bool _isActive;

    /// <summary>Initializes a new instance of the <see cref="ModernWindowChrome"/> class.</summary>
    public ModernWindowChrome()
    {
        DefaultStyleKey = typeof(ModernWindowChrome);
        NavBar = [];
        StatusBar = [];
        AppBarLeft = [];
        AppBarRight = [];
        NavBarLeft = [];
        ForegroundContent = [];
        MainMenu = [];

        AddHandler(PointerPressedEvent, new PointerEventHandler(OnAnyPointerPressed), true);
        PreviewKeyDown += OnPreviewKeyDown;
        ActualThemeChanged += (_, _) => UpdateCaptionButtons();
        LayoutUpdated += (_, _) => UpdateRegions();
        Loaded += (_, _) => AttachWindow();
        Unloaded += UnloadedEvents.Create<ModernWindowChrome>(static chrome => chrome.DetachWindow());
    }

    /// <summary>Gets or sets the command that navigates back.</summary>
    public ICommand? BrowseBack
    {
        get => (ICommand?)GetValue(BrowseBackProperty);
        set => SetValue(BrowseBackProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the app bar can open.</summary>
    public bool AppBarEnabled
    {
        get => (bool)GetValue(AppBarEnabledProperty);
        set => SetValue(AppBarEnabledProperty, value);
    }

    /// <summary>Gets a value indicating whether the app bar stays open when the user clicks outside it.</summary>
    public bool AppBarIsSticky
    {
        get => (bool)GetValue(AppBarIsStickyProperty);
        internal set => SetValue(AppBarIsStickyProperty, value);
    }

    /// <summary>Gets or sets the elements on the left side of the app bar. They can be 88 high.</summary>
    public ObservableCollection<FrameworkElement> AppBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarLeftProperty);
        set => SetValue(AppBarLeftProperty, value);
    }

    /// <summary>Gets or sets the elements on the right side of the app bar. They can be 88 high.</summary>
    public ObservableCollection<FrameworkElement> AppBarRight
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarRightProperty);
        set => SetValue(AppBarRightProperty, value);
    }

    /// <summary>Gets or sets the content behind everything else in the window.</summary>
    public object? BackgroundContent
    {
        get => GetValue(BackgroundContentProperty);
        set => SetValue(BackgroundContentProperty, value);
    }

    /// <summary>Gets or sets the elements shown in front of the current view.</summary>
    public ObservableCollection<FrameworkElement> ForegroundContent
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(ForegroundContentProperty);
        set => SetValue(ForegroundContentProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the window title is shown at the top.</summary>
    public bool IsTitleVisible
    {
        get => (bool)GetValue(IsTitleVisibleProperty);
        set => SetValue(IsTitleVisibleProperty, value);
    }

    /// <summary>Gets or sets the image of the logo in the top right corner.</summary>
    public ImageSource? Logo
    {
        get => (ImageSource?)GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    /// <summary>Gets or sets the shape of the logo in the top right corner.</summary>
    public Geometry? LogoData
    {
        get => (Geometry?)GetValue(LogoDataProperty);
        set => SetValue(LogoDataProperty, value);
    }

    /// <summary>Gets or sets whether the main menu is shown.</summary>
    public Visibility MainMenuVisible
    {
        get => (Visibility)GetValue(MainMenuVisibleProperty);
        set => SetValue(MainMenuVisibleProperty, value);
    }

    /// <summary>Gets or sets the large title next to the back button.</summary>
    public string MainTitle
    {
        get => (string)GetValue(MainTitleProperty);
        set => SetValue(MainTitleProperty, value);
    }

    /// <summary>Gets or sets the font of the large title.</summary>
    public FontFamily MainTitleFont
    {
        get => (FontFamily)GetValue(MainTitleFontProperty);
        set => SetValue(MainTitleFontProperty, value);
    }

    /// <summary>Gets or sets the elements of the main menu.</summary>
    public ObservableCollection<FrameworkElement> MainMenu
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(MainMenuProperty);
        set => SetValue(MainMenuProperty, value);
    }

    /// <summary>Gets or sets the elements next to the large title.</summary>
    public ObservableCollection<FrameworkElement> NavBar
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(NavBarProperty);
        set => SetValue(NavBarProperty, value);
    }

    /// <summary>Gets or sets whether the back button is shown.</summary>
    public Visibility NavBarBackButtonVisible
    {
        get => (Visibility)GetValue(NavBarBackButtonVisibleProperty);
        set => SetValue(NavBarBackButtonVisibleProperty, value);
    }

    /// <summary>Gets or sets the elements to the left of the current view.</summary>
    public ObservableCollection<FrameworkElement> NavBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(NavBarLeftProperty);
        set => SetValue(NavBarLeftProperty, value);
    }

    /// <summary>Gets or sets whether the logo next to the back button is shown.</summary>
    public Visibility NavBarLogoVisible
    {
        get => (Visibility)GetValue(NavBarLogoVisibleProperty);
        set => SetValue(NavBarLogoVisibleProperty, value);
    }

    /// <summary>Gets or sets whether the back button, the logo, the large title and the navigation elements are shown.</summary>
    public Visibility NavBarVisible
    {
        get => (Visibility)GetValue(NavBarVisibleProperty);
        set => SetValue(NavBarVisibleProperty, value);
    }

    /// <summary>Gets or sets the elements at the top edge of the window.</summary>
    public ObservableCollection<FrameworkElement> StatusBar
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(StatusBarProperty);
        set => SetValue(StatusBarProperty, value);
    }

    /// <summary>Gets or sets the image of the logo next to the back button.</summary>
    public ImageSource? TitleLogo
    {
        get => (ImageSource?)GetValue(TitleLogoProperty);
        set => SetValue(TitleLogoProperty, value);
    }

    /// <summary>Gets or sets the shape of the logo next to the back button. It is drawn upside down, as font glyphs are stored.</summary>
    public Geometry? TitleLogoData
    {
        get => (Geometry?)GetValue(TitleLogoDataProperty);
        set => SetValue(TitleLogoDataProperty, value);
    }

    /// <summary>Gets or sets the space around the large title.</summary>
    public Thickness TitleMargin
    {
        get => (Thickness)GetValue(TitleMarginProperty);
        set => SetValue(TitleMarginProperty, value);
    }

    /// <summary>Gets or sets the host that shows the current view.</summary>
    public ViewModelRoutedViewHost? NavigationFrame
    {
        get => (ViewModelRoutedViewHost?)GetValue(NavigationFrameProperty);
        set => SetValue(NavigationFrameProperty, value);
    }

    /// <summary>Checks whether a point is in an element.</summary>
    /// <param name="point">The point relative to the element.</param>
    /// <param name="width">The width of the element.</param>
    /// <param name="height">The height of the element.</param>
    /// <returns><see langword="true"/> if the point is inside or on the edge.</returns>
    internal static bool IsInside(Point point, double width, double height) =>
        point.X >= 0 && point.Y >= 0 && point.X <= width && point.Y <= height;

    /// <summary>Gets what a click outside the app bar does to it.</summary>
    /// <param name="isOpen">Whether the app bar is open.</param>
    /// <param name="isSticky">Whether the app bar stays open.</param>
    /// <param name="isRightClick">Whether the right button is pressed.</param>
    /// <returns>Whether to open the app bar, or <see langword="null"/> to leave it as it is.</returns>
    internal static bool? GetClickAction(bool isOpen, bool isSticky, bool isRightClick)
    {
        if (isRightClick)
        {
            return isOpen ? null : true;
        }

        return isOpen && !isSticky ? false : null;
    }

    /// <summary>Opens the app bar if it is enabled.</summary>
    /// <param name="isSticky">Whether to keep it open when the user clicks outside it.</param>
    internal void ShowAppBar(bool isSticky)
    {
        if (!AppBarEnabled)
        {
            HideAppBar();
            return;
        }

        AppBarIsSticky = isSticky;
        SetAppBarOpen(true);
    }

    /// <summary>Closes the app bar.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HideAppBar() => SetAppBarOpen(false);

    /// <summary>Shows whether the window is active.</summary>
    /// <param name="isActive">Whether the window is active.</param>
    internal void SetActive(bool isActive)
    {
        _isActive = isActive;
        UpdateStates();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (GetTemplateChild(BorderPart) is Microsoft.UI.Xaml.Controls.Border border
            && border.Resources.TryGetValue("BackgroundAnimation", out var animation))
        {
            (animation as Storyboard)?.Begin();
        }

        _dragArea = GetTemplateChild(DragAreaPart) as FrameworkElement;
        _logo = GetTemplateChild(LogoPart) as FrameworkElement;
        _appBar = GetTemplateChild(AppBarPart) as FrameworkElement;
        UpdateStates();
        if (!_isAppBarOpen)
        {
            return;
        }

        _ = VisualStateManager.GoToState(this, "AppBarOpen", false);
    }

    /// <summary>Closes the app bar when it is turned off.</summary>
    /// <param name="isEnabled">Whether the app bar can open.</param>
    private void OnAppBarEnabledChanged(bool isEnabled)
    {
        if (isEnabled)
        {
            return;
        }

        HideAppBar();
    }

    /// <summary>Opens or closes the app bar.</summary>
    /// <param name="isOpen">Whether to open it.</param>
    private void SetAppBarOpen(bool isOpen)
    {
        if (_isAppBarOpen == isOpen)
        {
            return;
        }

        _isAppBarOpen = isOpen;
        _ = VisualStateManager.GoToState(this, isOpen ? "AppBarOpen" : "AppBarClosed", true);
    }

    /// <summary>Shows or hides the parts that depend on properties.</summary>
    private void UpdateStates()
    {
        var hasLogo = Logo is not null || LogoData is not null;
        _ = VisualStateManager.GoToState(this, _isActive ? "WindowActive" : "WindowInactive", false);
        _ = VisualStateManager.GoToState(this, hasLogo ? "LogoVisible" : "LogoCollapsed", false);
        _ = VisualStateManager.GoToState(this, IsTitleVisible ? "TitleVisible" : "TitleCollapsed", false);
    }

    /// <summary>Extends the content over the title bar of the window that shows the control.</summary>
    private void AttachWindow()
    {
        DetachWindow();
        if (_dragArea is null || WindowLocator.GetAppWindow(this) is not { } appWindow)
        {
            return;
        }

        _appWindow = appWindow;
        if (WindowLocator.GetWindow(this) is { } window)
        {
            window.ExtendsContentIntoTitleBar = true;
            window.SetTitleBar(_dragArea);
        }

        _regions = new(_dragArea, null);
        _regions.Attach(appWindow);
        UpdateCaptionButtons();
        UpdateRegions();
    }

    /// <summary>Stops following the window.</summary>
    private void DetachWindow()
    {
        _regions?.Detach();
        _regions = null;
        _appWindow = null;
    }

    /// <summary>Draws the window buttons in the colors of the theme.</summary>
    private void UpdateCaptionButtons()
    {
        if (_appWindow?.TitleBar is not { } titleBar)
        {
            return;
        }

        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        titleBar.ButtonForegroundColor = ActualTheme == ElementTheme.Light ? Colors.Black : Colors.White;
    }

    /// <summary>Keeps the controls in the drag area usable, and the logo next to the window buttons.</summary>
    private void UpdateRegions()
    {
        if (_regions is null || _appWindow is null || XamlRoot is not { } root)
        {
            return;
        }

        _regions.Begin();
        _regions.AddInteractive(GetTemplateChild(BackButtonPart) as FrameworkElement);
        _regions.AddInteractive(GetTemplateChild(NavBarPart) as FrameworkElement);
        _regions.Commit(false);

        // A closed window has no title bar, but the control can still get a layout pass.
        if (_logo is null || _appWindow.TitleBar is not { } titleBar)
        {
            return;
        }

        var margin = new Thickness(0, 0, (titleBar.RightInset / root.RasterizationScale) + LogoSpacing, 0);
        if (_logo.Margin == margin)
        {
            return;
        }

        _logo.Margin = margin;
    }

    /// <summary>Opens the app bar on a right click outside it. Other clicks outside it close it unless it is sticky.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The pointer data.</param>
    private void OnAnyPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (_isAppBarOpen
            && _appBar is { } bar
            && IsInside(e.GetCurrentPoint(bar).Position, bar.ActualWidth, bar.ActualHeight))
        {
            return;
        }

        var isRightClick = e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.RightButtonPressed;
        switch (GetClickAction(_isAppBarOpen, AppBarIsSticky, isRightClick))
        {
            case true:
            {
                ShowAppBar(false);
                break;
            }

            case false:
            {
                HideAppBar();
                break;
            }

            default:
            {
                break;
            }
        }
    }

    /// <summary>Opens the app bar, or closes it unless it is sticky, when the user presses Windows and Z.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The key data.</param>
    private void OnPreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Z || (!IsDown(VirtualKey.LeftWindows) && !IsDown(VirtualKey.RightWindows)))
        {
            return;
        }

        if (!_isAppBarOpen)
        {
            ShowAppBar(false);
            return;
        }

        if (AppBarIsSticky)
        {
            return;
        }

        HideAppBar();

        static bool IsDown(VirtualKey key) =>
            (InputKeyboardSource.GetKeyStateForCurrentThread(key) & CoreVirtualKeyStates.Down) != 0;
    }
}
