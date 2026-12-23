// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures building each shared state model and the text it shows.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("StateModelBenchmark: {Count}")]
public class StateModelBenchmark
{
    /// <summary>The page size.</summary>
    private const int PageSize = 25;

    /// <summary>The number of rows.</summary>
    private const int RowCount = 1_000;

    /// <summary>The page to show.</summary>
    private const int PageIndex = 3;

    /// <summary>The start of the date range.</summary>
    private static readonly DateTimeOffset _start = new(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>The steps.</summary>
    private StepDescriptor[] _steps = null!;

    /// <summary>The items.</summary>
    private SegmentItem[] _items = null!;

    /// <summary>The chips.</summary>
    private ChipModel[] _chips = null!;

    /// <summary>The filters.</summary>
    private FilterExpression[] _filters = null!;

    /// <summary>The filter descriptions.</summary>
    private FilterDescriptor[] _descriptors = null!;

    /// <summary>The properties.</summary>
    private PropertyDescriptorModel[] _properties = null!;

    /// <summary>The messages.</summary>
    private ValidationMessage[] _messages = null!;

    /// <summary>Gets or sets the number of items in each model.</summary>
    [Params(0, 20)]
    public int Count { get; set; }

    /// <summary>Builds the inputs.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var keys = new string[Count];
        for (var index = 0; index < keys.Length; index++)
        {
            keys[index] = $"key{index}";
        }

        _steps = Array.ConvertAll(keys, static key => new StepDescriptor(key, key));
        _items = Array.ConvertAll(keys, static key => new SegmentItem(key, key));
        _chips = Array.ConvertAll(keys, static key => new ChipModel(key, key, new() { IsSelected = true }));
        _filters = Array.ConvertAll(keys, static key => new FilterExpression(key, FilterOperator.Equals, key));
        _descriptors = Array.ConvertAll(keys, static key => new FilterDescriptor(key, key, FilterEditorKind.Text));
        _properties = Array.ConvertAll(keys, static key => new PropertyDescriptorModel(key, key, new() { Value = key }));
        _messages = Array.ConvertAll(keys, static key => new ValidationMessage(key, key, key));
    }

    /// <summary>Builds a page position and its text.</summary>
    /// <returns>The text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string Pagination() => new PaginationState(PageIndex, PageSize, RowCount).SummaryText;

    /// <summary>Builds a date range and its text.</summary>
    /// <returns>The text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string DateRange() => new DateTimeRange(_start, _start.AddDays(1)).DisplayText;

    /// <summary>Builds a process value and its text.</summary>
    /// <returns>The text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ProcessValue() => new ProcessValueState("Flow", PageSize, "l/s", 0, RowCount).DisplayText;

    /// <summary>Builds a theme choice and its text.</summary>
    /// <returns>The text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string Theme() => new ThemePreferenceState(ThemeChoice.System, ThemeChoice.Dark).DisplayText;

    /// <summary>Builds a stepper and its text.</summary>
    /// <returns>The text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string Stepper() => new StepperState(_steps).ProgressText;

    /// <summary>Builds a segmented selection.</summary>
    /// <returns>The state.</returns>
    [Benchmark]
    public SegmentedSelectionState Segments() => new(_items, "key1");

    /// <summary>Builds a chip group.</summary>
    /// <returns>The state.</returns>
    [Benchmark]
    public ChipGroupState Chips() => new(_chips);

    /// <summary>Builds a filter panel and the page request for it.</summary>
    /// <returns>The request.</returns>
    [Benchmark]
    public PageRequest Filters() => new(0, PageSize, null, false, new DataFilterPanelState(_descriptors, _filters).ToSearchQueryState("text"));

    /// <summary>Builds a property grid with a search, and its text.</summary>
    /// <returns>The text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string PropertyGrid() => new PropertyGridState(_properties, "key1").SummaryText;

    /// <summary>Builds a validation summary and its text.</summary>
    /// <returns>The text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string Validation() => new ValidationSummaryState(_messages).SummaryText;
}
