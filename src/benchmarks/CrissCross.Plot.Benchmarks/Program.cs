// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using BenchmarkDotNet.Running;
using CrissCross.Plot.Core.Benchmarks;

_ = BenchmarkSwitcher.FromAssembly(typeof(PlotRenderBenchmark).Assembly).Run(args);
