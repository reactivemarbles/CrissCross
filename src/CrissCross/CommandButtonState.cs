// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Describes the observable execution state projected by command execution controls.</summary>
public enum CommandButtonState
{
    /// <summary>The command is ready and has not recently completed.</summary>
    Idle = 0,

    /// <summary>The command is currently executing.</summary>
    Executing = 1,

    /// <summary>The command completed successfully.</summary>
    Succeeded = 2,

    /// <summary>The command failed and has an associated error.</summary>
    Failed = 3,

    /// <summary>The command was cancelled before normal completion.</summary>
    Cancelled = 4,
}
