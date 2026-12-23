// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a title bar and a navigation frame with content around it in a <see cref="FluentNavigationWindow"/>.</summary>
[DebuggerDisplay("FluentNavigationWindowChrome: {Title}")]
public partial class FluentNavigationWindowChrome : WindowChrome
{
    /// <summary>Property for <see cref="TitleIcon"/>.</summary>
    public static readonly DependencyProperty TitleIconProperty = DependencyProperty.Register(
        nameof(TitleIcon),
        typeof(ImageSource),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Property for <see cref="TitleContent"/>.</summary>
    public static readonly DependencyProperty TitleContentProperty = DependencyProperty.Register(
        nameof(TitleContent),
        typeof(object),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Property for <see cref="TitleHeader"/>.</summary>
    public static readonly DependencyProperty TitleHeaderProperty = DependencyProperty.Register(
        nameof(TitleHeader),
        typeof(object),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Property for <see cref="TopContent"/>.</summary>
    public static readonly DependencyProperty TopContentProperty = DependencyProperty.Register(
        nameof(TopContent),
        typeof(object),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Property for <see cref="LeftContent"/>.</summary>
    public static readonly DependencyProperty LeftContentProperty = DependencyProperty.Register(
        nameof(LeftContent),
        typeof(object),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Property for <see cref="RightContent"/>.</summary>
    public static readonly DependencyProperty RightContentProperty = DependencyProperty.Register(
        nameof(RightContent),
        typeof(object),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Property for <see cref="BottomContent"/>.</summary>
    public static readonly DependencyProperty BottomContentProperty = DependencyProperty.Register(
        nameof(BottomContent),
        typeof(object),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Property for <see cref="ShowMaximize"/>.</summary>
    public static readonly DependencyProperty ShowMaximizeProperty = DependencyProperty.Register(
        nameof(ShowMaximize),
        typeof(bool),
        typeof(FluentNavigationWindowChrome),
        new(true));

    /// <summary>Property for <see cref="ShowMinimize"/>.</summary>
    public static readonly DependencyProperty ShowMinimizeProperty = DependencyProperty.Register(
        nameof(ShowMinimize),
        typeof(bool),
        typeof(FluentNavigationWindowChrome),
        new(true));

    /// <summary>Property for <see cref="ShowHelp"/>.</summary>
    public static readonly DependencyProperty ShowHelpProperty = DependencyProperty.Register(
        nameof(ShowHelp),
        typeof(bool),
        typeof(FluentNavigationWindowChrome),
        new(false));

    /// <summary>Property for <see cref="ShowClose"/>.</summary>
    public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
        nameof(ShowClose),
        typeof(bool),
        typeof(FluentNavigationWindowChrome),
        new(true));

    /// <summary>Property for <see cref="NavigationFrame"/>.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(FluentNavigationWindowChrome),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="FluentNavigationWindowChrome"/> class.</summary>
    public FluentNavigationWindowChrome() => DefaultStyleKey = typeof(FluentNavigationWindowChrome);

    /// <summary>Gets or sets the icon shown in the title bar.</summary>
    public ImageSource? TitleIcon
    {
        get => (ImageSource?)GetValue(TitleIconProperty);
        set => SetValue(TitleIconProperty, value);
    }

    /// <summary>Gets or sets the content between the icon and the title.</summary>
    public object? TitleContent
    {
        get => (object?)GetValue(TitleContentProperty);
        set => SetValue(TitleContentProperty, value);
    }

    /// <summary>Gets or sets the content next to the window buttons.</summary>
    public object? TitleHeader
    {
        get => (object?)GetValue(TitleHeaderProperty);
        set => SetValue(TitleHeaderProperty, value);
    }

    /// <summary>Gets or sets the content above the navigation frame.</summary>
    public object? TopContent
    {
        get => (object?)GetValue(TopContentProperty);
        set => SetValue(TopContentProperty, value);
    }

    /// <summary>Gets or sets the content to the left of the navigation frame.</summary>
    public object? LeftContent
    {
        get => (object?)GetValue(LeftContentProperty);
        set => SetValue(LeftContentProperty, value);
    }

    /// <summary>Gets or sets the content to the right of the navigation frame.</summary>
    public object? RightContent
    {
        get => (object?)GetValue(RightContentProperty);
        set => SetValue(RightContentProperty, value);
    }

    /// <summary>Gets or sets the content below the navigation frame.</summary>
    public object? BottomContent
    {
        get => (object?)GetValue(BottomContentProperty);
        set => SetValue(BottomContentProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the maximize button. It does by default.</summary>
    public bool ShowMaximize
    {
        get => (bool)GetValue(ShowMaximizeProperty);
        set => SetValue(ShowMaximizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the minimize button. It does by default.</summary>
    public bool ShowMinimize
    {
        get => (bool)GetValue(ShowMinimizeProperty);
        set => SetValue(ShowMinimizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the help button. It does not by default.</summary>
    public bool ShowHelp
    {
        get => (bool)GetValue(ShowHelpProperty);
        set => SetValue(ShowHelpProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the close button. It does by default.</summary>
    public bool ShowClose
    {
        get => (bool)GetValue(ShowCloseProperty);
        set => SetValue(ShowCloseProperty, value);
    }

    /// <summary>Gets or sets the host that shows the current view.</summary>
    public ViewModelRoutedViewHost? NavigationFrame
    {
        get => (ViewModelRoutedViewHost?)GetValue(NavigationFrameProperty);
        set => SetValue(NavigationFrameProperty, value);
    }
}
