// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Used to highlight an item, attract attention or flag status.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:Badge Appearance="Secondary"&gt;
///     &lt;TextBox Text="Hello" /&gt;
/// &lt;/ui:Badge&gt;
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class Badge : Microsoft.UI.Xaml.Controls.ContentControl, IAppearanceControl
{
    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(ControlAppearance),
        typeof(Badge),
        new(ControlAppearance.Primary, static (d, _) => ((Badge)d).ApplyAppearance()));

    /// <summary>The brushes of the current appearance.</summary>
    private AppearanceBrushes? _brushes;

    /// <summary>Initializes a new instance of the <see cref="Badge"/> class.</summary>
    public Badge() => DefaultStyleKey = typeof(Badge);

    /// <inheritdoc />
    public ControlAppearance Appearance
    {
        get => (ControlAppearance)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Colors the badge for its appearance.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyAppearance() =>
        (_brushes ??= new(this, BadgeAppearance.GetKey, BackgroundProperty, ForegroundProperty, BorderBrushProperty)).Apply(Appearance);
}
