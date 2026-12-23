// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Selects the buttons of a message box that a view or view model requests.</summary>
public enum MessageBoxButton
{
    /// <summary>An OK button.</summary>
    OK = 0,

    /// <summary>An OK and a Cancel button.</summary>
    OKCancel = 1,

    /// <summary>A Yes, a No and a Cancel button.</summary>
    YesNoCancel = 3,

    /// <summary>A Yes and a No button.</summary>
    YesNo = 4,
}
