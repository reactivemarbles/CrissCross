// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using System.Windows.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using ReactiveMarbles.Extensions.Hosting.Wpf;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Windows.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Windows.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Represents a Modern UI styled window.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ModernWindow : NavigationWindow, IWpfShell, IListenForMessages, ICanShowMessages, IHaveAppBar, IDisposable
{
    /// <summary>The application bar enabled property.</summary>
    public static readonly DependencyProperty AppBarEnabledProperty = DependencyProperty.Register(
        nameof(AppBarEnabled),
        typeof(bool),
        typeof(ModernWindow),
        new(true));

    /// <summary>Holds AppBar open until explicitly closed.</summary>
    public static readonly DependencyProperty AppBarIsStickyProperty = DependencyProperty.Register(
        nameof(AppBarIsSticky),
        typeof(bool),
        typeof(ModernWindow),
        new(false));

    /// <summary>Recommended Height 88.</summary>
    public static readonly DependencyProperty AppBarLeftProperty = DependencyProperty.Register(
        nameof(AppBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>Recommended Height 88.</summary>
    public static readonly DependencyProperty AppBarRightProperty = DependencyProperty.Register(
        nameof(AppBarRight),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>Identifies the BackgroundContent dependency property.</summary>
    public static readonly DependencyProperty BackgroundContentProperty = DependencyProperty.Register(
        nameof(BackgroundContent),
        typeof(object),
        typeof(ModernWindow));

    /// <summary>The foreground content property.</summary>
    public static readonly DependencyProperty ForegroundContentProperty = DependencyProperty.Register(
        nameof(ForegroundContent),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>Identifies the IsTitleVisible dependency property.</summary>
    public static readonly DependencyProperty IsTitleVisibleProperty = DependencyProperty.Register(
        nameof(IsTitleVisible),
        typeof(bool),
        typeof(ModernWindow),
        new(false));

    /// <summary>Identifies the LogoData dependency property.</summary>
    public static readonly DependencyProperty LogoDataProperty = DependencyProperty.Register(
        nameof(LogoData),
        typeof(Geometry),
        typeof(ModernWindow));

    /// <summary>Identifies the Logo dependency property.</summary>
    public static readonly DependencyProperty LogoProperty = DependencyProperty.Register(
        nameof(Logo),
        typeof(ImageSource),
        typeof(ModernWindow));

    /// <summary>The main menu visible property.</summary>
    public static readonly DependencyProperty MainMenuVisibleProperty = DependencyProperty.Register(
        nameof(MainMenuVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The main title font property.</summary>
    public static readonly DependencyProperty MainTitleFontProperty = DependencyProperty.Register(
        nameof(MainTitleFont),
        typeof(FontFamily),
        typeof(ModernWindow),
        new(new FontFamily("Segoe UI")));

    /// <summary>The main title property.</summary>
    public static readonly DependencyProperty MainTitleProperty = DependencyProperty.Register(
        nameof(MainTitle),
        typeof(string),
        typeof(ModernWindow),
        new("CrissCross"));

    /// <summary>Identifies the MenuLinkGroups dependency property.</summary>
    public static readonly DependencyProperty MainMenuProperty = DependencyProperty.Register(
        nameof(MainMenu),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The navigation bar back button visible property.</summary>
    public static readonly DependencyProperty NavBarBackButtonVisibleProperty = DependencyProperty.Register(
        nameof(NavBarBackButtonVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The navigation bar left property.</summary>
    public static readonly DependencyProperty NavBarLeftProperty = DependencyProperty.Register(
        nameof(NavBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The navigation bar logo visible property.</summary>
    public static readonly DependencyProperty NavBarLogoVisibleProperty = DependencyProperty.Register(
        nameof(NavBarLogoVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The navigation bar property.</summary>
    public static readonly DependencyProperty NavBarProperty = DependencyProperty.Register(
        nameof(NavBar),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The navigation bar visible property.</summary>
    public static readonly DependencyProperty NavBarVisibleProperty = DependencyProperty.Register(
        nameof(NavBarVisible),
        typeof(Visibility),
        typeof(ModernWindow),
        new(Visibility.Visible));

    /// <summary>The status bar property.</summary>
    public static readonly DependencyProperty StatusBarProperty = DependencyProperty.Register(
        nameof(StatusBar),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(ModernWindow));

    /// <summary>The title logo data property.</summary>
    public static readonly DependencyProperty TitleLogoDataProperty = DependencyProperty.Register(
        nameof(TitleLogoData),
        typeof(Geometry),
        typeof(ModernWindow));

    /// <summary>The title logo property.</summary>
    public static readonly DependencyProperty TitleLogoProperty = DependencyProperty.Register(
        nameof(TitleLogo),
        typeof(ImageSource),
        typeof(ModernWindow));

    /// <summary>The title margin property.</summary>
    public static readonly DependencyProperty TitleMarginProperty = DependencyProperty.Register(
        nameof(TitleMargin),
        typeof(Thickness),
        typeof(ModernWindow),
        new(new Thickness(0)));

    /// <summary>The browse back property.</summary>
    public static readonly DependencyProperty BrowseBackProperty = DependencyProperty.Register(
        nameof(BrowseBack),
        typeof(ICommand),
        typeof(ModernWindow),
        new(null));

    /// <summary>Publishes the most recent status text for active work.</summary>
    private readonly StringReplaySignal _busyStatusTextSubject = new(1);

    /// <summary>Publishes whether the busy indicator should be visible.</summary>
    private readonly VisibilityReplaySignal _busyVisibilitySubject = new(1);

    /// <summary>Owns the window's subscriptions and status signals.</summary>
    private readonly CompositeDisposable _cleanUp = [];

    /// <summary>The grid in the template that hosts the app bar.</summary>
    private Grid? _appBar;

    /// <summary>Tracks whether the app bar is open so show and hide requests do not repeat the animation.</summary>
    private bool _appBarVisible;

    /// <summary>The optional background animation from the window border's resources.</summary>
    private Storyboard? _backgroundAnimation;

    /// <summary>The storyboard that hides the app bar.</summary>
    private Storyboard? _hide;

    /// <summary>Prevents pointer events inside the app bar from toggling it.</summary>
    private bool _mouseIsOverAppBar;

    /// <summary>The storyboard that reveals the app bar.</summary>
    private Storyboard? _show;

    /// <summary>Prevents cleanup from running more than once.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="ModernWindow"/> class.</summary>
    public ModernWindow()
    {
        _cleanUp.Add(_busyVisibilitySubject);
        _cleanUp.Add(_busyStatusTextSubject);

        DefaultStyleKey = typeof(ModernWindow);

        NavBar = [];
        StatusBar = [];
        AppBarLeft = [];
        AppBarRight = [];
        NavBarLeft = [];
        ForegroundContent = [];
        SetCurrentValue(MainMenuProperty, new ObservableCollection<FrameworkElement>());

        // associate window commands with this instance
        _ = CommandBindings.Add(new(SystemCommands.CloseWindowCommand, OnCloseWindow));
        _ = CommandBindings.Add(
            new(SystemCommands.MaximizeWindowCommand, OnMaximizeWindow, OnCanResizeWindow));
        _ = CommandBindings.Add(
            new(SystemCommands.MinimizeWindowCommand, OnMinimizeWindow, OnCanMinimizeWindow));
        _ = CommandBindings.Add(
            new(SystemCommands.RestoreWindowCommand, OnRestoreWindow, OnCanResizeWindow));

        // listen for theme changes
        PreviewMouseDown += ModernWindow_PreviewMouseDown;
        PreviewKeyDown += ModernWindow_PreviewKeyDown;
    }

    /// <summary>Gets or sets the browse back.</summary>
    /// <value>
    /// The browse back.
    /// </value>
    public ICommand BrowseBack
    {
        get => (ICommand)GetValue(BrowseBackProperty);
        set => SetValue(BrowseBackProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether [application bar enabled].</summary>
    /// <value><c>true</c> if [application bar enabled]; otherwise, <c>false</c> .</value>
    [Description("Gets or Sets the Visibility of the Nav Bar")]
    [Category("CrissCross Metro")]
    public bool AppBarEnabled
    {
        get => (bool)GetValue(AppBarEnabledProperty);
        set
        {
            SetValue(AppBarEnabledProperty, value);
            if (value)
            {
                return;
            }

            HideAppBar();
        }
    }

    /// <summary>Gets a value indicating whether [application bar is sticky].</summary>
    /// <value><c>true</c> if [application bar is sticky]; otherwise, <c>false</c> .</value>
    [Description("Gets the AppBar Sticky state.")]
    [Category("CrissCross Metro")]
    public bool AppBarIsSticky
    {
        get => (bool)GetValue(AppBarIsStickyProperty);
        private set => SetValue(AppBarIsStickyProperty, value);
    }

    /// <summary>Gets or sets the AppBarLeft content.</summary>
    [Description("Gets or sets the AppBarLeft content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> AppBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarLeftProperty);
        set => SetValue(AppBarLeftProperty, value);
    }

    /// <summary>Gets or sets the AppBarRight content.</summary>
    [Description("Gets or sets the AppBarRight content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> AppBarRight
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarRightProperty);
        set => SetValue(AppBarRightProperty, value);
    }

    /// <summary>Gets or sets the background content of this window instance.</summary>
    [Description("Gets or sets the Background Content.")]
    [Category("CrissCross Metro")]
    public object BackgroundContent
    {
        get => GetValue(BackgroundContentProperty);
        set => SetValue(BackgroundContentProperty, value);
    }

    /// <summary>Gets active work by name, with the status text for each item.</summary>
    /// <value>The busy calls.</value>
    public Dictionary<string, string> BusyCalls { get; } = [];

    /// <summary>Gets or sets the content of the foreground.</summary>
    /// <value>The content of the foreground.</value>
    [Description("Gets or sets the Foreground Content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> ForegroundContent
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(ForegroundContentProperty);
        set => SetValue(ForegroundContentProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the window title is visible in the UI.</summary>
    [Description("Gets or sets if the Title is visible.")]
    [Category("CrissCross MVVM")]
    public bool IsTitleVisible
    {
        get => (bool)GetValue(IsTitleVisibleProperty);
        set => SetValue(IsTitleVisibleProperty, value);
    }

    /// <summary>Gets or sets the Image for the logo displayed in the title area of the window.</summary>
    [Description("Gets or sets the Image for the logo displayed in the title area of the window.")]
    [Category("CrissCross Metro")]
    public ImageSource Logo
    {
        get => (ImageSource)GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    /// <summary>Gets or sets the path data for the logo displayed in the title area of the window.</summary>
    [Description("Gets or sets the path data for the logo displayed in the title area of the window.")]
    [Category("CrissCross Metro")]
    public Geometry LogoData
    {
        get => (Geometry)GetValue(LogoDataProperty);
        set => SetValue(LogoDataProperty, value);
    }

    /// <summary>Gets or sets the main menu visible.</summary>
    /// <value>The main menu visible.</value>
    [Description("Gets or Sets the Visibility of the Main Navigation Menu (MenuLinkGroups)")]
    [Category("CrissCross Metro")]
    public Visibility MainMenuVisible
    {
        get => (Visibility)GetValue(MainMenuVisibleProperty);
        set => SetValue(MainMenuVisibleProperty, value);
    }

    /// <summary>Gets or sets the main title.</summary>
    /// <value>The main title.</value>
    [Description("Gets or sets the Main Page Title.")]
    [Category("CrissCross Metro")]
    public string MainTitle
    {
        get => (string)GetValue(MainTitleProperty);
        set => SetValue(MainTitleProperty, value);
    }

    /// <summary>Gets or sets the main title font.</summary>
    /// <value>The main title font.</value>
    [Description("Gets or sets the Title Font.")]
    [Category("CrissCross Metro")]
    public FontFamily MainTitleFont
    {
        get => (FontFamily)GetValue(MainTitleFontProperty);
        set => SetValue(MainTitleFontProperty, value);
    }

    /// <summary>Gets or sets the collection of link groups shown in the window's menu.</summary>
    /// <value>The menu link groups.</value>
    [Description("Gets or sets the collection of link groups shown in the window's menu.")]
    [Category("CrissCross MVVM")]
    public ObservableCollection<FrameworkElement> MainMenu
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(MainMenuProperty);
        set => SetValue(MainMenuProperty, value);
    }

    /// <summary>Gets or sets the Navigation Bar content.</summary>
    /// <value>The navigation bar.</value>
    [Description("Gets or sets the NavBar content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> NavBar
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(NavBarProperty);
        set => SetValue(NavBarProperty, value);
    }

    /// <summary>Gets or sets Visibility of Navigation Bar Back Button.</summary>
    /// <value>The navigation bar back button visible.</value>
    [Description("Gets or Sets Visibility of Nav Bar Back Button")]
    [Category("CrissCross Metro")]
    public Visibility NavBarBackButtonVisible
    {
        get => (Visibility)GetValue(NavBarBackButtonVisibleProperty);
        set => SetValue(NavBarBackButtonVisibleProperty, value);
    }

    /// <summary>Gets or sets the Navigation Bar Left content.</summary>
    [Description("Gets or sets the NavBarLeft content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> NavBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(NavBarLeftProperty);
        set => SetValue(NavBarLeftProperty, value);
    }

    /// <summary>Gets or sets Visibility of Navigation Bar Logo.</summary>
    /// <value>The navigation bar logo visible.</value>
    [Description("Gets or Sets Visibility of Nav Bar Logo")]
    [Category("CrissCross Metro")]
    public Visibility NavBarLogoVisible
    {
        get => (Visibility)GetValue(NavBarLogoVisibleProperty);
        set => SetValue(NavBarLogoVisibleProperty, value);
    }

    /// <summary>Gets or sets the Visibility of the Navigation Bar.</summary>
    /// <value>The navigation bar visible.</value>
    [Description("Gets or sets Sets the Visibility of the Nav Bar")]
    [Category("CrissCross Metro")]
    public Visibility NavBarVisible
    {
        get => (Visibility)GetValue(NavBarVisibleProperty);
        set => SetValue(NavBarVisibleProperty, value);
    }

    /// <summary>Gets or sets the StatusBar content.</summary>
    /// <value>The status bar.</value>
    [Description("Gets or sets the StatusBar content.")]
    [Category("CrissCross Metro")]
    public ObservableCollection<FrameworkElement> StatusBar
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(StatusBarProperty);
        set => SetValue(StatusBarProperty, value);
    }

    /// <summary>Gets or sets the title logo.</summary>
    /// <value>The title logo.</value>
    [Description("Gets or sets the Title Logo Image.")]
    [Category("CrissCross Metro")]
    public ImageSource? TitleLogo
    {
        get => (ImageSource?)GetValue(TitleLogoProperty);
        set => SetValue(TitleLogoProperty, value);
    }

    /// <summary>Gets or sets the title logo data.</summary>
    /// <value>The title logo data.</value>
    [Description("Gets or sets the Title logo.")]
    [Category("CrissCross MVVM")]
    public Geometry? TitleLogoData
    {
        get => (Geometry?)GetValue(TitleLogoDataProperty);
        set => SetValue(TitleLogoDataProperty, value);
    }

    /// <summary>Gets or sets the title margin.</summary>
    /// <value>The title margin.</value>
    [Description("Gets or sets the Title Margin.")]
    [Category("CrissCross Metro")]
    public Thickness TitleMargin
    {
        get => (Thickness)GetValue(TitleMarginProperty);
        set => SetValue(TitleMarginProperty, value);
    }

    /// <summary>Gets a value indicating whether this instance is disposed.</summary>
    /// <value>
    ///   <c>true</c> if this instance is disposed; otherwise, <c>false</c>.
    /// </value>
    public bool IsDisposed => _cleanUp.IsDisposed;

    /// <summary>Gets the window name used to route message requests to this owner.</summary>
    string ICanShowMessages.Owner => Name;

    /// <summary>Gets a stream that reports the busy status text.</summary>
    /// <value>The selected active item's message, or an empty string when no work is active.</value>
    protected IObservable<string> BusyStatusText => _busyStatusTextSubject.Publish().RefCount();

    /// <summary>Gets a stream that reports when the busy indicator should appear.</summary>
    /// <value>The indicator is visible while any item is active and collapses when none remain.</value>
    protected IObservable<Visibility> BusyVisibility => _busyVisibilitySubject.Publish().RefCount();

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Lets derived windows respond to a theme change.</summary>
    /// <param name="theme">The name of the newly selected theme.</param>
    public virtual void ThemeChanged(string theme) { }

    /// <summary>
    /// When overridden in a derived class, is invoked whenever application code or internal
    /// processes call System.Windows.FrameworkElement.ApplyTemplate().
    /// </summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // retrieve BackgroundAnimation storyboard
        if (GetTemplateChild("WindowBorder") is Border border)
        {
            _backgroundAnimation = border.Resources["BackgroundAnimation"] as Storyboard;

            _backgroundAnimation?.Begin();
        }

        BrowseBack = ReactiveCommand.Create<IRxObject?>(this.NavigateBack, this.CanNavigateBack());
        var backButton = (AppBarButton)Template.FindName("BackButton", this);
        if (backButton is not null)
        {
            backButton.Command = BrowseBack;
        }

        _appBar = (Grid)Template.FindName("BottomAppBar", this);
        if (_appBar is not null)
        {
            _hide = _appBar.Resources["Hide"] as Storyboard;
            _show = _appBar.Resources["Show"] as Storyboard;
            _appBar.MouseEnter += AppBar_MouseEnter;
            _appBar.MouseLeave += AppBar_MouseLeave;
        }

        HideAppBar();

        // Set up magic functions
        this.AppBarIsStickyListener(() => AppBarIsSticky, isSticky => AppBarIsSticky = isSticky);
        this.ShowAppBarListener(ShowAppBar);
        this.HideAppBarListener(HideAppBar);
        this.AppBarLeftListener(() => AppBarLeft);
        this.AppBarRightListener(() => AppBarRight);
        this.NavBarLeftListener(() => NavBarLeft);
        this.NavBarListener(() => NavBar);
        this.MainMenuListener(GetMainMenu);
        this.ListenForBusy(IsBusy);
    }

    /// <summary>Releases the window's subscriptions and busy status signals.</summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the busy status signals and their subscriptions once.</summary>
    /// <param name="disposing">True to release the managed resources. False skips managed cleanup.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        _busyStatusTextSubject?.Dispose();
        _busyVisibilitySubject?.Dispose();
        _cleanUp.Dispose();
    }

    /// <summary>Hides the application bar.</summary>
    private void HideAppBar()
    {
        if (_hide is null || !_appBarVisible)
        {
            return;
        }

        _hide.Begin();
        _appBarVisible = false;
    }

    /// <summary>Gets the main menu collection for listener registration.</summary>
    /// <returns>The main menu collection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ObservableCollection<FrameworkElement> GetMainMenu() => MainMenu;

    /// <summary>Updates the active work list and publishes the status of the busy indicator.</summary>
    /// <param name="call">The name that identifies the work.</param>
    /// <param name="busy">True when work begins. False when it ends.</param>
    /// <param name="message">The status text to store for new work. The default is empty.</param>
    private void IsBusy(string call, bool busy, string message = "")
    {
        if (busy && !BusyCalls.ContainsKey(call))
        {
            BusyCalls.Add(call, message);
        }
        else
        {
            _ = BusyCalls.Remove(call);
        }

        if (BusyCalls.Count == 0)
        {
            _busyVisibilitySubject.OnNext(Visibility.Collapsed);
            _busyStatusTextSubject.OnNext(string.Empty);
        }
        else
        {
            string? latestCall = null;
            foreach (var activeCall in BusyCalls.Keys)
            {
                latestCall = activeCall;
            }

            _busyVisibilitySubject.OnNext(Visibility.Visible);
            _busyStatusTextSubject.OnNext(latestCall is null ? string.Empty : BusyCalls[latestCall]);
        }
    }

    /// <summary>Shows the app bar if it is enabled and its show animation is available.</summary>
    /// <param name="isSticky">True to keep the bar open when the user clicks outside it. The default is false.</param>
    private void ShowAppBar(bool isSticky = false)
    {
        if (!AppBarEnabled)
        {
            HideAppBar();
            return;
        }

        AppBarIsSticky = isSticky;
        if (_show is null || _appBarVisible)
        {
            return;
        }

        _show.Begin();
        _appBarVisible = true;
    }

    /// <summary>Marks the pointer as inside the app bar so clicks there do not toggle it.</summary>
    /// <param name="sender">The app bar that the pointer entered.</param>
    /// <param name="e">The pointer event data. The handler only records entry.</param>
    private void AppBar_MouseEnter(object sender, MouseEventArgs e) => _mouseIsOverAppBar = true;

    /// <summary>Marks the pointer as outside the app bar.</summary>
    /// <param name="sender">The app bar that the pointer left.</param>
    /// <param name="e">The pointer event data. The handler only records departure.</param>
    private void AppBar_MouseLeave(object sender, MouseEventArgs e) => _mouseIsOverAppBar = false;

    /// <summary>Uses Windows+Z to reveal the app bar or hide an open bar that is not pinned.</summary>
    /// <param name="sender">The window that received the key press.</param>
    /// <param name="e">The key event data that identifies the pressed key.</param>
    private void ModernWindow_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Z || (!Keyboard.IsKeyDown(Key.LWin) && !Keyboard.IsKeyDown(Key.RWin)))
        {
            return;
        }

        if (!_appBarVisible)
        {
            ShowAppBar();
        }
        else if (_appBarVisible && !AppBarIsSticky)
        {
            HideAppBar();
        }
    }

    /// <summary>Opens the app bar on a right click outside it. Other outside clicks hide it unless pinned.</summary>
    /// <param name="sender">The window that received the mouse press.</param>
    /// <param name="e">The press data that identifies the changed button.</param>
    private void ModernWindow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (_mouseIsOverAppBar)
        {
            return;
        }

        if (!_appBarVisible && e.ButtonState == MouseButtonState.Pressed && e.ChangedButton == MouseButton.Right)
        {
            ShowAppBar();
        }
        else if (_appBarVisible && e.ChangedButton != MouseButton.Right && !AppBarIsSticky)
        {
            HideAppBar();
        }
    }

    /// <summary>Allows the minimize command unless the resize mode disallows all resizing.</summary>
    /// <param name="sender">The source of the command availability check.</param>
    /// <param name="e">The event data that receives the availability decision.</param>
    private void OnCanMinimizeWindow(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = ResizeMode != ResizeMode.NoResize;

    /// <summary>Allows the resize command only in a resize mode that permits resizing.</summary>
    /// <param name="sender">The source of the command availability check.</param>
    /// <param name="e">The event data that receives the availability decision.</param>
    private void OnCanResizeWindow(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = ResizeMode == ResizeMode.CanResize || ResizeMode == ResizeMode.CanResizeWithGrip;

    /// <summary>Asks Windows to close this window.</summary>
    /// <param name="target">The routed command target. The handler acts on this window.</param>
    /// <param name="e">The command event data, which the handler does not read.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnCloseWindow(object target, ExecutedRoutedEventArgs e) => SystemCommands.CloseWindow(this);

    /// <summary>Asks Windows to maximize this window.</summary>
    /// <param name="target">The routed command target. The handler acts on this window.</param>
    /// <param name="e">The command event data, which the handler does not read.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMaximizeWindow(object target, ExecutedRoutedEventArgs e) => SystemCommands.MaximizeWindow(this);

    /// <summary>Asks Windows to minimize this window.</summary>
    /// <param name="target">The routed command target. The handler acts on this window.</param>
    /// <param name="e">The command event data, which the handler does not read.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMinimizeWindow(object target, ExecutedRoutedEventArgs e) => SystemCommands.MinimizeWindow(this);

    /// <summary>Asks Windows to restore this window to its normal state.</summary>
    /// <param name="target">The routed command target. The handler acts on this window.</param>
    /// <param name="e">The command event data, which the handler does not read.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRestoreWindow(object target, ExecutedRoutedEventArgs e) => SystemCommands.RestoreWindow(this);
}
