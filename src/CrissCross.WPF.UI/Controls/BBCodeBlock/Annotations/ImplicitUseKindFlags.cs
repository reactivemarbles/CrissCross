// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode.Annotations;
#else
namespace CrissCross.WPF.UI.Controls.BBCode.Annotations;
#endif

/// <summary>Describes how a symbol is used implicitly.</summary>
[Flags]
internal enum ImplicitUseKindFlags
{
    /// <summary>No implicit use.</summary>
    None = 0,

    /// <summary>The symbol is accessed.</summary>
    Access = 1 << 0,

    /// <summary>The symbol is assigned.</summary>
    Assign = 1 << 1,

    /// <summary>The symbol is instantiated.</summary>
    InstantiatedWithFixedConstructorSignature = 1 << 2,

    /// <summary>The symbol is instantiated with any constructor signature.</summary>
    InstantiatedNoFixedConstructorSignature = 1 << 3,
}
