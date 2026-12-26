// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A settings store in memory.</summary>
[System.Diagnostics.DebuggerDisplay("TestStore: {_data.Count} entries")]
internal sealed class TestStore : IStore
{
    /// <summary>The saved values by identifier.</summary>
    private readonly Dictionary<string, Dictionary<string, object?>> _data = [with(StringComparer.Ordinal)];

    /// <summary>Gets the number of times that data was saved.</summary>
    internal int SaveCount { get; private set; }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<string> ListIds() => _data.Keys;

    /// <inheritdoc />
    public void SetData(string id, IDictionary<string, object?> values)
    {
        SaveCount++;
        _data[id] = new(values, StringComparer.Ordinal);
    }

    /// <inheritdoc />
    public IDictionary<string, object?> GetData(string id) =>
        _data.TryGetValue(id, out var values) ? values : new Dictionary<string, object?>();

    /// <inheritdoc />
    public void ClearData(string id) => _ = _data.Remove(id);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearAll() => _data.Clear();

    /// <summary>Reads one saved value.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="name">The name of the value.</param>
    /// <returns>The value, or null when nothing is saved.</returns>
    internal object? Read(string id, string name) => GetData(id).TryGetValue(name, out var value) ? value : null;
}
