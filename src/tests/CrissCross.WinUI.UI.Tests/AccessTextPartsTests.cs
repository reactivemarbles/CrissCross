// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="AccessTextParts"/> finds the access key.</summary>
public sealed class AccessTextPartsTests
{
    /// <summary>The first single underscore marks the key. Two underscores stand for one, and later single ones are text.</summary>
    /// <param name="source">The string.</param>
    /// <param name="text">The expected text.</param>
    /// <param name="index">The expected position of the key.</param>
    /// <param name="key">The expected key.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, "", -1, "")]
    [Arguments("", "", -1, "")]
    [Arguments("Save", "Save", -1, "")]
    [Arguments("_Save", "Save", 0, "S")]
    [Arguments("E_xit", "Exit", 1, "X")]
    [Arguments("my__file", "my_file", -1, "")]
    [Arguments("a__b_c", "a_bc", 3, "C")]
    [Arguments("___a", "_a", 1, "A")]
    [Arguments("_Open file_name", "Open file_name", 0, "O")]
    [Arguments("_Open file__name", "Open file_name", 0, "O")]
    [Arguments("Save_", "Save_", -1, "")]
    [Arguments("_Save_", "Save_", 0, "S")]
    [Arguments("_", "_", -1, "")]
    [Arguments("__", "_", -1, "")]
    public async Task Parse_FindsTheKey(string? source, string text, int index, string key)
    {
        var parts = AccessTextParts.Parse(source);

        await Assert.That(parts).IsEqualTo(new(text, index));
        await Assert.That(parts.Key).IsEqualTo(key);
    }
}
