// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button of a title bar. Its type selects the picture it shows.</summary>
/// <seealso cref="Button" />
[TemplateVisualState(Name = nameof(TitleBarButtonType.Unknown), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Minimize), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Close), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Maximize), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Restore), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Help), GroupName = ButtonTypeStates)]
[DebuggerDisplay("TitleBarButton: {ButtonType}")]
public partial class TitleBarButton : Button
{
    /// <summary>Property for <see cref="ButtonType"/>.</summary>
    public static readonly DependencyProperty ButtonTypeProperty = DependencyProperty.Register(
        nameof(ButtonType),
        typeof(TitleBarButtonType),
        typeof(TitleBarButton),
        new(TitleBarButtonType.Unknown, static (d, _) => ((TitleBarButton)d).UpdateButtonType()));

    /// <summary>Property for <see cref="ButtonsForeground"/>.</summary>
    public static readonly DependencyProperty ButtonsForegroundProperty = DependencyProperty.Register(
        nameof(ButtonsForeground),
        typeof(Brush),
        typeof(TitleBarButton),
        new(null, static (d, _) => ((TitleBarButton)d).UpdateForeground()));

    /// <summary>Property for <see cref="MouseOverButtonsForeground"/>.</summary>
    public static readonly DependencyProperty MouseOverButtonsForegroundProperty = DependencyProperty.Register(
        nameof(MouseOverButtonsForeground),
        typeof(Brush),
        typeof(TitleBarButton),
        new(null, static (d, _) => ((TitleBarButton)d).UpdateForeground()));

    /// <summary>Property for <see cref="RenderButtonsForeground"/>.</summary>
    public static readonly DependencyProperty RenderButtonsForegroundProperty = DependencyProperty.Register(
        nameof(RenderButtonsForeground),
        typeof(Brush),
        typeof(TitleBarButton),
        new(null));

    /// <summary>The visual states for the picture on the button.</summary>
    private const string ButtonTypeStates = "ButtonTypeStates";

    /// <summary>The background to show again when the pointer leaves.</summary>
    private object? _normalBackground;

    /// <summary>Initializes a new instance of the <see cref="TitleBarButton"/> class.</summary>
    public TitleBarButton() => DefaultStyleKey = typeof(TitleBarButton);

    /// <summary>Gets or sets the role of the button.</summary>
    /// <remarks>The role is also the command parameter.</remarks>
    public TitleBarButtonType ButtonType
    {
        get => (TitleBarButtonType)GetValue(ButtonTypeProperty);
        set => SetValue(ButtonTypeProperty, value);
    }

    /// <summary>Gets or sets the color of the picture.</summary>
    public Brush? ButtonsForeground
    {
        get => (Brush?)GetValue(ButtonsForegroundProperty);
        set => SetValue(ButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets the color of the picture while the pointer is over the button.</summary>
    /// <value>The brush, or <see langword="null"/> to keep <see cref="ButtonsForeground"/>.</value>
    public Brush? MouseOverButtonsForeground
    {
        get => (Brush?)GetValue(MouseOverButtonsForegroundProperty);
        set => SetValue(MouseOverButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets the color in which the picture is drawn now.</summary>
    public Brush? RenderButtonsForeground
    {
        get => (Brush?)GetValue(RenderButtonsForegroundProperty);
        set => SetValue(RenderButtonsForegroundProperty, value);
    }

    /// <summary>Gets a value indicating whether the button shows its hover colors.</summary>
    public bool IsHovered { get; private set; }

    /// <summary>Shows the hover colors.</summary>
    public void Hover()
    {
        if (IsHovered)
        {
            return;
        }

        IsHovered = true;
        _normalBackground = ReadLocalValue(BackgroundProperty);
        Background = MouseOverBackground;
        UpdateForeground();
    }

    /// <summary>Shows the normal colors.</summary>
    public void RemoveHover()
    {
        if (!IsHovered)
        {
            return;
        }

        IsHovered = false;
        if (_normalBackground is Brush brush)
        {
            Background = brush;
        }
        else
        {
            ClearValue(BackgroundProperty);
        }

        _normalBackground = null;
        UpdateForeground();
    }

    /// <summary>Clicks the button.</summary>
    public void InvokeClick()
    {
        if (FrameworkElementAutomationPeer.CreatePeerForElement(this).GetPattern(PatternInterface.Invoke)
            is not IInvokeProvider provider)
        {
            return;
        }

        provider.Invoke();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateButtonType();
        UpdateForeground();
    }

    /// <inheritdoc />
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        Hover();
    }

    /// <inheritdoc />
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        RemoveHover();
    }

    /// <inheritdoc />
    protected override void OnPointerCanceled(PointerRoutedEventArgs e)
    {
        base.OnPointerCanceled(e);
        RemoveHover();
    }

    /// <summary>Shows the picture of the role.</summary>
    private void UpdateButtonType()
    {
        CommandParameter = ButtonType;
        _ = VisualStateManager.GoToState(this, ButtonType.ToString(), false);
    }

    /// <summary>Selects the color of the picture.</summary>
    private void UpdateForeground() =>
        RenderButtonsForeground = IsHovered && MouseOverButtonsForeground is { } hover ? hover : ButtonsForeground;
}
