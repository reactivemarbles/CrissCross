// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Shell;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps a window's content within the usable area when custom window chrome extends beyond it.</summary>
/// <remarks>
/// Place this border around the content presenter in a window template that uses <see cref="WindowChrome"/>.
/// The border adds padding when the window is maximized. The window style does not need a separate margin trigger for that state.
/// </remarks>
/// <example>
/// <code lang="xml">
/// &lt;Style
///     x:Key="MyWindowCustomStyle"
///     BasedOn="{StaticResource {x:Type Window}}"
///     TargetType="{x:Type controls:FluentWindow}"&gt;
///     &lt;Setter Property="Template" &gt;
///         &lt;Setter.Value&gt;
///             &lt;ControlTemplate TargetType="{x:Type Window}"&gt;
///                 &lt;AdornerDecorator&gt;
///                     &lt;controls:ClientAreaBorder
///                         Background="{TemplateBinding Background}"
///                         BorderBrush="{TemplateBinding BorderBrush}"
///                         BorderThickness="{TemplateBinding BorderThickness}"&gt;
///                         &lt;ContentPresenter x:Name="ContentPresenter" /&gt;
///                     &lt;/controls:ClientAreaBorder&gt;
///                 &lt;/AdornerDecorator&gt;
///             &lt;/ControlTemplate&gt;
///         &lt;/Setter.Value&gt;
///     &lt;/Setter&gt;
/// &lt;/Style&gt;
/// </code>
/// </example>
[DebuggerDisplay("{ToString(),nq}")]
public class ClientAreaBorder : System.Windows.Controls.Border, IThemeControl
{
    /// <summary>Stores the system resize border thickness in device-independent units.</summary>
    private static Thickness? _resizeFrameBorderThickness;

    /// <summary>Stores the resize border thickness plus the extra window chrome padding.</summary>
    private static Thickness? _windowChromeNonClientFrameThickness;

    /// <summary>Caches the per-instance padded border metrics.</summary>
    private readonly Lazy<Thickness> _paddedBorderThickness;

    /// <summary>Tracks changes to the attached window's state.</summary>
    private IDisposable? _windowStateChangedSubscription;

    /// <summary>Tracks when the attached window starts closing.</summary>
    private IDisposable? _windowClosingSubscription;

    /// <summary>Records whether the border set the window's fallback brush.</summary>
    private bool _borderBrushApplied;

    /// <summary>Tracks the window whose events this border listens to.</summary>
    private System.Windows.Window? _oldWindow;

    /// <summary>Initializes a new instance of the <see cref="ClientAreaBorder"/> class.</summary>
    public ClientAreaBorder()
    {
        _paddedBorderThickness = new(CreatePaddedBorderThickness);
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        ApplicationThemeManager.Changed += OnThemeChanged;
    }

    /// <summary>Gets the cached horizontal and vertical system resize frame widths in device-independent units.</summary>
    /// <remarks>These widths correspond to the Windows resize frame metrics <c>SM_CXFRAME</c> and <c>SM_CYFRAME</c>.</remarks>
    public static Thickness ResizeFrameBorderThickness =>
        _resizeFrameBorderThickness ??= new Thickness(
            SystemParameters.ResizeFrameVerticalBorderWidth,
            SystemParameters.ResizeFrameHorizontalBorderHeight,
            SystemParameters.ResizeFrameVerticalBorderWidth,
            SystemParameters.ResizeFrameHorizontalBorderHeight);

    /// <summary>Gets or sets the application theme used when choosing the fallback window border brush.</summary>
    public ApplicationTheme ApplicationTheme { get; set; } = ApplicationTheme.Unknown;

    /// <summary>Gets the system's extra window frame padding in device-independent units.</summary>
    /// <remarks>This border reads the <c>SM_CXPADDEDBORDER</c> metric and converts it using the display scale.</remarks>
    public Thickness PaddedBorderThickness => _paddedBorderThickness.Value;

    /// <summary>Gets the padding that offsets the non-client frame when the window is maximized.</summary>
    /// <remarks>
    /// The value adds the resize frame and padded border metrics so the maximized window's content can fill the usable screen.
    /// Windows does not report the combined value directly.
    /// </remarks>
    public Thickness WindowChromeNonClientFrameThickness =>
        _windowChromeNonClientFrameThickness ??= new Thickness(
            ResizeFrameBorderThickness.Left + PaddedBorderThickness.Left,
            ResizeFrameBorderThickness.Top + PaddedBorderThickness.Top,
            ResizeFrameBorderThickness.Right + PaddedBorderThickness.Right,
            ResizeFrameBorderThickness.Bottom + PaddedBorderThickness.Bottom);

