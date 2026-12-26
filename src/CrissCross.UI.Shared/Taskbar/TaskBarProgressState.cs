// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.TaskBar;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.TaskBar;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.TaskBar;
#else
namespace CrissCross.WPF.UI.TaskBar;
#endif

/// <summary>Specifies the state of the progress indicator in the Windows task bar.</summary>
[Flags]
public enum TaskBarProgressState
{
    /// <summary>No progress indicator is displayed in the task bar area.</summary>
    None = 0x0,

    /// <summary>A pulsing green (W10) or gray (W11) indicator is displayed in the task bar area.</summary>
    Indeterminate = 1 << 0,

    /// <summary>A green progress indicator is displayed in the task bar area.</summary>
    Normal = 1 << 1,

    /// <summary>A red progress indicator is displayed in the task bar area.</summary>
    Error = 1 << 2,

    /// <summary>A yellow progress indicator is displayed in the task bar area.</summary>
    Paused = 1 << 3,
}
