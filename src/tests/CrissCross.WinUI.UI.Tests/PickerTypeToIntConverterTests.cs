// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="PickerTypeToIntConverter"/>.</summary>
public sealed class PickerTypeToIntConverterTests
{
    /// <summary>A picker type and its index are converted into each other.</summary>
    /// <param name="pickerType">The picker type.</param>
    /// <param name="index">The index.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(PickerType.HSV, 0)]
    [Arguments(PickerType.HSL, 1)]
    public async Task Convert_WorksInBothDirections(PickerType pickerType, int index)
    {
        var converter = new PickerTypeToIntConverter();

        await Assert.That(converter.Convert(pickerType, typeof(int), string.Empty, string.Empty)).IsEqualTo(index);
        await Assert.That(converter.ConvertBack(index, typeof(PickerType), string.Empty, string.Empty)).IsEqualTo(pickerType);
    }
}
