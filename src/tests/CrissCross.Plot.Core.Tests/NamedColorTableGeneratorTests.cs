// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks which classes the color table generator writes, and that it does no work after an unrelated edit.</summary>
public sealed class NamedColorTableGeneratorTests
{
    /// <summary>The file generated for the plain table.</summary>
    private const string ShadesFile = "CrissCross.Plot.NamedColors.Shades.g.cs";

    /// <summary>The types the generator looks for, with one table and one nested table.</summary>
    private const string Source =
        """
        namespace CrissCross.Plot { public struct Color { } }
        namespace CrissCross.Plot.NamedColors
        {
            internal sealed class NamedColorTableAttribute : System.Attribute { }
            public class NamedColorsBase { private protected virtual Color[]? CreateGeneratedColors() => null; }
            [NamedColorTable]
            public partial class Shades : NamedColorsBase
            {
                public static Color Dark => default;
                public static int Count => 1;
                public Color Instance => default;
                internal static Color Hidden => default;
            }
            public static partial class Outer
            {
                [NamedColorTable]
                public partial class Nested : Shades { }
            }
            [NamedColorTable]
            public static partial class Loose { public static Color Light => default; }
            public partial class Unmarked : NamedColorsBase { public static Color Missed => default; }
        }
        """;

    /// <summary>Checks only marked classes are written, with their public static colors, and that the result compiles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generator_WritesMarkedClasses()
    {
        var driver = CreateDriver().RunGeneratorsAndUpdateCompilation(Compile(Source), out var output, out _);
        var files = driver.GetRunResult().Results[0].GeneratedSources.ToDictionary(static file => file.HintName, static file => file.SourceText.ToString());

        await Assert.That(files.Keys).IsEquivalentTo(
        [
            ShadesFile,
            "CrissCross.Plot.NamedColors.Outer.Nested.g.cs",
            "CrissCross.Plot.NamedColors.Loose.g.cs",
        ]);
        await Assert.That(files[ShadesFile]).Contains("\"Dark\"");
        await Assert.That(files[ShadesFile]).DoesNotContain("Hidden");
        await Assert.That(files[ShadesFile]).DoesNotContain("Instance");
        await Assert.That(files["CrissCross.Plot.NamedColors.Outer.Nested.g.cs"]).DoesNotContain("AddNamedColors");
        await Assert.That(files["CrissCross.Plot.NamedColors.Loose.g.cs"]).DoesNotContain("CreateGeneratedColors");
        await Assert.That(output.GetDiagnostics().Where(static diagnostic => diagnostic.Severity != DiagnosticSeverity.Hidden)).IsEmpty();
    }

    /// <summary>Checks an edit elsewhere reuses the earlier tables.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generator_ReusesTablesAfterAnUnrelatedEdit()
    {
        var compilation = Compile(Source);
        var driver = CreateDriver().RunGenerators(compilation);

        driver = driver.RunGenerators(compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText("internal sealed class Elsewhere;")));

        var reasons = ReadReasons(driver);
        await Assert.That(reasons).IsNotEmpty();
        await Assert.That(reasons.TrueForAll(static reason => reason is IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged)).IsTrue();
    }

    /// <summary>Lists why each output of the model step was produced.</summary>
    /// <param name="driver">The driver that ran.</param>
    /// <returns>The reasons.</returns>
    private static List<IncrementalStepRunReason> ReadReasons(GeneratorDriver driver)
    {
        List<IncrementalStepRunReason> reasons = [];
        foreach (var step in driver.GetRunResult().Results[0].TrackedSteps[NamedColorTableGenerator.ModelStep])
        {
            foreach (var (_, reason) in step.Outputs)
            {
                reasons.Add(reason);
            }
        }

        return reasons;
    }

    /// <summary>Creates a driver that records its steps.</summary>
    /// <returns>The driver.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CSharpGeneratorDriver CreateDriver() =>
        CSharpGeneratorDriver.Create(
            [new NamedColorTableGenerator().AsSourceGenerator()],
            driverOptions: new(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

    /// <summary>Compiles a source file against the running framework.</summary>
    /// <param name="source">The source text.</param>
    /// <returns>The compilation.</returns>
    private static CSharpCompilation Compile(string source)
    {
        var references = Array.ConvertAll([typeof(object), typeof(List<>)], static type => MetadataReference.CreateFromFile(type.Assembly.Location));
        return CSharpCompilation.Create(
            "ColorTables",
            [CSharpSyntaxTree.ParseText(source)],
            references,
            new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
    }
}
