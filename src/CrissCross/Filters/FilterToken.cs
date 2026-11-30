// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Represents a removable or fixed filter chip/token used by search and filter controls.</summary>
/// <param name="field">The stable field key represented by the token.</param>
/// <param name="operator">The comparison operator represented by the token.</param>
/// <param name="value">The field value represented by the token.</param>
/// <param name="displayText">The user-facing text shown for the token.</param>
/// <param name="isRemovable">A value indicating whether the user may remove the token.</param>
/// <param name="icon">Optional icon content or key used by a platform template.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="FilterToken"/> class.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("FilterToken: {Field}")]
public sealed class FilterToken(
    string field,
    FilterOperator @operator,
    object? value,
    string displayText,
    bool isRemovable = true,
    object? icon = null)
{
    /// <summary>Formats a stable filter token key.</summary>
#if NET8_0_OR_GREATER
    private static readonly System.Text.CompositeFormat KeyFormat = System.Text.CompositeFormat.Parse("{0}:{1}:{2}");
#else
    private const string KeyFormat = "{0}:{1}:{2}";
#endif

    /// <summary>Gets the stable field key represented by the token.</summary>
    public string Field { get; } = field;

    /// <summary>Gets the comparison operator represented by the token.</summary>
    public FilterOperator Operator { get; } = @operator;

    /// <summary>Gets the field value represented by the token.</summary>
    public object? Value { get; } = value;

    /// <summary>Gets the user-facing text shown for the token.</summary>
    public string DisplayText { get; } = displayText;

    /// <summary>Gets a value indicating whether the user may remove the token.</summary>
    public bool IsRemovable { get; } = isRemovable;

    /// <summary>Gets optional icon content or key used by a platform template.</summary>
    public object? Icon { get; } = icon;

    /// <summary>Gets a stable key for equality-aware UI reconciliation.</summary>
    public string Key => string.Format(
        System.Globalization.CultureInfo.InvariantCulture,
        KeyFormat,
        Field,
        Operator,
        Value);
}
