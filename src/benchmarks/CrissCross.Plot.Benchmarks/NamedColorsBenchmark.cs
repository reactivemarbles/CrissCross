// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.NamedColors;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures listing named colors through generated code, and through the reflection used for tables defined elsewhere.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NamedColorsBenchmark")]
public class NamedColorsBenchmark
{
    /// <summary>A built-in table, which the source generator covers.</summary>
    private readonly WebColors _generated = new();

    /// <summary>The same colors through a type that the generator does not cover.</summary>
    private readonly DerivedWebColors _reflected = new();

    /// <summary>Lists 148 colors through generated code.</summary>
    /// <returns>The colors.</returns>
    [Benchmark(Baseline = true)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color[] Generated() => _generated.GetAllColors();

    /// <summary>Lists 148 colors by reflection.</summary>
    /// <returns>The colors.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color[] Reflected() => _reflected.GetAllColors();

    /// <summary>Lists every named color with its name.</summary>
    /// <returns>The names and colors.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public List<(string Name, Color Value)> Named() => Colors.GetNamedColors();

    /// <summary>A table derived outside the library.</summary>
    private sealed class DerivedWebColors : WebColors;
}
