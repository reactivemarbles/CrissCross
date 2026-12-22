// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Stands in for a signal source, and answers each search with a point whose index is the length of the method's name.</summary>
public class SourceStandIn : DispatchProxy
{
    /// <inheritdoc/>
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) => new DataPoint(0, 0, targetMethod?.Name.Length ?? 0);
}