    /// <inheritdoc />
    protected override void OnVisualParentChanged(DependencyObject oldParent)
    {
        base.OnVisualParentChanged(oldParent);

        if (_oldWindow is not null)
        {
            _windowStateChangedSubscription?.Dispose();
            _windowClosingSubscription?.Dispose();
        }

        var newWindow = (System.Windows.Window?)System.Windows.Window.GetWindow(this);

        if (newWindow is not null)
        {
            _windowStateChangedSubscription?.Dispose();
            _windowStateChangedSubscription = EventSignal
                .From<EventHandler, EventArgs>(
                    static handler => handler.Invoke,
                    handler => newWindow.StateChanged += handler,
                    handler => newWindow.StateChanged -= handler)
                .Subscribe(e => OnWindowStateChanged(newWindow, e));
            _windowClosingSubscription = EventSignal
                .From<CancelEventHandler, CancelEventArgs>(
                    static handler => handler.Invoke,
                    handler => newWindow.Closing += handler,
                    handler => newWindow.Closing -= handler)
                .Subscribe(OnWindowClosing);
        }

        _oldWindow = newWindow;

        ApplyDefaultWindowBorder();
    }

    /// <summary>Creates the padded-border metrics for the current window DPI.</summary>
    /// <returns>The padded-border metrics in device-independent units.</returns>
    private Thickness CreatePaddedBorderThickness()
    {
        var paddedBorder = User32.GetSystemMetrics(User32.SM.CXPADDEDBORDER);
        var (factorX, factorY) = GetDpi();
        var frameSize = new Size(paddedBorder, paddedBorder);
        var frameSizeInDips = new Size(frameSize.Width / factorX, frameSize.Height / factorY);
        return new(
            frameSizeInDips.Width,
            frameSizeInDips.Height,
            frameSizeInDips.Width,
            frameSizeInDips.Height);
    }

    /// <summary>Records the new theme and refreshes the fallback brush if the border set it.</summary>
    /// <param name="sender">The source of the theme change.</param>
    /// <param name="args">The new application theme.</param>
    private void OnThemeChanged(object? sender, ThemeChangedEventArgs args)
    {
        ApplicationTheme = args.CurrentApplicationTheme;

        if (!_borderBrushApplied || _oldWindow is null)
        {
            return;
        }

        ApplyDefaultWindowBorder();
    }

    /// <summary>Stops listening for theme changes and window closing when the window starts closing.</summary>
    /// <param name="eventArgs">The close notification. The handler does not inspect whether closing was cancelled.</param>
    private void OnWindowClosing(CancelEventArgs eventArgs)
    {
        _ = eventArgs;

        ApplicationThemeManager.Changed -= OnThemeChanged;
        if (_oldWindow is null)
        {
            return;
        }

        _windowClosingSubscription?.Dispose();
    }

    /// <summary>Applies frame padding when maximized and clears the padding in other states.</summary>
    /// <param name="window">The attached window whose state controls the padding.</param>
    /// <param name="eventArgs">The state-change notification. The handler reads the state from the window.</param>
    private void OnWindowStateChanged(System.Windows.Window window, EventArgs eventArgs)
    {
        _ = eventArgs;

        Padding = window.WindowState switch
        {
            WindowState.Maximized => WindowChromeNonClientFrameThickness,
            _ => default,
        };
    }

    /// <summary>Sets a themed one-unit border on the attached window on versions before Windows 11.</summary>
    private void ApplyDefaultWindowBorder()
    {
        if (Win32.Utilities.IsOSWindows11OrNewer || _oldWindow is null)
        {
            return;
        }

        _borderBrushApplied = true;
        _oldWindow.BorderThickness = new(1);
        _oldWindow.BorderBrush = new SolidColorBrush(
            ApplicationTheme == ApplicationTheme.Light
                ? Color.FromArgb(0xFF, 0x7A, 0x7A, 0x7A)
                : Color.FromArgb(0xFF, 0x3A, 0x3A, 0x3A));
    }

    /// <summary>Reads the display scale for this visual, or the system scale if the visual is not connected.</summary>
    /// <returns>The horizontal and vertical ratios of device pixels to device-independent units.</returns>
    private (double FactorX, double FactorY) GetDpi()
    {
        if (PresentationSource.FromVisual(this) is { } source)
        {
            return (
                source.CompositionTarget.TransformToDevice.M11, // Possible null reference
                source.CompositionTarget.TransformToDevice.M22);
        }

        var systemDPi = DpiHelper.GetSystemDpi();

        return (systemDPi.DpiScaleX, systemDPi.DpiScaleY);
    }
}
