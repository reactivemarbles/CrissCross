// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using IconElement = Microsoft.UI.Xaml.Controls.IconElement;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the values that <see cref="SnackbarServiceExtensions"/> fills in.</summary>
public sealed class SnackbarServiceExtensionsTests
{
    /// <summary>The title of the message.</summary>
    private const string Title = "Saved";

    /// <summary>The text of the message.</summary>
    private const string Message = "The file was saved.";

    /// <summary>The duration given by the caller.</summary>
    private static readonly TimeSpan _timeout = TimeSpan.FromMinutes(1);

    /// <summary>The secondary appearance and the default duration of the service are used unless the caller gives others.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Show_FillsInTheMissingValues()
    {
        var service = new TestSnackbarService();
        const IconElement icon = null!;

        service.Show(Title, Message);
        await Assert.That(service.Shown).IsEqualTo((Title, Message, ControlAppearance.Secondary, service.DefaultTimeOut));

        service.Show(Title, Message, ControlAppearance.Danger);
        await Assert.That(service.Shown).IsEqualTo((Title, Message, ControlAppearance.Danger, service.DefaultTimeOut));

        service.Show(Title, Message, _timeout);
        await Assert.That(service.Shown).IsEqualTo((Title, Message, ControlAppearance.Secondary, _timeout));

        service.Show(Title, Message, icon);
        await Assert.That(service.Shown).IsEqualTo((Title, Message, ControlAppearance.Secondary, service.DefaultTimeOut));

        service.Show(Title, Message, ControlAppearance.Danger, _timeout);
        await Assert.That(service.Shown).IsEqualTo((Title, Message, ControlAppearance.Danger, _timeout));

        service.Show(Title, Message, icon, _timeout);
        await Assert.That(service.Shown).IsEqualTo((Title, Message, ControlAppearance.Secondary, _timeout));
    }

    /// <summary>Without a service, no message is shown.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Show_WithoutAService_DoesNothing() =>
        await Assert.That(static () => ((ISnackbarService)null!).Show(Title, Message)).ThrowsNothing();
}
