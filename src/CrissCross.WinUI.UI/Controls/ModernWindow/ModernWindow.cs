// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Hosts view model navigation in a window with a navigation bar, a menu and an app bar.</summary>
/// <remarks>Restyle it through <see cref="ModernWindowChrome"/>. The window shows its own content, so add elements through its properties.</remarks>
/// <seealso cref="NavigationWindow" />
[DebuggerDisplay("{GetType().Name,nq}: {Name}")]
public class ModernWindow : NavigationWindow, IListenForMessages, ICanShowMessages, IHaveAppBar
{
    /// <summary>The initial width in effective pixels.</summary>
    private const double DefaultWidth = 1100;

    /// <summary>The initial height in effective pixels.</summary>
    private const double DefaultHeight = 600;

    /// <summary>The initial smallest width in effective pixels.</summary>
    private const double DefaultMinWidth = 460;

    /// <summary>The initial smallest height in effective pixels.</summary>
    private const double DefaultMinHeight = 320;

    /// <summary>Publishes the status text of the running work.</summary>
    private readonly StringReplaySignal _busyStatusTextSubject = new(1);

    /// <summary>Publishes whether a busy indicator should be visible.</summary>
    private readonly VisibilityReplaySignal _busyVisibilitySubject = new(1);

    /// <summary>Follows whether the frame can navigate back.</summary>
    private readonly IDisposable _navigationSubscription;

    /// <summary>Whether the frame can navigate back.</summary>
    private bool _canNavigateBack;

    /// <summary>Initializes a new instance of the <see cref="ModernWindow"/> class.</summary>
    public ModernWindow()
    {
        // The frame moves from the window to the template. An element can have only one parent.
        Content = null;
        Chrome.NavigationFrame = NavigationFrame;
        Frame.Attach();
        Frame.SetSize(DefaultWidth, DefaultHeight, DefaultMinWidth, DefaultMinHeight);
        NavigationFrame.Name = Name;

        var browseBack = new StateCommand(() => NavigationFrame.NavigateBack(), () => _canNavigateBack);
        BrowseBack = browseBack;
        _navigationSubscription = CanNavigateBack.Subscribe(canNavigateBack =>
        {
            _canNavigateBack = canNavigateBack == true;
            browseBack.RaiseCanExecuteChanged();
        });

        Activated += OnActivationChanged;
        RegisterListeners();
    }

    /// <summary>Gets the control at the root of the window.</summary>
    public ModernWindowChrome Chrome { get; } = new();

    /// <summary>Gets or sets the name of the window. Message requests and navigation use it to find the window.</summary>
    /// <value>A unique name by default. Set it before the window is first activated.</value>
    public string Name
    {
        get => Frame.Name;
        set
        {
            Frame.Name = value;
            NavigationFrame.Name = value;
        }
    }

    /// <summary>Gets or sets the title of the window.</summary>
    public new string Title
    {
        get => base.Title;
        set
        {
            base.Title = value;
            Chrome.Title = value ?? string.Empty;
        }
    }

    /// <summary>Gets or sets the width of the window in effective pixels.</summary>
    public double Width
    {
        get => Frame.Width;
        set => Frame.Width = value;
    }

    /// <summary>Gets or sets the height of the window in effective pixels.</summary>
    public double Height
    {
        get => Frame.Height;
        set => Frame.Height = value;
    }

    /// <summary>Gets or sets the smallest width in effective pixels.</summary>
    public double MinWidth
    {
        get => Frame.MinWidth;
        set => Frame.MinWidth = value;
    }

    /// <summary>Gets or sets the smallest height in effective pixels.</summary>
    public double MinHeight
    {
        get => Frame.MinHeight;
        set => Frame.MinHeight = value;
    }

    /// <summary>Gets or sets the command that navigates back.</summary>
    public ICommand? BrowseBack
    {
        get => Chrome.BrowseBack;
        set => Chrome.BrowseBack = value;
    }

