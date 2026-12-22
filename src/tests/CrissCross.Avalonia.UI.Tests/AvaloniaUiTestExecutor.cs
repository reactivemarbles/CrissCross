// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Runs test bodies on the dispatcher that owns their Avalonia objects.</summary>
public sealed class AvaloniaUiTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await AvaloniaTestUiThread.RunAsync(() => action().AsTask());
    }
}
