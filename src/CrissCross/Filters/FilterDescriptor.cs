// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Defines how a filter field is shown, edited, and compared.</summary>
[System.Diagnostics.DebuggerDisplay("FilterDescriptor: {Key}")]
public sealed class FilterDescriptor
{
    /// <summary>Formats filter display text.</summary>
#if NET8_0_OR_GREATER
    private static readonly System.Text.CompositeFormat DisplayTextFormat = System.Text.CompositeFormat.Parse("{0} {1} {2}");
#else
    private const string DisplayTextFormat = "{0} {1} {2}";
#endif

    /// <summary>Initializes a new instance of the <see cref="FilterDescriptor"/> class.</summary>
    /// <param name="key">The stable field identifier.</param>
    /// <param name="displayName">The field label shown to the user.</param>
    /// <param name="editorKind">The editor and its default set of operators.</param>
    public FilterDescriptor(string key, string displayName, FilterEditorKind editorKind)
        : this(key, displayName, editorKind, null, null, null, false) { }

    /// <summary>Initializes a new instance of the <see cref="FilterDescriptor"/> class.</summary>
    /// <param name="key">The stable field identifier.</param>
    /// <param name="displayName">The field label shown to the user.</param>
    /// <param name="editorKind">The editor used for this field.</param>
    /// <param name="supportedOperators">The available operators in order of preference. Null or empty uses the editor defaults.</param>
    public FilterDescriptor(
        string key,
        string displayName,
        FilterEditorKind editorKind,
        IReadOnlyList<FilterOperator>? supportedOperators)
        : this(key, displayName, editorKind, supportedOperators, null, null, false) { }

    /// <summary>Initializes a new instance of the <see cref="FilterDescriptor"/> class.</summary>
    /// <param name="key">The stable field identifier.</param>
    /// <param name="displayName">The field label shown to the user.</param>
    /// <param name="editorKind">The editor used for this field.</param>
    /// <param name="supportedOperators">The available operators in order of preference. Null or empty uses the editor defaults.</param>
    /// <param name="choices">The fixed values offered by an editor with a choice list, or null for no fixed list.</param>
    public FilterDescriptor(
        string key,
        string displayName,
        FilterEditorKind editorKind,
        IReadOnlyList<FilterOperator>? supportedOperators,
        IReadOnlyList<object?>? choices)
        : this(key, displayName, editorKind, supportedOperators, choices, null, false) { }

    /// <summary>Initializes a new instance of the <see cref="FilterDescriptor"/> class.</summary>
    /// <param name="key">The stable field identifier.</param>
    /// <param name="displayName">The field label shown to the user.</param>
    /// <param name="editorKind">The editor used for this field.</param>
    /// <param name="supportedOperators">The available operators in order of preference. Null or empty uses the editor defaults.</param>
    /// <param name="choices">The fixed values offered by an editor with a choice list, or null for no fixed list.</param>
    /// <param name="defaultValue">The initial filter value, or null to leave it unset.</param>
    public FilterDescriptor(
        string key,
        string displayName,
        FilterEditorKind editorKind,
        IReadOnlyList<FilterOperator>? supportedOperators,
        IReadOnlyList<object?>? choices,
        object? defaultValue)
        : this(key, displayName, editorKind, supportedOperators, choices, defaultValue, false) { }

    /// <summary>Initializes a new instance of the <see cref="FilterDescriptor"/> class.</summary>
    /// <param name="key">The stable field key.</param>
    /// <param name="displayName">The user-facing field name.</param>
    /// <param name="editorKind">The editor kind used by platform presenters.</param>
    /// <param name="supportedOperators">The available operators in order of preference. Null or empty uses the editor defaults.</param>
    /// <param name="choices">The fixed values offered by an editor with a choice list, or null for no fixed list.</param>
    /// <param name="defaultValue">The initial filter value, or null to leave it unset.</param>
    /// <param name="isRequired">Whether the filter needs a value before the application applies it.</param>
    public FilterDescriptor(
        string key,
        string displayName,
        FilterEditorKind editorKind,
        IReadOnlyList<FilterOperator>? supportedOperators,
        IReadOnlyList<object?>? choices,
        object? defaultValue,
        bool isRequired)
    {
        Key = key;
        DisplayName = displayName;
        EditorKind = editorKind;
        SupportedOperators = supportedOperators is { Count: > 0 }
            ? supportedOperators
            : GetDefaultOperators(editorKind);
        Choices = choices;
        DefaultValue = defaultValue;
        IsRequired = isRequired;
    }

    /// <summary>Gets the stable field key.</summary>
    public string Key { get; }

    /// <summary>Gets the user-facing field name.</summary>
    public string DisplayName { get; }

    /// <summary>Gets the editor kind used by platform presenters.</summary>
    public FilterEditorKind EditorKind { get; }

    /// <summary>Gets the supported comparison operators.</summary>
    public IReadOnlyList<FilterOperator> SupportedOperators { get; }

    /// <summary>Gets the optional explicit choices for enum-like fields.</summary>
    public IReadOnlyList<object?>? Choices { get; }

