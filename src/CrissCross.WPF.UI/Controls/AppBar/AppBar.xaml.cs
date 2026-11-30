// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows a command bar at the bottom of its window when the user right-clicks outside the bar.</summary>
public partial class AppBar : IHaveAppBar
{
    /// <summary>Identifies the dependency property that allows the bar to open.</summary>
    public static readonly DependencyProperty AppBarEnabledProperty = DependencyProperty.Register(
        nameof(AppBarEnabled),
        typeof(bool),
        typeof(AppBar),
        new(true));

    /// <summary>Identifies the dependency property that keeps the bar open on outside clicks.</summary>
    public static readonly DependencyProperty AppBarIsStickyProperty = DependencyProperty.Register(
        nameof(AppBarIsSticky),
        typeof(bool),
        typeof(AppBar),
        new(false));

    /// <summary>Identifies the left-side items property. The recommended bar height is 88 device-independent units.</summary>
    public static readonly DependencyProperty AppBarLeftProperty = DependencyProperty.Register(
        nameof(AppBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar));

    /// <summary>Identifies the right-side items property. The recommended bar height is 88 device-independent units.</summary>
    public static readonly DependencyProperty AppBarRightProperty = DependencyProperty.Register(
        nameof(AppBarRight),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar));

    /// <summary>The storyboard for closing the bar, if the view defines one.</summary>
    private readonly Storyboard? _hide;

    /// <summary>The storyboard for opening the bar, if the view defines one.</summary>
    private readonly Storyboard? _show;

    /// <summary>The pointer subscriptions that the bar releases when it unloads.</summary>
    private readonly CompositeDisposable _disposables = [];

    /// <summary>Tracks whether the bar has started showing and has not started hiding.</summary>
    private bool _appBarVisible;

    /// <summary>Tracks whether the pointer is over the bar so clicks there do not hide it.</summary>
    private bool _mouseIsOverAppBar;

    /// <summary>Initializes a new instance of the <see cref="AppBar"/> class.</summary>
    public AppBar()
    {
        InitializeComponent();
        AppBarLeft = [];
        AppBarRight = [];
        AppBarLeftControl.ItemsSource = AppBarLeft;
        AppBarRightControl.ItemsSource = AppBarRight;
        _hide = BottomAppBar.Resources["Hide"] as Storyboard;
        _show = BottomAppBar.Resources["Show"] as Storyboard;
        ObservePointerState();
        HideAppBar();
        Loaded += OnLoaded;
        Unloaded += (_, _) => _disposables.Dispose();
    }

    /// <summary>Gets or sets a value indicating whether the bar may open.</summary>
    /// <value><c>true</c> to allow opening, the default. Setting <c>false</c> hides the bar.</value>
    [Description("Gets or Sets the Visibility of the Nav Bar")]
    [Category("CrissCross")]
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

    /// <summary>Gets a value indicating whether the bar stays open when the user clicks outside it.</summary>
    /// <value><c>true</c> to stay open; otherwise, <c>false</c>, the default.</value>
    [Description("Gets the AppBar Sticky state.")]
    [Category("CrissCross")]
    public bool AppBarIsSticky
    {
        get => (bool)GetValue(AppBarIsStickyProperty);
        private set => SetValue(AppBarIsStickyProperty, value);
    }

    /// <summary>Gets or sets the elements shown on the left side of the bar.</summary>
    [Description("Gets or sets the AppBarLeft content.")]
    [Category("CrissCross")]
    public ObservableCollection<FrameworkElement> AppBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarLeftProperty);
        set => SetValue(AppBarLeftProperty, value);
    }

    /// <summary>Gets or sets the elements shown on the right side of the bar.</summary>
    [Description("Gets or sets the AppBarRight content.")]
    [Category("CrissCross")]
    public ObservableCollection<FrameworkElement> AppBarRight
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarRightProperty);
        set => SetValue(AppBarRightProperty, value);
    }

    /// <summary>Starts the show animation if the bar is enabled, hidden and has a show storyboard.</summary>
    /// <param name="isSticky"><c>true</c> to keep the bar open on outside clicks; otherwise, <c>false</c>.</param>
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

    /// <summary>Starts the hide animation if the bar is visible and has a hide storyboard.</summary>
    private void HideAppBar()
    {
        if (_hide is null || !_appBarVisible)
        {
            return;
        }

        _hide.Begin();
        _appBarVisible = false;
    }
}