    /// <summary>Gets or sets a value indicating whether the app bar can open.</summary>
    public bool AppBarEnabled
    {
        get => Chrome.AppBarEnabled;
        set => Chrome.AppBarEnabled = value;
    }

    /// <summary>Gets a value indicating whether the app bar stays open when the user clicks outside it.</summary>
    public bool AppBarIsSticky
    {
        get => Chrome.AppBarIsSticky;
        private set => Chrome.AppBarIsSticky = value;
    }

    /// <summary>Gets the elements on the left side of the app bar. They can be 88 high.</summary>
    public ObservableCollection<FrameworkElement> AppBarLeft => Chrome.AppBarLeft;

    /// <summary>Gets the elements on the right side of the app bar. They can be 88 high.</summary>
    public ObservableCollection<FrameworkElement> AppBarRight => Chrome.AppBarRight;

    /// <summary>Gets or sets the content behind everything else in the window.</summary>
    public object? BackgroundContent
    {
        get => Chrome.BackgroundContent;
        set => Chrome.BackgroundContent = value;
    }

    /// <summary>Gets the elements shown in front of the current view.</summary>
    public ObservableCollection<FrameworkElement> ForegroundContent => Chrome.ForegroundContent;

    /// <summary>Gets or sets a value indicating whether the window title is shown at the top.</summary>
    public bool IsTitleVisible
    {
        get => Chrome.IsTitleVisible;
        set => Chrome.IsTitleVisible = value;
    }

    /// <summary>Gets or sets the image of the logo in the top right corner.</summary>
    public ImageSource? Logo
    {
        get => Chrome.Logo;
        set => Chrome.Logo = value;
    }

    /// <summary>Gets or sets the shape of the logo in the top right corner.</summary>
    public Geometry? LogoData
    {
        get => Chrome.LogoData;
        set => Chrome.LogoData = value;
    }

    /// <summary>Gets or sets whether the main menu is shown.</summary>
    public Visibility MainMenuVisible
    {
        get => Chrome.MainMenuVisible;
        set => Chrome.MainMenuVisible = value;
    }

    /// <summary>Gets or sets the large title next to the back button.</summary>
    public string MainTitle
    {
        get => Chrome.MainTitle;
        set => Chrome.MainTitle = value;
    }

    /// <summary>Gets or sets the font of the large title.</summary>
    public FontFamily MainTitleFont
    {
        get => Chrome.MainTitleFont;
        set => Chrome.MainTitleFont = value;
    }

    /// <summary>Gets the elements of the main menu.</summary>
    public ObservableCollection<FrameworkElement> MainMenu => Chrome.MainMenu;

    /// <summary>Gets the elements next to the large title.</summary>
    public ObservableCollection<FrameworkElement> NavBar => Chrome.NavBar;

    /// <summary>Gets or sets whether the back button is shown.</summary>
    public Visibility NavBarBackButtonVisible
    {
        get => Chrome.NavBarBackButtonVisible;
        set => Chrome.NavBarBackButtonVisible = value;
    }

    /// <summary>Gets the elements to the left of the current view.</summary>
    public ObservableCollection<FrameworkElement> NavBarLeft => Chrome.NavBarLeft;

    /// <summary>Gets or sets whether the logo next to the back button is shown.</summary>
    public Visibility NavBarLogoVisible
    {
        get => Chrome.NavBarLogoVisible;
        set => Chrome.NavBarLogoVisible = value;
    }

    /// <summary>Gets or sets whether the back button, the logo, the large title and the navigation elements are shown.</summary>
    public Visibility NavBarVisible
    {
        get => Chrome.NavBarVisible;
        set => Chrome.NavBarVisible = value;
    }

    /// <summary>Gets the elements at the top edge of the window.</summary>
    public ObservableCollection<FrameworkElement> StatusBar => Chrome.StatusBar;

    /// <summary>Gets or sets the image of the logo next to the back button.</summary>
    public ImageSource? TitleLogo
    {
        get => Chrome.TitleLogo;
        set => Chrome.TitleLogo = value;
    }

