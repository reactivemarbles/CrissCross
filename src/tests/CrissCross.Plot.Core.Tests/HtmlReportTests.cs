// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using CrissCross.Plot.Reporting;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the pages a report writes.</summary>
public sealed class HtmlReportTests
{
    /// <summary>Text with characters that mean something in a page.</summary>
    private const string Awkward = "R&D \"<b>1 < 2</b>\"";

    /// <summary>The width of a small plot.</summary>
    private const int Width = 90;

    /// <summary>The height of a small plot.</summary>
    private const int Height = 70;

    /// <summary>Checks a page holds its plots and text in the order they were added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Page_HoldsItsPartsInOrder()
    {
        using var plot = new Plot();
        var report = new HtmlReport { Title = "Results", Description = "All of them", DefaultPlotWidth = Width, DefaultPlotHeight = Height };
        report.AddHeading("Start", Edges.SecondLevel);
        report.AddParagraph("Some words");
        report.AddHtml("<hr id='mine'>");
        report.AddPageBreak();
        report.Add(plot, "Picture", "Made of pixels");
        report.AddPlotSvg(plot, "Drawing", "Made of lines");
        report.Add(plot);
        var html = report.GetHtml();
        var position = 0;

        foreach (var part in new[]
        {
            "<title>Results</title>", "content=\"All of them\"", "<h2>Start</h2>", "<p>Some words</p>", "<hr id='mine'>", "page-break-after",
            "<h1>Picture</h1>", "<p>Made of pixels</p>", "<img", "<h1>Drawing</h1>", "<p>Made of lines</p>", "<svg", "<h1></h1>", "</html>",
        })
        {
            var found = html.IndexOf(part, position, StringComparison.Ordinal);
            await Assert.That(found).IsGreaterThanOrEqualTo(position).Because($"{part} is missing or out of order");
            position = found;
        }

        await Assert.That(report.Figures).Count().IsEqualTo(Edges.Figures);
        await Assert.That(html).DoesNotContain("{{");
    }

    /// <summary>Checks text cannot turn into markup, except where markup is asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_IsNotReadAsMarkup()
    {
        using var plot = new Plot();
        var report = new HtmlReport { Title = Awkward, Description = Awkward, DefaultPlotWidth = Width, DefaultPlotHeight = Height };
        report.AddHeading(Awkward);
        report.AddParagraph(Awkward);
        report.AddPlotPng(plot, Awkward, Awkward);
        report.AddPlotSvg(plot, Awkward, Awkward);

        await Assert.That(report.GetHtml()).DoesNotContain("<b>");
        await Assert.That(report.GetHtml()).Contains($"<title>{WebUtility.HtmlEncode(Awkward)}</title>");

        report.AddHtml(Awkward);
        await Assert.That(report.GetHtml()).Contains(Awkward);
    }

    /// <summary>Checks a saved report is the same page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedReport_IsTheSamePage()
    {
        var report = new HtmlReport();
        report.AddParagraph("Größe");
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(folder.FullName, "report.html");
            report.SaveAs(path);
            await Assert.That(await File.ReadAllTextAsync(path)).IsEqualTo(report.GetHtml());
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>The numbers in the checks.</summary>
    private static class Edges
    {
        /// <summary>A heading below the first level.</summary>
        internal const int SecondLevel = 2;

        /// <summary>The number of plots in the page.</summary>
        internal const int Figures = 3;
    }
}
