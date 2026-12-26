// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="ContentMarginConverter"/>.</summary>
public sealed class ContentMarginConverterTests
{
    /// <summary>Only content that shows something gets the margin.</summary>
    /// <param name="value">The content.</param>
    /// <param name="hasMargin">Whether the content gets the margin.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("text", true)]
    [Arguments(0, true)]
    [Arguments("", false)]
    [Arguments(null, false)]
    public async Task Convert_NeedsContent(object? value, bool hasMargin)
    {
        var margin = new Thickness(1);

        await Assert.That(new ContentMarginConverter().Convert(value, typeof(Thickness), margin, string.Empty))
            .IsEqualTo(hasMargin ? margin : default);
    }

    /// <summary>Without a margin as the argument, the content has none.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_WithoutAMargin_IsZero() =>
        await Assert.That(new ContentMarginConverter().Convert("text", typeof(Thickness), "1", string.Empty)).IsEqualTo(default(Thickness));
}
