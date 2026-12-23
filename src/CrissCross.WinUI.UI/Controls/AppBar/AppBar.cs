// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows a command bar at the bottom of its window when the user right-clicks outside the bar.</summary>
[TemplatePart(Name = BarPart, Type = typeof(FrameworkElement))]
[TemplateVisualState(Name = ShownState, GroupName = "BarStates")]
[TemplateVisualState(Name = HiddenState, GroupName = "BarStates")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class AppBar : Control, IHaveAppBar
{
    /// <summary>Identifies the dependency property that allows the bar to open.</summary>
    public static readonly DependencyProperty AppBarEnabledProperty = DependencyProperty.Register(
        nameof(AppBarEnabled),
        typeof(bool),
        typeof(AppBar),
        new(true, static (d, e) => ((AppBar)d).OnAppBarEnabledChanged((bool)e.NewValue)));

    /// <summary>Identifies the dependency property that keeps the bar open on outside clicks.</summary>
    public static readonly DependencyProperty AppBarIsStickyProperty = DependencyProperty.Register(
        nameof(AppBarIsSticky),
        typeof(bool),
        typeof(AppBar),
        new(false));

    /// <summary>Identifies the left-side items property. The bar is 88 effective pixels high.</summary>
    public static readonly DependencyProperty AppBarLeftProperty = DependencyProperty.Register(
        nameof(AppBarLeft),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar),
        new(null));

    /// <summary>Identifies the right-side items property. The bar is 88 effective pixels high.</summary>
    public static readonly DependencyProperty AppBarRightProperty = DependencyProperty.Register(
        nameof(AppBarRight),
        typeof(ObservableCollection<FrameworkElement>),
        typeof(AppBar),
        new(null));

    /// <summary>The name of the part that grows and shrinks.</summary>
    private const string BarPart = "BottomAppBar";

    /// <summary>The state of an open bar.</summary>
    private const string ShownState = "Shown";

    /// <summary>The state of a closed bar.</summary>
    private const string HiddenState = "Hidden";

    /// <summary>Receives every press in the window, also those that a control has handled.</summary>
    private readonly PointerEventHandler _rootPointerPressed;

    /// <summary>The content of the window while the bar is loaded.</summary>
    private UIElement? _root;

    /// <summary>Tracks whether the bar has started showing and has not started hiding.</summary>
    private bool _appBarVisible;

    /// <summary>Tracks whether the pointer is over the bar so clicks there do not hide it.</summary>
    private bool _isPointerOver;

    /// <summary>Initializes a new instance of the <see cref="AppBar"/> class.</summary>
    public AppBar()
    {
        DefaultStyleKey = typeof(AppBar);
        _rootPointerPressed = OnRootPointerPressed;
        AppBarLeft = [];
        AppBarRight = [];
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<AppBar>(static element => element.OnUnloaded());
    }

    /// <summary>Gets or sets a value indicating whether the bar may open.</summary>
    /// <value><c>true</c> to allow opening, the default. Setting <c>false</c> hides the bar.</value>
    [Description("Gets or Sets the Visibility of the Nav Bar")]
    [Category("CrissCross")]
    public bool AppBarEnabled
    {
        get => (bool)GetValue(AppBarEnabledProperty);
        set => SetValue(AppBarEnabledProperty, value);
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

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Checks whether a press outside the bar opens it.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <returns>True for a right click while the bar is closed; otherwise, false.</returns>
    internal static bool Opens(bool isVisible, bool isRightButton) => !isVisible && isRightButton;

    /// <summary>Checks whether a press outside the bar closes it.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="isSticky">Whether the bar stays open.</param>
    /// <returns>True for any other click while an open bar is not sticky; otherwise, false.</returns>
    internal static bool Closes(bool isVisible, bool isRightButton, bool isSticky) => isVisible && !isRightButton && !isSticky;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (!_appBarVisible)
        {
            return;
        }

        _ = VisualStateManager.GoToState(this, ShownState, true);
    }

    /// <summary>Notes that the pointer is over the bar.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
    }

    /// <summary>Notes that the pointer has left the bar.</summary>
    /// <param name="e">The pointer event data.</param>
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
    }

    /// <summary>Hides the bar when it is no longer allowed to open.</summary>
    /// <param name="isEnabled">Whether the bar may open.</param>
    private void OnAppBarEnabledChanged(bool isEnabled)
    {
        if (isEnabled)
        {
            return;
        }

        HideAppBar();
    }

    /// <summary>Registers the window input and the message listeners.</summary>
    /// <param name="sender">The bar.</param>
    /// <param name="e">Not used.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        DetachRoot();
        _root = XamlRoot?.Content;
        _root?.AddHandler(PointerPressedEvent, _rootPointerPressed, true);
        this.AppBarIsStickyListener(() => AppBarIsSticky, isSticky => AppBarIsSticky = isSticky);
        this.AppBarLeftListener(() => AppBarLeft);
        this.AppBarRightListener(() => AppBarRight);
        this.ShowAppBarListener(ShowAppBar);
        this.HideAppBarListener(HideAppBar);
    }

    /// <summary>Releases the window input.</summary>
    private void OnUnloaded()
    {
        _isPointerOver = false;
        DetachRoot();
    }

    /// <summary>Stops listening to the window content.</summary>
    private void DetachRoot()
    {
        _root?.RemoveHandler(PointerPressedEvent, _rootPointerPressed);
        _root = null;
    }

    /// <summary>Opens or closes the bar after a press outside it.</summary>
    /// <param name="sender">The window content.</param>
    /// <param name="e">The pointer event data.</param>
    private void OnRootPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (_isPointerOver)
        {
            return;
        }

        var isRightButton = e.GetCurrentPoint(this).Properties.IsRightButtonPressed;
        if (Opens(_appBarVisible, isRightButton))
        {
            ShowAppBar(false);
        }
        else if (Closes(_appBarVisible, isRightButton, AppBarIsSticky))
        {
            HideAppBar();
        }
    }

    /// <summary>Opens the bar if it is enabled and closed.</summary>
    /// <param name="isSticky"><c>true</c> to keep the bar open on outside clicks; otherwise, <c>false</c>.</param>
    private void ShowAppBar(bool isSticky)
    {
        if (!AppBarEnabled)
        {
            HideAppBar();
            return;
        }

        AppBarIsSticky = isSticky;
        SetVisible(true);
    }

    /// <summary>Closes the bar if it is open.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void HideAppBar() => SetVisible(false);

    /// <summary>Opens or closes the bar, unless it is already in that state.</summary>
    /// <param name="isVisible">Whether the bar should be open.</param>
    private void SetVisible(bool isVisible)
    {
        if (_appBarVisible == isVisible)
        {
            return;
        }

        _appBarVisible = isVisible;
        _ = VisualStateManager.GoToState(this, isVisible ? ShownState : HiddenState, true);
    }
}
