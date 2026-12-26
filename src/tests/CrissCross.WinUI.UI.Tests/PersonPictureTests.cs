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

/// <summary>Checks the sizing and displayed initials of <see cref="PersonPicture"/>.</summary>
public sealed class PersonPictureTests
{
    /// <summary>The size before the change.</summary>
    private const double OldSize = 50D;

    /// <summary>The picture follows the side that changed.</summary>
    /// <param name="newWidth">The new width.</param>
    /// <param name="newHeight">The new height.</param>
    /// <param name="expected">The expected size, or null for no change.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(50D, 50D, null)]
    [Arguments(80D, 50D, 80D)]
    [Arguments(50D, 20D, 20D)]
    [Arguments(80D, 60D, 60D)]
    [Arguments(30D, 60D, 30D)]
    public async Task GetSquareSize_FollowsTheChangedSide(double newWidth, double newHeight, double? expected) =>
        await Assert.That(PersonPicture.GetSquareSize(OldSize, OldSize, newWidth, newHeight)).IsEqualTo(expected);

    /// <summary>The text grows with the picture but stays valid for an empty one.</summary>
    /// <param name="size">The size of the part.</param>
    /// <param name="ratio">The share of the text.</param>
    /// <param name="expected">The expected font size.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 0.5D, 50D)]
    [Arguments(2D, 0.25D, 1D)]
    [Arguments(0D, 0.5D, 1D)]
    public async Task GetFontSize_IsAtLeastOne(double size, double ratio, double expected) =>
        await Assert.That(PersonPicture.GetFontSize(size, ratio)).IsEqualTo(expected);

    /// <summary>Explicit initials take precedence while the fallback follows display name changes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Initials_UsesExplicitValueBeforeUpdatedDisplayName()
    {
        var result = string.Empty;
        await WinUiThread.Run(async () =>
        {
            using var picture = new PersonPicture { DisplayName = "John Smith" };
            await Assert.That(picture.TemplateSettings.ActualInitials).IsEqualTo("JS");

            picture.Initials = "AB";
            picture.DisplayName = "Jane Doe";
            await Assert.That(picture.TemplateSettings.ActualInitials).IsEqualTo("AB");

            picture.Initials = string.Empty;
            await Assert.That(picture.TemplateSettings.ActualInitials).IsEqualTo("JD");

            picture.DisplayName = string.Empty;
            await Assert.That(picture.TemplateSettings.ActualInitials).IsNull();
            result = picture.TemplateSettings.ActualInitials;
        });

        await Assert.That(result).IsNull();
    }

    /// <summary>Null text values are normalized and refresh the fallback initials.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TextProperties_NormalizeNullAndRefreshInitials()
    {
        var result = string.Empty;
        await WinUiThread.Run(async () =>
        {
            using var picture = new PersonPicture { DisplayName = "John Smith", Initials = "AB", BadgeGlyph = "!", BadgeText = "Alert" };
            picture.Initials = null!;
            picture.BadgeGlyph = null!;
            picture.BadgeText = null!;
            await Assert.That(picture.Initials).IsEqualTo(string.Empty);
            await Assert.That(picture.BadgeGlyph).IsEqualTo(string.Empty);
            await Assert.That(picture.BadgeText).IsEqualTo(string.Empty);
            await Assert.That(picture.TemplateSettings.ActualInitials).IsEqualTo("JS");

            picture.DisplayName = null!;
            await Assert.That(picture.DisplayName).IsEqualTo(string.Empty);
            await Assert.That(picture.TemplateSettings.ActualInitials).IsNull();
            result = picture.TemplateSettings.ActualInitials;
        });

        await Assert.That(result).IsNull();
    }

    /// <summary>The badge selects an image, then a number, then a glyph as higher-priority values are cleared.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Badge_UsesImageThenNumberThenGlyph()
    {
        const int badgeCount = 7;
        const int cappedCount = 100;
        await WinUiThread.Run(async () =>
        {
            using var picture = new PersonPicture();
            await TestWindow.Show(picture, async () =>
            {
                var number = TestWindow.Find<Microsoft.UI.Xaml.Controls.TextBlock>(picture, "BadgeNumberTextBlock")!;
                var glyph = TestWindow.Find<Microsoft.UI.Xaml.Controls.FontIcon>(picture, "BadgeGlyphIcon")!;
                var ellipse = TestWindow.Find<Microsoft.UI.Xaml.Shapes.Ellipse>(picture, "BadgingEllipse")!;

                picture.BadgeGlyph = "!";
                await Assert.That(glyph.Glyph).IsEqualTo("!");
                await Assert.That(number.Text).IsEqualTo(string.Empty);

                picture.BadgeNumber = badgeCount;
                await Assert.That(number.Text).IsEqualTo("7");
                await Assert.That(glyph.Glyph).IsEqualTo(string.Empty);

                picture.BadgeNumber = cappedCount;
                await Assert.That(number.Text).IsEqualTo("99+");

                var image = new Microsoft.UI.Xaml.Media.Imaging.BitmapImage();
                picture.BadgeImageSource = image;
                await Assert.That((ellipse.Fill as Microsoft.UI.Xaml.Media.ImageBrush)?.ImageSource).IsSameReferenceAs(image);
                await Assert.That(number.Text).IsEqualTo(string.Empty);
                await Assert.That(glyph.Glyph).IsEqualTo(string.Empty);

                picture.BadgeImageSource = null;
                await Assert.That(number.Text).IsEqualTo("99+");
                picture.BadgeNumber = 0;
                await Assert.That(number.Text).IsEqualTo(string.Empty);
                await Assert.That(glyph.Glyph).IsEqualTo("!");

                picture.BadgeGlyph = string.Empty;
                await Assert.That(glyph.Glyph).IsEqualTo(string.Empty);
            });
        });
    }

    /// <summary>A negative badge number hides the badge text instead of displaying a negative count.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task BadgeNumber_NegativeClearsTheNumberAndGlyph()
    {
        const int initialCount = 5;
        await WinUiThread.Run(async () =>
        {
            using var picture = new PersonPicture { BadgeNumber = initialCount };
            await TestWindow.Show(picture, async () =>
            {
                var number = TestWindow.Find<Microsoft.UI.Xaml.Controls.TextBlock>(picture, "BadgeNumberTextBlock")!;
                var glyph = TestWindow.Find<Microsoft.UI.Xaml.Controls.FontIcon>(picture, "BadgeGlyphIcon")!;
                await Assert.That(number.Text).IsEqualTo("5");

                picture.BadgeNumber = -1;
                await Assert.That(number.Text).IsEqualTo(string.Empty);
                await Assert.That(glyph.Glyph).IsEqualTo(string.Empty);
            });
        });
    }
}
