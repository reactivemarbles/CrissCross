// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Frame = Microsoft.UI.Xaml.Controls.Frame;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="FrameExtensions"/>.</summary>
public sealed class FrameExtensionsTests
{
    /// <summary>A missing frame has no data and no history.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Members_WithoutAFrame_DoNothing()
    {
        const Frame missing = null!;

        await Assert.That(missing.ContentDataContext).IsNull();
        await Assert.That(static () => missing.CleanNavigation()).ThrowsNothing();
    }
}
