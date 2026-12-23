// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Designer;
#else
using CrissCross.WinUI.UI.Designer;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws the title bar of a window: an icon, a title, extra content and the window buttons.</summary>
/// <remarks>
/// The title bar replaces the one that Windows draws. Users can drag the window by it, except by the buttons and by the
/// elements in <see cref="Header"/>, <see cref="TitleContent"/> and <see cref="Content"/>.
/// </remarks>
[TemplatePart(Name = ElementIcon, Type = typeof(ContentPresenter))]
[TemplatePart(Name = ElementTitleStackPanel, Type = typeof(FrameworkElement))]
[TemplatePart(Name = ElementHelpButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementMinimizeButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementMaximizeButton, Type = typeof(TitleBarButton))]
[TemplatePart(Name = ElementCloseButton, Type = typeof(TitleBarButton))]
[DebuggerDisplay("TitleBar: {Title}")]
public partial class TitleBar : Control, IThemeControl
{
    /// <summary>Property for <see cref="ApplicationTheme"/>.</summary>
    public static readonly DependencyProperty ApplicationThemeProperty = DependencyProperty.Register(
        nameof(ApplicationTheme),
        typeof(ApplicationTheme),
        typeof(TitleBar),
        new(ApplicationTheme.Unknown));

    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(TitleBar),
        new(null, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(TitleBar),
        new(null));

