// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeButton = Microsoft.UI.Xaml.Controls.Button;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Adds icon content to a standard button.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class AppBarButton : NativeButton
{
    /// <summary>Initializes a new instance of the <see cref="AppBarButton"/> class.</summary>
    public AppBarButton() => DefaultStyleKey = typeof(AppBarButton);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Sets the icon.</summary>
    /// <param name="d">The d.</param>
    /// <param name="e">
    /// The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.
    /// </param>
    private static void SetIcon(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not AppBarButton appBarButton)
        {
            return;
        }

        appBarButton.IconData = AppBarIconGeometry.Create((AppBarIcons)e.NewValue);
    }
}
