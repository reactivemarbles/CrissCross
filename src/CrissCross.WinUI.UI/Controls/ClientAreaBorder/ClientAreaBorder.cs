// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Surrounds the content of a window and keeps it on the screen while the window is maximized.</summary>
/// <remarks>
/// Place this border at the root of a window's content. Windows keeps most maximized windows inside the usable screen; the
/// border adds padding only when the window extends past it. Before Windows 11 it also draws a thin line around the window.
/// </remarks>
/// <example>
/// <code lang="xml">
/// &lt;ControlTemplate TargetType="controls:WindowChrome"&gt;
///     &lt;controls:ClientAreaBorder
///         Background="{TemplateBinding Background}"
///         BorderBrush="{TemplateBinding BorderBrush}"
///         BorderThickness="{TemplateBinding BorderThickness}"&gt;
///         &lt;ContentPresenter Content="{TemplateBinding Content}" /&gt;
///     &lt;/controls:ClientAreaBorder&gt;
/// &lt;/ControlTemplate&gt;
/// </code>
/// </example>
[TemplateVisualState(Name = SystemBorderState, GroupName = BorderStates)]
[TemplateVisualState(Name = DefaultBorderState, GroupName = BorderStates)]
[DebuggerDisplay("ClientAreaBorder: {ApplicationTheme}")]
public partial class ClientAreaBorder : ContentControl, IThemeControl
{
    /// <summary>The major version of Windows 10 and 11.</summary>
    private const int WindowsVersion = 10;

    /// <summary>The first build of Windows 11, which draws its own border.</summary>
    private const int Windows11Build = 22_000;

    /// <summary>The DPI of a monitor that is not scaled.</summary>
    private const uint DefaultDpi = 96;

    /// <summary>The visual states for the border.</summary>
    private const string BorderStates = "BorderStates";

    /// <summary>The state in which Windows draws the border.</summary>
    private const string SystemBorderState = "SystemBorder";

    /// <summary>The state in which the control draws a thin border.</summary>
    private const string DefaultBorderState = "DefaultBorder";

    /// <summary>The frame of the window around this border.</summary>
    private AppWindow? _window;

    /// <summary>Initializes a new instance of the <see cref="ClientAreaBorder"/> class.</summary>
    public ClientAreaBorder()
    {
        DefaultStyleKey = typeof(ClientAreaBorder);
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<ClientAreaBorder>(static element => element.OnUnloaded());
    }

    /// <summary>Gets the size of the resize frame that Windows puts around a window, in effective pixels.</summary>
    /// <remarks>These sizes are the system metrics <c>SM_CXFRAME</c> and <c>SM_CYFRAME</c>.</remarks>
    public static Thickness ResizeFrameBorderThickness
    {
        get
        {
            var width = NativeMethods.GetSystemMetricsForDpi(NativeMethods.ResizeFrameWidth, DefaultDpi);
            var height = NativeMethods.GetSystemMetricsForDpi(NativeMethods.ResizeFrameHeight, DefaultDpi);
            return new(width, height, width, height);
        }
    }

    /// <summary>Gets the application theme.</summary>
    public ApplicationTheme ApplicationTheme { get; private set; }

    /// <summary>Gets the padding that Windows adds around the resize frame, in effective pixels.</summary>
    /// <remarks>This size is the system metric <c>SM_CXPADDEDBORDER</c>.</remarks>
    public Thickness PaddedBorderThickness =>
        new(NativeMethods.GetSystemMetricsForDpi(NativeMethods.PaddedBorder, DefaultDpi));

    /// <summary>Gets the size of the whole frame around a window: the resize frame and its padding.</summary>
    public Thickness WindowChromeNonClientFrameThickness => Add(ResizeFrameBorderThickness, PaddedBorderThickness);

    /// <summary>Adds the sides of two frames.</summary>
    /// <param name="first">The first frame.</param>
    /// <param name="second">The second frame.</param>
    /// <returns>The size of both frames together.</returns>
    internal static Thickness Add(Thickness first, Thickness second) =>
        new(first.Left + second.Left, first.Top + second.Top, first.Right + second.Right, first.Bottom + second.Bottom);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        var state = OperatingSystem.IsWindowsVersionAtLeast(WindowsVersion, 0, Windows11Build) ? SystemBorderState : DefaultBorderState;
        _ = VisualStateManager.GoToState(this, state, false);
    }

    /// <summary>Starts following the theme and the window.</summary>
    /// <param name="sender">This border.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Detach();
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        ApplicationThemeManager.Changed += OnThemeChanged;
        _window = WindowLocator.GetAppWindow(this);
        if (_window is null)
        {
            return;
        }

        _window.Changed += OnWindowChanged;
        UpdatePadding(_window);
    }

    /// <summary>Stops following the theme and the window.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded() => Detach();

    /// <summary>Removes the event handlers.</summary>
    private void Detach()
    {
        ApplicationThemeManager.Changed -= OnThemeChanged;
        if (_window is null)
        {
            return;
        }

        _window.Changed -= OnWindowChanged;
        _window = null;
    }

    /// <summary>Records the new theme.</summary>
    /// <param name="sender">The source of the change.</param>
    /// <param name="args">The new theme.</param>
    private void OnThemeChanged(object? sender, ThemeChangedEventArgs args) => ApplicationTheme = args.CurrentApplicationTheme;

    /// <summary>Updates the padding when the window changes its size or state.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">What changed.</param>
    private void OnWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (!args.DidSizeChange && !args.DidPresenterChange)
        {
            return;
        }

        UpdatePadding(sender);
    }

    /// <summary>Adds the padding that the maximized window needs.</summary>
    /// <param name="window">The frame of the window.</param>
    private void UpdatePadding(AppWindow window)
    {
        if (!WindowLocator.IsMaximized(window))
        {
            Padding = default;
            return;
        }

        var workArea = DisplayArea.GetFromWindowId(window.Id, DisplayAreaFallback.Nearest).WorkArea;
        Padding = WindowPlacement.GetMaximizedPadding(
            window.ClientSize,
            new(workArea.Width, workArea.Height),
            XamlRoot?.RasterizationScale ?? 1);
    }
}
