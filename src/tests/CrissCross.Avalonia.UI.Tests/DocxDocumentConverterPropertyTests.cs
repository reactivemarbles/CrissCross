// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks any HTML makes a Word document that is valid and opens again, or is refused.</summary>
public sealed class DocxDocumentConverterPropertyTests
{
    /// <summary>The number of documents to write.</summary>
    private const int Iterations = 300;

    /// <summary>Checks any document is written as valid WordprocessingML and read again, or refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyDocument_IsValidOrRefused()
    {
        await Assert.That(FindErrors(DocxDocumentConverter.ToDocx(string.Empty))).IsEmpty();
        HtmlDocuments.Any.Sample(
            static html =>
            {
                if (Write(html) is not { } package)
                {
                    return;
                }

                var errors = FindErrors(package);
                if (errors.Length > 0)
                {
                    throw new InvalidOperationException(errors);
                }

                _ = DocxDocumentConverter.ToHtml(package);
            },
            iter: Iterations);
    }

    /// <summary>Writes a document.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The Word document, or null when it was refused. Any other exception escapes.</returns>
    private static byte[]? Write(string html)
    {
        try
        {
            return DocxDocumentConverter.ToDocx(html);
        }
        catch (Exception exception) when (exception is FormatException or NotSupportedException or InvalidDataException)
        {
            return null;
        }
    }

    /// <summary>Checks a document against the schema of Word.</summary>
    /// <param name="package">The Word document.</param>
    /// <returns>The errors, or an empty string.</returns>
    private static string FindErrors(byte[] package)
    {
        using var stream = new MemoryStream(package);
        using var document = WordprocessingDocument.Open(stream, false);
        var errors = new StringBuilder();
        foreach (var error in new OpenXmlValidator(FileFormatVersions.Microsoft365).Validate(document))
        {
            _ = errors.AppendLine($"{error.Path?.XPath}: {error.Description}");
        }

        return errors.ToString();
    }
}
