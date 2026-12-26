// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shared dependency properties and accessors for the window title bar.</summary>
public partial class TitleBar
{
    /// <summary>Property for <see cref="ApplicationTheme"/>.</summary>
    public static readonly DependencyProperty ApplicationThemeProperty = DependencyProperty.Register(
        nameof(ApplicationTheme),
        typeof(ApplicationTheme),
        typeof(TitleBar),
        new(ApplicationTheme.Unknown));

    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(TitleBar),
        new(null));

    /// <summary>Property for <see cref="ForceShutdown"/>.</summary>
    public static readonly DependencyProperty ForceShutdownProperty = DependencyProperty.Register(
        nameof(ForceShutdown),
        typeof(bool),
        typeof(TitleBar),
        new(false));

    /// <summary>Property for <see cref="CanMaximize"/>.</summary>
    public static readonly DependencyProperty CanMaximizeProperty = DependencyProperty.Register(
        nameof(CanMaximize),
        typeof(bool),
        typeof(TitleBar),
        new(true));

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

    /// <summary>Gets or sets a value indicating whether a double click on the icon closes the window.</summary>
    /// <remarks>If it is <see langword="true"/>, a single click on the icon opens the system menu.</remarks>
    public bool CloseWindowByDoubleClickOnIcon
    {
        get => (bool)GetValue(CloseWindowByDoubleClickOnIconProperty);
        set => SetValue(CloseWindowByDoubleClickOnIconProperty, value);
    }

    /// <summary>Gets the command that the window buttons run with their <see cref="TitleBarButtonType"/>.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);
}
