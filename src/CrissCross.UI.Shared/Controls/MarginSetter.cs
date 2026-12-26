// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using System.Windows.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Applies a shared margin to the direct children of a panel when it loads.</summary>
public static class MarginSetter
{
    /// <summary>The margin property.</summary>
    public static readonly DependencyProperty MarginProperty = DependencyProperty.RegisterAttached(
        "Margin",
        typeof(Thickness),
        typeof(MarginSetter),
        CreateMarginMetadata());

    /// <summary>Reads the margin attached to an object.</summary>
    /// <param name="obj">The object to read.</param>
    /// <returns>The attached margins for each side, or zero on every side by default.</returns>
    /// <exception cref="ArgumentNullException">The object is null.</exception>
    public static Thickness GetMargin(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Thickness)obj.GetValue(MarginProperty);
    }

    /// <summary>Registers margin application for the panel's loaded event.</summary>
    /// <param name="sender">The object with the attached property. Objects other than panels are ignored.</param>
    /// <param name="e">The property change data. The load handler reads the margin from the panel.</param>
    public static void MarginChangedCallback(object sender, DependencyPropertyChangedEventArgs e)
    {
        // Make sure this is put on a panel
        if (sender is not Panel panel)
        {
            return;
        }

        panel.Loaded += Panel_Loaded;
    }

    /// <summary>Sets the attached margin without changing the object's own layout margin.</summary>
    /// <param name="obj">The object to update, normally a panel.</param>
    /// <param name="value">The margins to apply to each child when the panel loads.</param>
    /// <exception cref="ArgumentNullException">The object is null.</exception>
    public static void SetMargin(DependencyObject obj, Thickness value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(MarginProperty, value);
    }

    /// <summary>Creates the platform-specific margin metadata.</summary>
    /// <returns>The attached margin property metadata.</returns>
#if CRISSCROSS_WINUI
    private static PropertyMetadata CreateMarginMetadata()
#else
    private static UIPropertyMetadata CreateMarginMetadata()
#endif
    {
#if CRISSCROSS_WINUI
        return new(default(Thickness), MarginChangedCallback);
#else
        return new(default(Thickness), MarginChangedCallback);
#endif
    }

    /// <summary>Sets the margin on each direct child that supports layout.</summary>
    /// <param name="sender">The panel that loaded.</param>
    /// <param name="e">The load event data, which the handler does not read.</param>
    private static void Panel_Loaded(object sender, RoutedEventArgs e)
    {
        if (sender is not Panel panel)
        {
            return;
        }

        // Go over the children and set margin for them:
        foreach (var child in panel.Children)
        {
            if (child is not FrameworkElement fe)
            {
                continue;
            }

            fe.Margin = GetMargin(panel);
        }
    }
}
