// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Describes the comparison operator represented by a search or filter token.</summary>
public enum FilterOperator
{
    /// <summary>The field value equals the token value.</summary>
    Equals = 0,

    /// <summary>The field value does not equal the token value.</summary>
    NotEquals = 1,

    /// <summary>The field value contains the token value.</summary>
    Contains = 2,

    /// <summary>The field value starts with the token value.</summary>
    StartsWith = 3,

    /// <summary>The field value ends with the token value.</summary>
    EndsWith = 4,

    /// <summary>The field value is greater than the token value.</summary>
    GreaterThan = 5,

    /// <summary>The field value is greater than or equal to the token value.</summary>
    GreaterThanOrEqual = 6,

    /// <summary>The field value is less than the token value.</summary>
    LessThan = 7,

    /// <summary>The field value is less than or equal to the token value.</summary>
    LessThanOrEqual = 8,

    /// <summary>The field value falls between the token value range.</summary>
    Between = 9,
}