    /// <summary>Property for <see cref="TitleContent"/>.</summary>
    public static readonly DependencyProperty TitleContentProperty = DependencyProperty.Register(
        nameof(TitleContent),
        typeof(object),
        typeof(TitleBar),
        new(null, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="ButtonsForeground"/>.</summary>
    public static readonly DependencyProperty ButtonsForegroundProperty = DependencyProperty.Register(
        nameof(ButtonsForeground),
        typeof(Brush),
        typeof(TitleBar),
        new(null));

    /// <summary>Property for <see cref="ButtonsBackground"/>.</summary>
    public static readonly DependencyProperty ButtonsBackgroundProperty = DependencyProperty.Register(
        nameof(ButtonsBackground),
        typeof(Brush),
        typeof(TitleBar),
        new(null));

    /// <summary>Property for <see cref="IsMaximized"/>.</summary>
    public static readonly DependencyProperty IsMaximizedProperty = DependencyProperty.Register(
        nameof(IsMaximized),
        typeof(bool),
        typeof(TitleBar),
        new(false, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="ForceShutdown"/>.</summary>
    public static readonly DependencyProperty ForceShutdownProperty = DependencyProperty.Register(
        nameof(ForceShutdown),
        typeof(bool),
        typeof(TitleBar),
        new(false));

    /// <summary>Property for <see cref="ShowMaximize"/>.</summary>
    public static readonly DependencyProperty ShowMaximizeProperty = DependencyProperty.Register(
        nameof(ShowMaximize),
        typeof(bool),
        typeof(TitleBar),
        new(true, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="ShowMinimize"/>.</summary>
    public static readonly DependencyProperty ShowMinimizeProperty = DependencyProperty.Register(
        nameof(ShowMinimize),
        typeof(bool),
        typeof(TitleBar),
        new(true, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="ShowHelp"/>.</summary>
    public static readonly DependencyProperty ShowHelpProperty = DependencyProperty.Register(
        nameof(ShowHelp),
        typeof(bool),
        typeof(TitleBar),
        new(false, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="ShowClose"/>.</summary>
    public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
        nameof(ShowClose),
        typeof(bool),
        typeof(TitleBar),
        new(true, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="CanMaximize"/>.</summary>
    public static readonly DependencyProperty CanMaximizeProperty = DependencyProperty.Register(
        nameof(CanMaximize),
        typeof(bool),
        typeof(TitleBar),
        new(true));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(TitleBar),
        new(null, static (d, _) => ((TitleBar)d).UpdateParts()));

    /// <summary>Property for <see cref="Content"/>.</summary>
    public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
        nameof(Content),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(TitleBar),
        new(null));

    /// <summary>Property for <see cref="CloseWindowByDoubleClickOnIcon"/>.</summary>
    public static readonly DependencyProperty CloseWindowByDoubleClickOnIconProperty = DependencyProperty.Register(
        nameof(CloseWindowByDoubleClickOnIcon),
        typeof(bool),
        typeof(TitleBar),
        new(false));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(TitleBar),
        new(null));

    /// <summary>The template part that shows the icon.</summary>
    private const string ElementIcon = "PART_Icon";

    /// <summary>The template part around the icon and the title.</summary>
    private const string ElementTitleStackPanel = "TitleStackPanel";

    /// <summary>The template part of the help button.</summary>
    private const string ElementHelpButton = "PART_HelpButton";

    /// <summary>The template part of the minimize button.</summary>
    private const string ElementMinimizeButton = "PART_MinimizeButton";

    /// <summary>The template part of the button that maximizes and restores.</summary>
    private const string ElementMaximizeButton = "PART_MaximizeButton";

    /// <summary>The template part of the close button.</summary>
    private const string ElementCloseButton = "PART_CloseButton";

    /// <summary>The window that shows this title bar.</summary>
    private Microsoft.UI.Xaml.Window? _window;

    /// <summary>The frame of the window.</summary>
    private AppWindow? _appWindow;

    /// <summary>Shows the icon.</summary>
    private FrameworkElement? _icon;

    /// <summary>Holds the icon and the title.</summary>
    private FrameworkElement? _titlePanel;

    /// <summary>The help button.</summary>
    private TitleBarButton? _helpButton;

    /// <summary>The minimize button.</summary>
    private TitleBarButton? _minimizeButton;

    /// <summary>The button that maximizes and restores.</summary>
    private TitleBarButton? _maximizeButton;

    /// <summary>The close button.</summary>
    private TitleBarButton? _closeButton;

    /// <summary>Initializes a new instance of the <see cref="TitleBar"/> class.</summary>
    public TitleBar()
    {
        DefaultStyleKey = typeof(TitleBar);
        Content = [];
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<TitleBarButtonType>(OnTemplateButtonClick));
        Loaded += (_, args) => OnLoaded(args);
        Unloaded += UnloadedEvents.Create<TitleBar>(static titleBar => titleBar.Detach());
        LayoutUpdated += (_, _) => UpdateRegions();
        RightTapped += OnRightTapped;
    }

    /// <summary>Occurs when the close button is clicked, before the window closes.</summary>
    public event EventHandler<RoutedEventArgs>? CloseClicked;

    /// <summary>Occurs when the maximize or restore button is clicked.</summary>
    public event EventHandler<RoutedEventArgs>? MaximizeClicked;

    /// <summary>Occurs when the minimize button is clicked, before the window is minimized.</summary>
    public event EventHandler<RoutedEventArgs>? MinimizeClicked;

    /// <summary>Occurs when the help button is clicked.</summary>
    public event EventHandler<RoutedEventArgs>? HelpClicked;

    /// <inheritdoc />
    public ApplicationTheme ApplicationTheme
    {
        get => (ApplicationTheme)GetValue(ApplicationThemeProperty);
        set => SetValue(ApplicationThemeProperty, value);
    }

    /// <summary>Gets or sets the title displayed on the left.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the content displayed next to the window buttons.</summary>
    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the content displayed between the icon and the title.</summary>
    public object TitleContent
    {
        get => GetValue(TitleContentProperty);
        set => SetValue(TitleContentProperty, value);
    }

    /// <summary>Gets or sets the foreground of the window buttons.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush ButtonsForeground
    {
        get => (Brush)GetValue(ButtonsForegroundProperty);
        set => SetValue(ButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets the background of a window button while the pointer is over it.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush ButtonsBackground
    {
        get => (Brush)GetValue(ButtonsBackgroundProperty);
        set => SetValue(ButtonsBackgroundProperty, value);
    }

    /// <summary>Gets a value indicating whether the window is maximized.</summary>
    public bool IsMaximized
    {
        get => (bool)GetValue(IsMaximizedProperty);
        internal set => SetValue(IsMaximizedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the close button exits the application.</summary>
    public bool ForceShutdown
    {
        get => (bool)GetValue(ForceShutdownProperty);
        set => SetValue(ForceShutdownProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to show the maximize button.</summary>
    public bool ShowMaximize
    {
        get => (bool)GetValue(ShowMaximizeProperty);
        set => SetValue(ShowMaximizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to show the minimize button.</summary>
    public bool ShowMinimize
    {
        get => (bool)GetValue(ShowMinimizeProperty);
        set => SetValue(ShowMinimizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to show the help button.</summary>
    public bool ShowHelp
    {
        get => (bool)GetValue(ShowHelpProperty);
        set => SetValue(ShowHelpProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to show the close button.</summary>
    public bool ShowClose
    {
        get => (bool)GetValue(ShowCloseProperty);
        set => SetValue(ShowCloseProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the maximize button changes the window.</summary>
    /// <remarks>If it is <see langword="false"/>, <see cref="MaximizeActionOverride"/> does not run either.</remarks>
    public bool CanMaximize
    {
        get => (bool)GetValue(CanMaximizeProperty);
        set => SetValue(CanMaximizeProperty, value);
    }

    /// <summary>Gets or sets the icon displayed on the left.</summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the elements displayed after the title.</summary>
    public ObservableCollection<FrameworkElement> Content
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether a double click on the icon closes the window.</summary>
    /// <remarks>If it is <see langword="true"/>, a single click on the icon opens the system menu.</remarks>
    public bool CloseWindowByDoubleClickOnIcon
    {
        get => (bool)GetValue(CloseWindowByDoubleClickOnIconProperty);
        set => SetValue(CloseWindowByDoubleClickOnIconProperty, value);
    }

    /// <summary>Gets the command that the window buttons run with their <see cref="TitleBarButtonType"/>.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets the action that replaces maximizing and restoring the window.</summary>
    public Action<TitleBar, Microsoft.UI.Xaml.Window>? MaximizeActionOverride { get; set; }

    /// <summary>Gets or sets the action that replaces minimizing the window.</summary>
    public Action<TitleBar, Microsoft.UI.Xaml.Window>? MinimizeActionOverride { get; set; }

    /// <summary>Gets the areas of the title bar that Windows handles.</summary>
    private TitleBarRegions Regions => field ??= new(this, OnMaximizeRegionClick);

    /// <summary>Gets a value indicating whether Windows may handle the maximize button, which then offers snap layouts.</summary>
    private bool UsesNativeMaximize => ShowMaximize && CanMaximize && MaximizeActionOverride is null;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _icon = GetTemplateChild(ElementIcon) as FrameworkElement;
        _titlePanel = GetTemplateChild(ElementTitleStackPanel) as FrameworkElement;
        ReplaceButton(ref _helpButton, ElementHelpButton);
        ReplaceButton(ref _minimizeButton, ElementMinimizeButton);
        ReplaceButton(ref _maximizeButton, ElementMaximizeButton);
        ReplaceButton(ref _closeButton, ElementCloseButton);
        UpdateParts();
    }

    /// <summary>Connects the title bar to its window.</summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnLoaded(RoutedEventArgs e)
    {
        if (DesignerHelper.IsInDesignMode)
        {
            return;
        }

        Detach();
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        ApplicationThemeManager.Changed += OnThemeChanged;

        _window = WindowLocator.GetWindow(this);
        _appWindow = WindowLocator.GetAppWindow(this);
        if (_appWindow is null)
        {
            return;
        }

        if (_window is not null)
        {
            _window.ExtendsContentIntoTitleBar = true;
            _window.SetTitleBar(this);
        }
        else
        {
            _appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
        }

        _appWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Collapsed;
        _appWindow.Changed += OnWindowChanged;
        IsMaximized = WindowLocator.IsMaximized(_appWindow);
        Regions.Attach(_appWindow);
        UpdateRegions();
    }

    /// <summary>Runs when the application theme changes.</summary>
    /// <param name="sender">The source of the change.</param>
    /// <param name="args">The new theme.</param>
    protected virtual void OnThemeChanged(object? sender, ThemeChangedEventArgs args) =>
        ApplicationTheme = args.CurrentApplicationTheme;

    /// <summary>Shows or hides a part.</summary>
    /// <param name="part">The part, if the template has it.</param>
    /// <param name="isVisible">Whether to show the part.</param>
    private static void SetVisible(FrameworkElement? part, bool isVisible)
    {
        if (part is null)
        {
            return;
        }

        part.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Stops following the window and the theme.</summary>
    private void Detach()
    {
        ApplicationThemeManager.Changed -= OnThemeChanged;
        Regions.Detach();
        if (_appWindow is null)
        {
            return;
        }

        _appWindow.Changed -= OnWindowChanged;
        _appWindow = null;
        _window = null;
    }

    /// <summary>Gets a button from the template and listens for its clicks.</summary>
    /// <param name="button">The button of the earlier template. It is replaced by the new one.</param>
    /// <param name="name">The name of the part.</param>
    private void ReplaceButton(ref TitleBarButton? button, string name)
    {
        if (button is not null)
        {
            button.Click -= OnButtonClick;
        }

        button = GetTemplateChild(name) as TitleBarButton;
        if (button is null)
        {
            return;
        }

        button.Click += OnButtonClick;
    }

    /// <summary>Applies the properties to the parts.</summary>
    private void UpdateParts()
    {
        SetVisible(_icon, Icon is not null);
        SetVisible(_titlePanel, Icon is not null || Title is not null || TitleContent is not null);
        SetVisible(_helpButton, ShowHelp);
        SetVisible(_minimizeButton, ShowMinimize);
        SetVisible(_maximizeButton, ShowMaximize);
        SetVisible(_closeButton, ShowClose);
        if (_maximizeButton is null)
        {
            return;
        }

        _maximizeButton.ButtonType = IsMaximized ? TitleBarButtonType.Restore : TitleBarButtonType.Maximize;
    }

    /// <summary>Tells Windows which areas are buttons and which take part in dragging.</summary>
    private void UpdateRegions()
    {
        if (_appWindow is null)
        {
            return;
        }

        Regions.Begin();
        Regions.AddInteractive(_helpButton);
        Regions.AddInteractive(_minimizeButton);
        Regions.AddInteractive(_closeButton);
        Regions.AddInteractive(Header as FrameworkElement);
        Regions.AddInteractive(TitleContent as FrameworkElement);
        for (var index = 0; index < Content?.Count; index++)
        {
            Regions.AddInteractive(Content[index]);
        }

        if (UsesNativeMaximize)
        {
            Regions.SetMaximize(_maximizeButton);
        }
        else
        {
            Regions.AddInteractive(_maximizeButton);
        }

        Regions.SetIcon(CloseWindowByDoubleClickOnIcon ? _icon : null);
        Regions.Commit(_window is null);
    }

    /// <summary>Shows the system menu when an element in the title bar is right-clicked.</summary>
    /// <param name="sender">The title bar.</param>
    /// <param name="e">The position of the pointer.</param>
    /// <remarks>Windows shows the menu itself for the empty parts of the title bar.</remarks>
    private void OnRightTapped(object sender, RightTappedRoutedEventArgs e)
    {
        if (_appWindow is null)
        {
            return;
        }

        e.Handled = true;
        var handle = Microsoft.UI.Win32Interop.GetWindowFromWindowId(_appWindow.Id);
        var scale = XamlRoot?.RasterizationScale ?? 1;
        var position = e.GetPosition(null);
        var point = new ScreenPoint((int)(position.X * scale), (int)(position.Y * scale));
        if (!NativeMethods.ClientToScreen(handle, ref point))
        {
            return;
        }

        NativeMethods.ShowSystemMenu(handle, point.X, point.Y, IsMaximized);
    }

    /// <summary>Runs the command with the type of the clicked button.</summary>
    /// <param name="sender">The clicked button.</param>
    /// <param name="e">The event data.</param>
    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (TemplateButtonCommand is not ICommand command)
        {
            return;
        }

        command.Execute(((TitleBarButton)sender).ButtonType);
    }

    /// <summary>Reports a click on the maximize button that Windows delivered.</summary>
    /// <param name="wasMaximized">Whether the window was maximized when the button went down.</param>
    private void OnMaximizeRegionClick(bool wasMaximized)
    {
        // Windows may already have changed the window for this click.
        if (WindowLocator.IsMaximized(_appWindow) != wasMaximized)
        {
            MaximizeClicked?.Invoke(this, new());
            return;
        }

        _maximizeButton?.InvokeClick();
    }

    /// <summary>Follows the state of the window.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">What changed.</param>
    private void OnWindowChanged(AppWindow sender, AppWindowChangedEventArgs args) =>
        IsMaximized = WindowLocator.IsMaximized(sender);

    /// <summary>Raises the event of a button and performs its action.</summary>
    /// <param name="buttonType">The type of the button.</param>
    private void OnTemplateButtonClick(TitleBarButtonType buttonType)
    {
        switch (buttonType)
        {
            case TitleBarButtonType.Maximize or TitleBarButtonType.Restore:
            {
                MaximizeClicked?.Invoke(this, new());
                MaximizeWindow();
                break;
            }

            case TitleBarButtonType.Close:
            {
                CloseClicked?.Invoke(this, new());
                CloseWindow();
                break;
            }

            case TitleBarButtonType.Minimize:
            {
                MinimizeClicked?.Invoke(this, new());
                MinimizeWindow();
                break;
            }

            case TitleBarButtonType.Help:
            {
                HelpClicked?.Invoke(this, new());
                break;
            }

            default:
            {
                break;
            }
        }
    }

    /// <summary>Closes the window, or exits the application when <see cref="ForceShutdown"/> is set.</summary>
    private void CloseWindow()
    {
        if (ForceShutdown)
        {
            UiApplication.Current.Shutdown();
            return;
        }

        if (_appWindow is null)
        {
            return;
        }

        _ = NativeMethods.RequestClose(Microsoft.UI.Win32Interop.GetWindowFromWindowId(_appWindow.Id));
    }

    /// <summary>Minimizes the window, or runs the action that replaces it.</summary>
    private void MinimizeWindow()
    {
        if (MinimizeActionOverride is { } action)
        {
            action(this, GetRegisteredWindow());
            return;
        }

        if (_appWindow?.Presenter is not OverlappedPresenter presenter)
        {
            return;
        }

        presenter.Minimize();
    }

    /// <summary>Maximizes or restores the window, or runs the action that replaces it.</summary>
    private void MaximizeWindow()
    {
        if (!CanMaximize)
        {
            return;
        }

        if (MaximizeActionOverride is { } action)
        {
            action(this, GetRegisteredWindow());
            return;
        }

        if (_appWindow?.Presenter is not OverlappedPresenter presenter)
        {
            return;
        }

        if (WindowLocator.IsMaximized(_appWindow))
        {
            presenter.Restore();
        }
        else
        {
            presenter.Maximize();
        }
    }

    /// <summary>Gets the window for an action that replaces the default one.</summary>
    /// <returns>The window.</returns>
    /// <exception cref="InvalidOperationException">The window is not registered.</exception>
    private Microsoft.UI.Xaml.Window GetRegisteredWindow() =>
        _window ?? throw new InvalidOperationException(
            $"Register the window with {nameof(UiApplication)}.{nameof(UiApplication.RegisterWindow)} to use this action.");
}
