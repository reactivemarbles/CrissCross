// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Notifies class about being navigated.</summary>
public interface INavigationAware
{
    /// <summary>Method triggered when the class is navigated.</summary>
    void OnNavigatedTo();

    /// <summary>Method triggered when the navigation leaves the current class.</summary>
    void OnNavigatedFrom();
}
