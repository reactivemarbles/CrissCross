// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Inherited from the Button, adding SymbolRegular.</summary>
/// <remarks>
/// The <see cref="Button"/> class inherits from the base <see cref="Microsoft.UI.Xaml.Controls.Button"/> class.
/// </remarks>
/// <example>
/// <code lang="xml">
/// &lt;ui:Button
///     Appearance="Primary"
///     Content="WinUI button with font icon"
///     Icon="{ui:SymbolIcon Symbol=Fluent24}" /&gt;
/// </code>
/// <code lang="xml">
/// &lt;ui:Button
///     Appearance="Primary"
///     Content="WinUI button with font icon"
///     Icon="{ui:FontIcon '&#x1F308;'}" /&gt;
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class Button : Microsoft.UI.Xaml.Controls.Button, IAppearanceControl, IIconControl
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(Button),
        new(null, static (d, _) => ((Button)d).UpdateIconState()));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(ControlAppearance),
        typeof(Button),
        new(ControlAppearance.Secondary, static (d, e) => ((Button)d).GetBrushes().Apply((ControlAppearance)e.NewValue)));

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register(
        nameof(MouseOverBackground),
        typeof(Brush),
        typeof(Button),
        new(null));

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly DependencyProperty MouseOverBorderBrushProperty = DependencyProperty.Register(
        nameof(MouseOverBorderBrush),
        typeof(Brush),
        typeof(Button),
        new(null));

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly DependencyProperty PressedForegroundProperty = DependencyProperty.Register(
        nameof(PressedForeground),
        typeof(Brush),
        typeof(Button),
        new(null));

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register(
        nameof(PressedBackground),
        typeof(Brush),
        typeof(Button),
        new(null));

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly DependencyProperty PressedBorderBrushProperty = DependencyProperty.Register(
        nameof(PressedBorderBrush),
        typeof(Brush),
        typeof(Button),
        new(null));

    /// <summary>The brushes of the current appearance.</summary>
    private AppearanceBrushes? _brushes;

    /// <summary>Initializes a new instance of the <see cref="Button"/> class.</summary>
    public Button() => DefaultStyleKey = typeof(Button);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateIconState();
    }

    /// <summary>Gets the brushes of the current appearance.</summary>
    /// <returns>The brushes.</returns>
    private AppearanceBrushes GetBrushes() => _brushes ??= new(
        this,
        ButtonAppearance.GetKey,
        BackgroundProperty,
        MouseOverBackgroundProperty,
        PressedBackgroundProperty,
        ForegroundProperty,
        PressedForegroundProperty,
        BorderBrushProperty,
        PressedBorderBrushProperty);

    /// <summary>Shows the icon, the content or both.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() => IconStates.Update(this, Icon, Content);
}
