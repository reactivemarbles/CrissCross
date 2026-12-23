// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A window without the title bar of Windows, with a corner shape and a material behind its content.</summary>
/// <remarks>Put a <see cref="TitleBar"/> in the content to let the user move, resize and close the window.</remarks>
/// <example>
/// <code lang="xml">
/// &lt;controls:FluentWindow
///     x:Class="MyApp.MainWindow"
///     xmlns:controls="using:CrissCross.WinUI.UI.Controls"
///     ExtendsContentIntoTitleBar="True"
///     WindowBackdropType="Mica"&gt;
///     &lt;Grid&gt;
///         &lt;controls:TitleBar Title="My app" /&gt;
///     &lt;/Grid&gt;
/// &lt;/controls:FluentWindow&gt;
/// </code>
/// </example>
[DebuggerDisplay("{GetType().Name,nq}: {Name}")]
public class FluentWindow : Window
{
    /// <summary>The width of a new window.</summary>
    private const double FluentWidth = 970;

    /// <summary>The height of a new window.</summary>
    private const double FluentHeight = 600;

    /// <summary>The smallest width of a new window.</summary>
    private const double FluentMinWidth = 518;

    /// <summary>The smallest height of a new window.</summary>
    private const double FluentMinHeight = 320;

    /// <summary>Whether the content is shown, so that the window can take its corners and material.</summary>
    private bool _isLoaded;

    /// <summary>Initializes a new instance of the <see cref="FluentWindow"/> class.</summary>
    public FluentWindow()
        : this(new FluentWindowChrome())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FluentWindow"/> class with its own root.</summary>
    /// <param name="chrome">The control that shows the content of the window.</param>
    protected FluentWindow(WindowChrome chrome)
        : base(chrome)
    {
        MinWidth = FluentMinWidth;
        MinHeight = FluentMinHeight;
        Width = FluentWidth;
        Height = FluentHeight;
        HideTitleBar();
        chrome.Loaded += OnChromeLoaded;
    }

    /// <summary>Gets or sets the shape of the window corners. The default is round.</summary>
    public WindowCornerPreference WindowCornerPreference
    {
        get;
        set
        {
            var oldValue = field;
            if (oldValue == value)
            {
                return;
            }

            field = value;
            OnCornerPreferenceChanged(oldValue, value);
        }
    } = WindowCornerPreference.Round;

    /// <summary>Gets or sets the material behind the content. The default is none.</summary>
    /// <remarks>A material needs <see cref="ExtendsContentIntoTitleBar"/>. High contrast shows no material.</remarks>
    public WindowBackdropType WindowBackdropType
    {
        get;
        set
        {
            var oldValue = field;
            if (oldValue == value)
            {
                return;
            }

            field = value;
            OnBackdropTypeChanged(oldValue, value);
        }
    } = WindowBackdropType.None;

    /// <summary>Gets or sets a value indicating whether a material may extend into the title bar.</summary>
    /// <remarks>The window never shows the title bar of Windows, whatever the value is.</remarks>
    public new bool ExtendsContentIntoTitleBar
    {
        get;
        set
        {
            var oldValue = field;
            if (oldValue == value)
            {
                return;
            }

            field = value;
            OnExtendsContentIntoTitleBarChanged(oldValue, value);
        }
    }

    /// <summary>Applies the shape of the window corners once the window shows its content.</summary>
    /// <param name="oldValue">The earlier shape.</param>
    /// <param name="newValue">The new shape.</param>
    protected virtual void OnCornerPreferenceChanged(WindowCornerPreference oldValue, WindowCornerPreference newValue)
    {
        if (!_isLoaded)
        {
            return;
        }

        _ = WindowBackdrop.ApplyCornerPreference(this, newValue);
    }

    /// <summary>Applies the material once the window shows its content.</summary>
    /// <param name="oldValue">The earlier material.</param>
    /// <param name="newValue">The new material.</param>
    /// <exception cref="InvalidOperationException">The window has a material but not <see cref="ExtendsContentIntoTitleBar"/>.</exception>
    protected virtual void OnBackdropTypeChanged(WindowBackdropType oldValue, WindowBackdropType newValue)
    {
        if (!_isLoaded)
        {
            return;
        }

        if (newValue == WindowBackdropType.None || ApplicationThemeManager.GetAppTheme() == ApplicationTheme.HighContrast)
        {
            _ = WindowBackdrop.RemoveBackdrop(this);
            Chrome.ClearValue(Microsoft.UI.Xaml.Controls.Control.BackgroundProperty);
            return;
        }

        if (!ExtendsContentIntoTitleBar)
        {
            throw new InvalidOperationException(
                $"Cannot apply backdrop effect if {nameof(ExtendsContentIntoTitleBar)} is false.");
        }

        if (!WindowBackdrop.IsSupported(newValue) || !WindowBackdrop.RemoveBackground(this))
        {
            return;
        }

        _ = WindowBackdrop.ApplyBackdrop(this, newValue);
    }

    /// <summary>Hides the title bar of Windows.</summary>
    /// <param name="oldValue">The earlier value.</param>
    /// <param name="newValue">The new value. Both values hide the title bar.</param>
    protected virtual void OnExtendsContentIntoTitleBarChanged(bool oldValue, bool newValue) => HideTitleBar();

    /// <summary>Applies the corners and the material when the content is first shown.</summary>
    /// <param name="sender">The root of the window.</param>
    /// <param name="e">The event data.</param>
    private void OnChromeLoaded(object sender, RoutedEventArgs e)
    {
        Chrome.Loaded -= OnChromeLoaded;
        _isLoaded = true;
        OnCornerPreferenceChanged(default, WindowCornerPreference);
        OnExtendsContentIntoTitleBarChanged(default, ExtendsContentIntoTitleBar);
        OnBackdropTypeChanged(default, WindowBackdropType);
    }
}
