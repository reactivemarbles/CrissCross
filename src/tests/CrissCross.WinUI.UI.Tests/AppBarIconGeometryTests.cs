// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="AppBarIconGeometry"/> reads icons.</summary>
public sealed class AppBarIconGeometryTests
{
    /// <summary>Every icon has a resource with path data.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetPathData_ReadsEveryIcon()
    {
        var icons = Array.FindAll(Enum.GetValues<AppBarIcons>(), static icon => icon != AppBarIcons.None);

        var broken = Array.FindAll(icons, static icon => !AppBarIconGeometry.GetPathData(icon).StartsWith("F1 M", StringComparison.OrdinalIgnoreCase));

        await Assert.That(icons.Length).IsGreaterThan(0);
        await Assert.That(broken).IsEmpty();
    }

    /// <summary>A value without a resource is refused.</summary>
    /// <param name="icon">The value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(AppBarIcons.None)]
    [Arguments((AppBarIcons)(-1))]
    public async Task GetPathData_RefusesAnUnknownIcon(AppBarIcons icon) =>
        await Assert.That(() => AppBarIconGeometry.GetPathData(icon)).Throws<ArgumentOutOfRangeException>();

    /// <summary>No icon gives no geometry.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Create_ReturnsNullWithoutAnIcon()
    {
        var hasGeometry = AppBarIconGeometry.Create(AppBarIcons.None) is not null;

        await Assert.That(hasGeometry).IsFalse();
    }

    /// <summary>All supported shapes are joined in one path with one fill rule at its start.</summary>
    /// <param name="shapes">The shapes in the document.</param>
    /// <param name="expected">The expected path data.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("<Path Data=\"F1 M 0,0 L 5,5 Z\" />", "F1 M 0,0 L 5,5 Z")]
    [Arguments("<path d=\"M1 1h2v2z\" />", "F1 M1 1h2v2z")]
    [Arguments("<Path Data=\" F0 M 0,0 Z \" /><Path Data=\"f1M 1,1 Z\" />", "F1 M 0,0 Z M 1,1 Z")]
    [Arguments("<g><path d=\"M1 1z\" /></g><path d=\" \" /><path /><Line X1=\"3\" />", "F1 M1 1z")]
    [Arguments("<Rectangle Canvas.Left=\"1.5\" Canvas.Top=\"2\" Width=\"3\" Height=\"4\" />", "F1 M 1.5,2 H 4.5 V 6 H 1.5 Z")]
    [Arguments("<Rectangle Width=\"3\" Height=\"4\" />", "F1 M 0,0 H 3 V 4 H 0 Z")]
    [Arguments(
        "<Ellipse Canvas.Left=\"10\" Canvas.Top=\"20\" Width=\"8\" Height=\"4\" />",
        "F1 M 10,22 A 4,2 0 1 1 18,22 A 4,2 0 1 1 10,22 Z")]
    [Arguments("", "")]
    public async Task ReadPathData_JoinsTheShapes(string shapes, string expected) =>
        await Assert.That(AppBarIconGeometry.ReadPathData(XDocument.Parse($"<Canvas>{shapes}</Canvas>"))).IsEqualTo(expected);
}