    /// <summary>Gets the optional default value.</summary>
    public object? DefaultValue { get; }

    /// <summary>Gets a value indicating whether the filter needs a value before the application applies it.</summary>
    public bool IsRequired { get; }

    /// <summary>Gets the first supported operator used when callers do not specify one.</summary>
    public FilterOperator DefaultOperator => SupportedOperators[0];

    /// <summary>Gets a value indicating whether explicit choices are available.</summary>
    public bool HasChoices => Choices is { Count: > 0 };

    /// <summary>Determines whether the descriptor supports the specified operator.</summary>
    /// <param name="operator">The operator to test.</param>
    /// <returns><c>true</c> when the operator is supported; otherwise, <c>false</c>.</returns>
    public bool SupportsOperator(FilterOperator @operator)
    {
        foreach (var supportedOperator in SupportedOperators)
        {
            if (supportedOperator == @operator)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Creates a removable filter token using the descriptor's default operator.</summary>
    /// <param name="value">The value to compare the field against.</param>
    /// <returns>A token with the field key, default operator, value, and display text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FilterToken CreateToken(object? value) => CreateToken(value, null, true);

    /// <summary>Creates a removable filter token using the supplied operator.</summary>
    /// <param name="value">The value to compare the field against.</param>
    /// <param name="operator">The comparison operator, or null to use the first supported operator.</param>
    /// <returns>A token with the field key, chosen operator and value, and display text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FilterToken CreateToken(object? value, FilterOperator? @operator) => CreateToken(value, @operator, true);

    /// <summary>Creates a filter token for this descriptor.</summary>
    /// <param name="value">The value to compare the field against.</param>
    /// <param name="operator">The comparison operator, or null to use the first supported operator.</param>
    /// <param name="isRemovable">Whether to let the user remove the token.</param>
    /// <returns>A token with the field key, chosen operator and value, and display text.</returns>
    /// <remarks>This method does not check an explicit operator against <see cref="SupportedOperators"/>.</remarks>
    public FilterToken CreateToken(object? value, FilterOperator? @operator, bool isRemovable)
    {
        var resolvedOperator = @operator ?? DefaultOperator;
        return new(Key, resolvedOperator, value, CreateDisplayText(resolvedOperator, value), isRemovable);
    }

    /// <summary>Creates display text for a filter value and operator.</summary>
    /// <param name="operator">The comparison operator.</param>
    /// <param name="value">The value to show after the comparison operator.</param>
    /// <returns>A label that joins the field name, comparison phrase, and formatted value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string CreateDisplayText(FilterOperator @operator, object? value) =>
        string.Format(
            CultureInfo.InvariantCulture,
            DisplayTextFormat,
            DisplayName,
            GetOperatorDisplayText(@operator),
            FormatValue(value));

    /// <summary>Gets the default operators for an editor kind.</summary>
    /// <param name="editorKind">The editor that sets the list of available comparisons.</param>
    /// <returns>A nonempty list with the default operator first.</returns>
    private static IReadOnlyList<FilterOperator> GetDefaultOperators(FilterEditorKind editorKind) =>
        editorKind switch
        {
            FilterEditorKind.Text =>
            [
                FilterOperator.Contains,
                FilterOperator.Equals,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith,],
            FilterEditorKind.Number =>
            [
                FilterOperator.Equals,
                FilterOperator.GreaterThan,
                FilterOperator.GreaterThanOrEqual,
                FilterOperator.LessThan,
                FilterOperator.LessThanOrEqual,],
            FilterEditorKind.Date or FilterEditorKind.DateTime =>
            [
                FilterOperator.Equals,
                FilterOperator.GreaterThanOrEqual,
                FilterOperator.LessThanOrEqual,],
            FilterEditorKind.DateRange => [FilterOperator.Between],
            _ => [FilterOperator.Equals],
        };

    /// <summary>Gets display text for an operator.</summary>
    /// <param name="operator">The comparison operator to describe.</param>
    /// <returns>A short comparison phrase, or the enum text for an unrecognized operator.</returns>
    private static string GetOperatorDisplayText(FilterOperator @operator) =>
        @operator switch
        {
            FilterOperator.Equals => "equals",
            FilterOperator.NotEquals => "does not equal",
            FilterOperator.Contains => "contains",
            FilterOperator.StartsWith => "starts with",
            FilterOperator.EndsWith => "ends with",
            FilterOperator.GreaterThan => "is greater than",
            FilterOperator.GreaterThanOrEqual => "is greater than or equal to",
            FilterOperator.LessThan => "is less than",
            FilterOperator.LessThanOrEqual => "is less than or equal to",
            FilterOperator.Between => "between",
            _ => @operator.ToString(),
        };

    /// <summary>Formats a filter value for display.</summary>
    /// <param name="value">The comparison value to display.</param>
    /// <returns>Culture-invariant text, or an empty string for null. Dates use the format <c>yyyy-MM-dd HH:mm</c>.</returns>
    private static string FormatValue(object? value) =>
        value switch
        {
            null => string.Empty,
            DateTime dateTime => dateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            DateTimeOffset dateTimeOffset => dateTimeOffset.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty,
        };
}
