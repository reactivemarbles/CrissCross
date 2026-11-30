// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Describes the editor surface used by a descriptor-driven data filter field.</summary>
public enum FilterEditorKind
{
    /// <summary>A free text editor.</summary>
    Text = 0,

    /// <summary>A numeric editor.</summary>
    Number = 1,

    /// <summary>A boolean editor.</summary>
    Boolean = 2,

    /// <summary>An explicit choice editor.</summary>
    Enum = 3,

    /// <summary>A date-only editor.</summary>
    Date = 4,

    /// <summary>A date and time editor.</summary>
    DateTime = 5,

    /// <summary>A date and time range editor.</summary>
    DateRange = 6,

    /// <summary>A consumer-provided editor template.</summary>
    Custom = 7,
}
