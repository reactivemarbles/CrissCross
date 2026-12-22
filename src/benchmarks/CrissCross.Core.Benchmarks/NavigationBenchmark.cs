// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Tests;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures navigation without a UI framework.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NavigationBenchmark")]
public class NavigationBenchmark : IDisposable
{
    /// <summary>The host.</summary>
    private EngineHost _host = null!;

    /// <summary>The first page.</summary>
    private PageViewModel _first = null!;

    /// <summary>The second page.</summary>
    private PageViewModel _second = null!;

    /// <summary>The first view.</summary>
    private RecordingView _firstView = null!;

    /// <summary>The second view.</summary>
    private RecordingView _secondView = null!;

    /// <summary>The journal.</summary>
    private List<string> _journal = null!;

    /// <summary>Opens the first page.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _host = EngineHost.Create();
        _first = new();
        _second = new();
        _firstView = new();
        _secondView = new();
        _journal = [];
        _host.Engine.Navigate(_first, _firstView, null, resetHistory: true);
    }

    /// <summary>Removes the host.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Goes to the second page and back.</summary>
    /// <returns>The page returned to.</returns>
    [Benchmark]
    public IRxObject? ForwardAndBack()
    {
        _host.Engine.Navigate(_second, _secondView, null, resetHistory: false);
        return _host.Engine.NavigateBack(null);
    }

    /// <summary>Asks to go back when there is nowhere to go.</summary>
    /// <returns>Nothing.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? BackWithoutHistory() => _host.Engine.NavigateBack(null);

    /// <summary>Records two entries, moves back and clears the journal.</summary>
    /// <returns>The current index.</returns>
    [Benchmark]
    public int Journal()
    {
        var index = -1;
        NavigationJournal.Record(_journal, ref index, "first");
        NavigationJournal.Record(_journal, ref index, "second");
        _ = NavigationJournal.TryMoveBack(_journal, index, out index, out _);
        NavigationJournal.Clear(_journal, ref index);
        return index;
    }

    /// <summary>Removes the host and its pages.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _host.Dispose();
        _first.Dispose();
        _second.Dispose();
        _firstView.Dispose();
        _secondView.Dispose();
    }
}
