// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Tells how the user answered a message box that a view or view model requested.</summary>
public enum MessageBoxResult
{
    /// <summary>There is no answer, because the window closed first.</summary>
    None = 0,

    /// <summary>The user chose OK.</summary>
    OK = 1,

    /// <summary>The user chose Cancel or dismissed the message box.</summary>
    Cancel = 2,

    /// <summary>The user chose Yes.</summary>
    Yes = 6,

    /// <summary>The user chose No.</summary>
    No = 7,
}