    /// <summary>Gets or sets the shape of the logo next to the back button. It is drawn upside down, as font glyphs are stored.</summary>
    public Geometry? TitleLogoData
    {
        get => Chrome.TitleLogoData;
        set => Chrome.TitleLogoData = value;
    }

    /// <summary>Gets or sets the space around the large title.</summary>
    public Thickness TitleMargin
    {
        get => Chrome.TitleMargin;
        set => Chrome.TitleMargin = value;
    }

    /// <summary>Gets the running work by name, with the status text of each item.</summary>
    public OrderedDictionary<string, string> BusyCalls { get; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets a value indicating whether the window is closed and its resources are released.</summary>
    public bool IsDisposed { get; private set; }

    /// <inheritdoc />
    string ICanShowMessages.Owner => Name;

    /// <summary>Gets a stream that reports the status text of the most recent work that still runs.</summary>
    /// <value>The text is empty when no work runs.</value>
    protected IObservable<string> BusyStatusText => _busyStatusTextSubject;

    /// <summary>Gets a stream that reports whether a busy indicator should be visible.</summary>
    /// <value>It is visible while any work runs.</value>
    protected IObservable<Visibility> BusyVisibility => _busyVisibilitySubject;

    /// <summary>Gets the name and the size of the window.</summary>
    private WindowFrame Frame => field ??= new(this, Chrome);

    /// <summary>Lets derived windows respond to a theme change.</summary>
    /// <param name="theme">The name of the new theme.</param>
    public virtual void ThemeChanged(string theme)
    {
    }

    /// <summary>Adds or removes running work.</summary>
    /// <param name="calls">The running work by name.</param>
    /// <param name="call">The name of the work.</param>
    /// <param name="busy">Whether the work runs.</param>
    /// <param name="message">The status text of the work.</param>
    internal static void UpdateBusyCalls(OrderedDictionary<string, string> calls, string call, bool busy, string message)
    {
        if (busy)
        {
            calls[call] = message;
            return;
        }

        _ = calls.Remove(call);
    }

    /// <summary>Gets the status text of the most recent work.</summary>
    /// <param name="calls">The running work by name.</param>
    /// <returns>The text, which is empty when no work runs.</returns>
    internal static string GetBusyStatus(OrderedDictionary<string, string> calls) =>
        calls.Count == 0 ? string.Empty : calls.GetAt(calls.Count - 1).Value;

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
        {
            IsDisposed = true;
            Activated -= OnActivationChanged;
            _navigationSubscription.Dispose();
            _busyStatusTextSubject.Dispose();
            _busyVisibilitySubject.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Lets views change the bars of the window and report running work until it closes.</summary>
    private void RegisterListeners()
    {
        this.AppBarIsStickyListener(() => AppBarIsSticky, isSticky => AppBarIsSticky = isSticky);
        this.ShowAppBarListener(Chrome.ShowAppBar);
        this.HideAppBarListener(Chrome.HideAppBar);
        this.AppBarLeftListener(() => AppBarLeft);
        this.AppBarRightListener(() => AppBarRight);
        this.NavBarLeftListener(() => NavBarLeft);
        this.NavBarListener(() => NavBar);
        this.MainMenuListener(() => MainMenu);
        this.ListenForBusy(OnBusyChanged);
    }

    /// <summary>Records running work and publishes the new status.</summary>
    /// <param name="call">The name of the work.</param>
    /// <param name="busy">Whether the work runs.</param>
    /// <param name="message">The status text of the work.</param>
    private void OnBusyChanged(string call, bool busy, string message)
    {
        UpdateBusyCalls(BusyCalls, call, busy, message);
        _busyVisibilitySubject.OnNext(BusyCalls.Count == 0 ? Visibility.Collapsed : Visibility.Visible);
        _busyStatusTextSubject.OnNext(GetBusyStatus(BusyCalls));
    }

    /// <summary>Colors the border of the active window.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The new activation state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnActivationChanged(object sender, WindowActivatedEventArgs args) =>
        Chrome.SetActive(args.WindowActivationState != WindowActivationState.Deactivated);
}
