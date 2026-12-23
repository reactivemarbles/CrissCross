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

/// <summary>Checks the <see cref="IconSourceElementConverter"/>.</summary>
public sealed class IconSourceElementConverterTests
{
    /// <summary>A value that is not an icon source passes through.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("icon")]
    [Arguments(null)]
    public async Task Convert_KeepsAnotherValue(object? value)
    {
        await Assert.That(new IconSourceElementConverter().Convert(value!, typeof(object), string.Empty, string.Empty)).IsSameReferenceAs(value);
        await Assert.That(IconSourceElementConverter.ConvertToIconElement(null!, value!)).IsSameReferenceAs(value);
    }
}
